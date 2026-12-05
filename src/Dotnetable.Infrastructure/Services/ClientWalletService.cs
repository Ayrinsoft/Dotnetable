using Dotnetable.Application.DTOs;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Entities;
using Dotnetable.Infrastructure.Data;
using Dotnetable.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Dotnetable.Infrastructure.Services;

public class ClientWalletService : IClientWalletService
{
    // Contexts come from DbLease per operation: it joins an ambient transaction when one is in
    // flight and otherwise opens a short-lived context, so nothing is shared across a circuit.
    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    private readonly ICurrencyConversionService _currency;
    private readonly IFinancialLedgerService? _ledger;

    public ClientWalletService(
        IDbContextFactory<AppDbContext> contextFactory, ICurrencyConversionService currency,
        IFinancialLedgerService? ledger = null)
    {
        _contextFactory = contextFactory;
        _currency = currency;
        _ledger = ledger;
    }

    public async Task<IReadOnlyList<WebsiteWalletCurrency>> GetEnabledWalletCurrenciesAsync(
        int websiteId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        await EnsureDefaultWalletCurrencyAsync(_context, websiteId, ct);
        return await _context.WebsiteWalletCurrencies.AsNoTracking()
            .Include(c => c.CurrencyCodeNavigation)
            .Where(c => c.WebsiteID == websiteId && c.IsActive)
            .OrderByDescending(c => c.IsDefault)
            .ThenBy(c => c.CurrencyCode)
            .ToListAsync(ct);
    }

    public async Task<(bool Success, string? Error)> EnableWalletCurrencyAsync(
        int websiteId, string currencyCode, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        await EnsureDefaultWalletCurrencyAsync(_context, websiteId, ct);
        var code = NormalizeCode(currencyCode);
        if (code is null)
            return (false, "Currency code is required.");

        var currencyExists = await _context.Currencies.AsNoTracking()
            .AnyAsync(c => c.CurrencyCode == code && c.IsActive, ct);
        if (!currencyExists)
            return (false, "Currency not found or inactive.");

        var existing = await _context.WebsiteWalletCurrencies
            .FirstOrDefaultAsync(c => c.WebsiteID == websiteId && c.CurrencyCode == code, ct);
        if (existing is not null)
        {
            existing.IsActive = true;
            await _context.SaveChangesAsync(ct);
            return (true, null);
        }

        _context.WebsiteWalletCurrencies.Add(new WebsiteWalletCurrency
        {
            WebsiteID = websiteId,
            CurrencyCode = code,
            IsDefault = false,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        });
        await _context.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DisableWalletCurrencyAsync(
        int websiteId, string currencyCode, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var code = NormalizeCode(currencyCode);
        if (code is null)
            return (false, "Currency code is required.");

        var row = await _context.WebsiteWalletCurrencies
            .FirstOrDefaultAsync(c => c.WebsiteID == websiteId && c.CurrencyCode == code, ct);
        if (row is null)
            return (false, "Wallet currency not configured.");
        if (row.IsDefault)
            return (false, "Cannot disable the site default wallet currency.");

        var hasBalance = await _context.ClientWallets.AsNoTracking()
            .AnyAsync(w => w.WebsiteID == websiteId && w.CurrencyCode == code && w.Balance != 0, ct);
        if (hasBalance)
            return (false, "Cannot disable a currency while customer wallets still hold a balance.");

        row.IsActive = false;
        await _context.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<ClientWallet> GetOrCreateAsync(
        int websiteId, int clientId, string? currencyCode = null, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var code = await ResolveCurrencyCodeAsync(_context, websiteId, currencyCode, ct);

        var wallet = await _context.ClientWallets
            .FirstOrDefaultAsync(w => w.WebsiteClientID == clientId && w.CurrencyCode == code, ct);
        if (wallet is not null)
            return wallet;

        var enabled = await IsCurrencyEnabledAsync(_context, websiteId, code, ct);
        if (!enabled)
            throw new InvalidOperationException($"Wallet currency {code} is not enabled for this website.");

        wallet = new ClientWallet
        {
            WebsiteID = websiteId,
            WebsiteClientID = clientId,
            CurrencyCode = code,
            Balance = 0,
            BalanceUsd = 0,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        };

        _context.ClientWallets.Add(wallet);
        try
        {
            await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            _context.Entry(wallet).State = EntityState.Detached;
            wallet = await _context.ClientWallets
                .FirstAsync(w => w.WebsiteClientID == clientId && w.CurrencyCode == code, ct);
        }

        return wallet;
    }

    public async Task<IReadOnlyList<ClientWallet>> ListForClientAsync(
        int websiteId, int clientId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        await EnsureDefaultWalletCurrencyAsync(_context, websiteId, ct);
        // Ensure default wallet exists so UI always shows at least one account.
        await GetOrCreateAsync(websiteId, clientId, null, ct);

        return await _context.ClientWallets.AsNoTracking()
            .Include(w => w.CurrencyCodeNavigation)
            .Where(w => w.WebsiteID == websiteId && w.WebsiteClientID == clientId)
            .OrderBy(w => w.CurrencyCode)
            .ToListAsync(ct);
    }

    public async Task<PagedResult<ClientWallet>> GetPagedAsync(int? websiteId, GridQuery query, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var q = _context.ClientWallets.AsNoTracking()
            .Include(w => w.WebsiteClient)
            .AsQueryable();

        if (websiteId is int wid)
            q = q.Where(w => w.WebsiteID == wid);

        if (query.GetSearch("Email") is string email)
            q = q.Where(w => w.WebsiteClient.Email != null && w.WebsiteClient.Email.Contains(email));
        if (query.GetSearch("Cellphone") is string cell)
            q = q.Where(w => w.WebsiteClient.Cellphone != null && w.WebsiteClient.Cellphone.Contains(cell));
        if (query.GetSearch("Fullname") is string fullname)
            q = q.Where(w => ((w.WebsiteClient.Givenname ?? "") + " " + (w.WebsiteClient.Surname ?? "")).Contains(fullname));
        if (query.GetSearch(nameof(ClientWallet.CurrencyCode)) is string code)
            q = q.Where(w => w.CurrencyCode == code);

        var total = await q.CountAsync(ct);
        var items = await q
            .ApplyOrderBy(query.OrderBy, nameof(ClientWallet.ClientWalletID), fallbackDescending: true)
            .Skip(query.Skip).Take(query.Take)
            .ToListAsync(ct);

        return new PagedResult<ClientWallet> { Items = items, TotalCount = total };
    }

    public async Task<decimal> GetBalanceAsync(
        int websiteId, int clientId, string? currencyCode = null, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var code = await ResolveCurrencyCodeAsync(_context, websiteId, currencyCode, ct);
        var wallet = await _context.ClientWallets.AsNoTracking()
            .FirstOrDefaultAsync(w => w.WebsiteClientID == clientId && w.CurrencyCode == code, ct);
        return wallet?.Balance ?? 0m;
    }

    public async Task<PagedResult<ClientWalletTransaction>> GetHistoryAsync(
        int websiteId, int clientId, GridQuery query, string? currencyCode = null, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var code = await ResolveCurrencyCodeAsync(_context, websiteId, currencyCode, ct);
        var q = _context.ClientWalletTransactions.AsNoTracking()
            .Include(t => t.CreatedByMember)
            .Where(t => t.ClientWallet.WebsiteClientID == clientId
                        && t.ClientWallet.CurrencyCode == code
                        && t.WebsiteID == websiteId);

        var total = await q.CountAsync(ct);
        var items = await q
            .ApplyOrderBy(query.OrderBy, nameof(ClientWalletTransaction.ClientWalletTransactionID), fallbackDescending: true)
            .Skip(query.Skip).Take(query.Take)
            .ToListAsync(ct);

        return new PagedResult<ClientWalletTransaction> { Items = items, TotalCount = total };
    }

    public async Task<ClientWalletTransaction> ApplyAsync(
        int websiteId,
        int clientId,
        byte type,
        decimal signedAmount,
        byte? sourceType,
        int? sourceId,
        string? note,
        int? memberId,
        string? currencyCode = null,
        CancellationToken ct = default)
        => await ApplyOnceAsync(websiteId, clientId, type, signedAmount, sourceType, sourceId, note, memberId, currencyCode, ct);

    private async Task<ClientWalletTransaction> ApplyOnceAsync(
        int websiteId,
        int clientId,
        byte type,
        decimal signedAmount,
        byte? sourceType,
        int? sourceId,
        string? note,
        int? memberId,
        string? currencyCode,
        CancellationToken ct)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        // When a caller (checkout) already has a transaction open on an ambient context, this work
        // belongs inside it: opening a second transaction on the same context would throw, and opening
        // one on a second connection would deadlock against the caller's uncommitted rows.
        if (AmbientDbContext.Current is not null)
        {
            var ambientTx = await ApplyCoreAsync(_context, websiteId, clientId, type, signedAmount, sourceType, sourceId, note, memberId, currencyCode, ct);
            await PostLiabilityBooksAsync(ambientTx, ct);
            return ambientTx;
        }

        var strategy = _context.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await _context.Database.BeginTransactionAsync(ct);

            // Publish this context so the nested GetOrCreate / ResolveCurrencyCode calls join the
            // transaction instead of opening their own connection and blocking on its uncommitted rows.
            using var ambient = AmbientDbContext.Use(_context);

            try
            {
                var transaction = await ApplyCoreAsync(
                    _context, websiteId, clientId, type, signedAmount, sourceType, sourceId, note, memberId, currencyCode, ct);

                await tx.CommitAsync(ct);
                await PostLiabilityBooksAsync(transaction, ct);
                return transaction;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        });
    }

    /// <summary>
    /// Moves the balance and records the transaction on <paramref name="_context"/>. Deliberately owns
    /// no transaction of its own: the caller decides whether this is a standalone operation or one
    /// step inside a larger one.
    /// </summary>
    private async Task<ClientWalletTransaction> ApplyCoreAsync(
        AppDbContext _context,
        int websiteId,
        int clientId,
        byte type,
        decimal signedAmount,
        byte? sourceType,
        int? sourceId,
        string? note,
        int? memberId,
        string? currencyCode,
        CancellationToken ct)
    {
        var code = await ResolveCurrencyCodeAsync(_context, websiteId, currencyCode, ct);
        var wallet = await GetOrCreateAsync(websiteId, clientId, code, ct);
        if (_context.Entry(wallet).State == EntityState.Detached)
        {
            wallet = await _context.ClientWallets
                .FirstAsync(w => w.WebsiteClientID == clientId && w.CurrencyCode == code, ct);
        }
        var walletId = wallet.ClientWalletID;

        // Move the balance with one conditional UPDATE instead of read-modify-write. The RowVersion
        // token this used to rely on is only server-maintained on SQL Server, so on MySQL/PostgreSQL
        // two concurrent debits could each read the same balance and both commit — a real
        // double-spend. `WHERE Balance + delta >= 0` is atomic on every provider and the affected-row
        // count is the insufficient-funds check.
        var applied = await _context.ClientWallets
            .Where(w => w.ClientWalletID == walletId && w.Balance + signedAmount >= 0m)
            .ExecuteUpdateAsync(s => s.SetProperty(w => w.Balance, w => w.Balance + signedAmount), ct);

        if (applied == 0)
            throw new InvalidOperationException("Insufficient wallet balance.");

        // The tracked entity still holds the pre-update balance; drop it so the authoritative
        // post-state is read back from the row we just moved.
        _context.Entry(wallet).State = EntityState.Detached;

        var balanceAfter = await _context.ClientWallets.AsNoTracking()
            .Where(w => w.ClientWalletID == walletId)
            .Select(w => w.Balance)
            .FirstAsync(ct);

        // Optional USD mirror only for sites that dual-store product prices (reporting).
        decimal amountUsd = 0, balanceAfterUsd = 0;
        if (await _currency.GetStorePricesInUsdAsync(websiteId, ct))
        {
            try
            {
                amountUsd = await _currency.ToUsdAsync(websiteId, signedAmount, code, ct);
                balanceAfterUsd = await _currency.ToUsdAsync(websiteId, balanceAfter, code, ct);
            }
            catch (InvalidOperationException)
            {
                amountUsd = 0;
                balanceAfterUsd = 0;
            }
        }

        var transaction = new ClientWalletTransaction
        {
            WebsiteID = websiteId,
            ClientWalletID = walletId,
            Type = type,
            Amount = signedAmount,
            AmountUsd = amountUsd,
            BalanceAfter = balanceAfter,
            BalanceAfterUsd = balanceAfterUsd,
            SourceType = sourceType,
            SourceId = sourceId,
            Note = note,
            CreatedByMemberID = memberId,
            CreatedAt = DateTime.UtcNow,
        };
        _context.ClientWalletTransactions.Add(transaction);

        await _context.ClientWallets
            .Where(w => w.ClientWalletID == walletId)
            .ExecuteUpdateAsync(s => s.SetProperty(w => w.BalanceUsd, balanceAfterUsd), ct);

        await _context.SaveChangesAsync(ct);
        return transaction;
    }

    /// <summary>
    /// Books a top-up or an admin adjustment after the wallet row is saved. A purchase or a refund
    /// credit is left to the order journal so cash is not counted twice.
    /// </summary>
    private async Task PostLiabilityBooksAsync(ClientWalletTransaction transaction, CancellationToken ct)
    {
        if (_ledger is null || transaction.Amount == 0) return;
        var incoming = transaction.Type == (byte)ClientWalletTransactionType.AdminDeposit
            || (transaction.Type == (byte)ClientWalletTransactionType.AdminAdjustment && transaction.Amount > 0);
        var outgoing = transaction.Type == (byte)ClientWalletTransactionType.AdminAdjustment && transaction.Amount < 0;
        if (!incoming && !outgoing) return;
        try
        {
            // Read the currency on the context that already holds the wallet row. A second connection
            // would wait on that lock and deadlock the caller that is still inside its transaction.
            var ambient = AmbientDbContext.Current;
            await using var owned = ambient is null ? await _contextFactory.CreateDbContextAsync(ct) : null;
            var context = ambient ?? owned!;
            var currency = await context.ClientWallets.AsNoTracking()
                .Where(w => w.ClientWalletID == transaction.ClientWalletID)
                .Select(w => w.CurrencyCode)
                .FirstOrDefaultAsync(ct) ?? "USD";
            await _ledger.PostWalletLiabilityAsync(
                transaction.WebsiteID, Math.Abs(transaction.Amount), currency, incoming,
                transaction.CreatedByMemberID, transaction.Note, $"WALLET:{transaction.ClientWalletTransactionID}", ct);
        }
        catch
        {
            // The wallet movement already committed. A book failure must not roll it back.
        }
    }

    private async Task EnsureDefaultWalletCurrencyAsync(AppDbContext _context, int websiteId, CancellationToken ct)
    {
        var website = await _context.Websites.AsNoTracking()
            .FirstOrDefaultAsync(w => w.WebsiteID == websiteId, ct)
            ?? throw new InvalidOperationException("Website not found.");

        var code = NormalizeCode(website.DefaultCurrencyCode)
            ?? throw new InvalidOperationException("Website has no default currency.");

        var existing = await _context.WebsiteWalletCurrencies
            .FirstOrDefaultAsync(c => c.WebsiteID == websiteId && c.CurrencyCode == code, ct);
        if (existing is not null)
        {
            if (!existing.IsDefault || !existing.IsActive)
            {
                existing.IsDefault = true;
                existing.IsActive = true;
                // Clear other defaults
                var others = await _context.WebsiteWalletCurrencies
                    .Where(c => c.WebsiteID == websiteId && c.CurrencyCode != code && c.IsDefault)
                    .ToListAsync(ct);
                foreach (var o in others) o.IsDefault = false;
                await _context.SaveChangesAsync(ct);
            }
            return;
        }

        // Clear accidental defaults then insert.
        var oldDefaults = await _context.WebsiteWalletCurrencies
            .Where(c => c.WebsiteID == websiteId && c.IsDefault)
            .ToListAsync(ct);
        foreach (var o in oldDefaults) o.IsDefault = false;

        _context.WebsiteWalletCurrencies.Add(new WebsiteWalletCurrency
        {
            WebsiteID = websiteId,
            CurrencyCode = code,
            IsDefault = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        });
        await _context.SaveChangesAsync(ct);
    }

    private async Task<string> ResolveCurrencyCodeAsync(AppDbContext _context, int websiteId, string? currencyCode, CancellationToken ct)
    {
        await EnsureDefaultWalletCurrencyAsync(_context, websiteId, ct);
        var code = NormalizeCode(currencyCode);
        if (code is not null)
            return code;

        var def = await _context.WebsiteWalletCurrencies.AsNoTracking()
            .Where(c => c.WebsiteID == websiteId && c.IsDefault)
            .Select(c => c.CurrencyCode)
            .FirstOrDefaultAsync(ct);
        if (!string.IsNullOrEmpty(def))
            return def;

        var website = await _context.Websites.AsNoTracking()
            .FirstAsync(w => w.WebsiteID == websiteId, ct);
        return website.DefaultCurrencyCode;
    }

    private async Task<bool> IsCurrencyEnabledAsync(AppDbContext _context, int websiteId, string code, CancellationToken ct)
    {
        return await _context.WebsiteWalletCurrencies.AsNoTracking()
            .AnyAsync(c => c.WebsiteID == websiteId && c.CurrencyCode == code && c.IsActive, ct);
    }

    private static string? NormalizeCode(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        var c = code.Trim().ToUpperInvariant();
        return c.Length == 0 ? null : (c.Length > 3 ? c[..3] : c);
    }
}
