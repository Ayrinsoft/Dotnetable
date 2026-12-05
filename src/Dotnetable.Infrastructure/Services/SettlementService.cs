using Dotnetable.Application.DTOs;
using Dotnetable.Application.Financial;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Entities;
using Dotnetable.Domain.Enums;
using Dotnetable.Infrastructure.Data;
using Dotnetable.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Dotnetable.Infrastructure.Services;

public class SettlementService : ISettlementService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    private readonly IFinancialLedgerService _ledger;

    public SettlementService(IDbContextFactory<AppDbContext> contextFactory, IFinancialLedgerService ledger)
    {
        _contextFactory = contextFactory;
        _ledger = ledger;
    }

    public async Task<PagedResult<Settlement>> GetPagedAsync(int websiteId, GridQuery query, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var q = _context.Settlements.AsNoTracking()
            .Include(s => s.Vendor)
            .Include(s => s.Supplier)
            .Include(s => s.TargetWebsite)
            .Where(s => s.WebsiteID == websiteId);

        if (query.GetSearch("Status") is string st && byte.TryParse(st, out var status))
            q = q.Where(s => s.Status == status);
        if (query.GetSearch(nameof(Settlement.Note)) is string note)
            q = q.Where(s => s.Note != null && s.Note.Contains(note));

        var total = await q.CountAsync(ct);
        var items = await q
            .ApplyOrderBy(query.OrderBy, nameof(Settlement.CreatedAt), fallbackDescending: true)
            .Skip(query.Skip).Take(query.Take)
            .ToListAsync(ct);

        return new PagedResult<Settlement> { Items = items, TotalCount = total };
    }

    public async Task<Settlement?> GetByIdAsync(int settlementId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        return await _context.Settlements.AsNoTracking()
            .Include(s => s.Vendor)
            .Include(s => s.Supplier)
            .Include(s => s.TargetWebsite)
            .Include(s => s.BankAccount)
            .Include(s => s.SettlementItems)
            .FirstOrDefaultAsync(s => s.SettlementID == settlementId, ct);
    }

    public async Task<bool> ApproveAsync(int settlementId, int? memberId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var s = await _context.Settlements.FirstOrDefaultAsync(x => x.SettlementID == settlementId, ct);
        if (s is null) return false;
        if (s.Status is not ((byte)SettlementStatus.Open or (byte)SettlementStatus.Draft))
            return false;

        s.Status = (byte)SettlementStatus.Approved;
        s.ApprovedByMemberID = memberId;
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<SettlementPayResult> MarkPaidAsync(
        int settlementId, int? bankAccountId, string? paymentRef, int? memberId, decimal? amount = null, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);
        var s = await _context.Settlements.AsNoTracking().FirstOrDefaultAsync(x => x.SettlementID == settlementId, ct);
        if (s is null) return SettlementPayResult.Fail("Settlement not found.");
        var party = SettlementMoney.PartyOf(s);
        return await PayAsync(_context, new SettlementPayRequest
        {
            WebsiteId = s.WebsiteID,
            PartyKind = party.Kind,
            PartyId = party.Id,
            CurrencyCode = SettlementMoney.CurrencyOf(s),
            Amount = amount,
            SettlementId = settlementId,
            BankAccountId = bankAccountId,
            PaymentRef = paymentRef,
            MemberId = memberId,
        }, ct);
    }

    public Task<SettlementPayResult> PayBalanceAsync(SettlementPayRequest request, CancellationToken ct = default) =>
        PayInNewContextAsync(request, ct);

    public async Task<IReadOnlyList<SettlementBalanceRow>> GetBalancesAsync(int websiteId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var docs = await _context.Settlements.AsNoTracking()
            .Include(s => s.Vendor)
            .Include(s => s.Supplier)
            .Include(s => s.TargetWebsite)
            .Where(s => s.WebsiteID == websiteId && s.Status != (byte)SettlementStatus.Cancelled)
            .ToListAsync(ct);

        var payments = await _context.SettlementPayments.AsNoTracking()
            .Where(p => p.WebsiteID == websiteId)
            .ToListAsync(ct);

        return docs
            .GroupBy(s =>
            {
                var party = SettlementMoney.PartyOf(s);
                return (party.Kind, party.Id, Currency: SettlementMoney.CurrencyOf(s));
            })
            .Select(g =>
            {
                var sample = g.First();
                var party = SettlementMoney.PartyOf(sample);
                var obligation = g.Sum(SettlementMoney.Obligation);
                var paid = g.Sum(SettlementMoney.RecognizedPaid);
                var outstanding = g.Sum(SettlementMoney.Remainder);
                var lastPay = payments
                    .Where(p => p.PartyKind == party.Kind && p.PartyId == party.Id
                                && string.Equals(p.CurrencyCode, g.Key.Currency, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(p => p.PaidAt)
                    .ThenByDescending(p => p.SettlementPaymentID)
                    .FirstOrDefault();
                DateTime? lastAt = lastPay?.PaidAt;
                decimal? lastAmount = lastPay?.Amount;
                if (lastPay is null)
                {
                    var legacy = g.Where(s => s.PaidAt is not null && SettlementMoney.RecognizedPaid(s) > 0)
                        .OrderByDescending(s => s.PaidAt)
                        .ThenByDescending(s => s.SettlementID)
                        .FirstOrDefault();
                    if (legacy?.PaidAt is DateTime paidAt)
                    {
                        lastAt = paidAt;
                        lastAmount = SettlementMoney.RecognizedPaid(legacy);
                    }
                }

                return new SettlementBalanceRow
                {
                    PartyKind = party.Kind,
                    PartyId = party.Id,
                    TargetType = sample.TargetType,
                    PartyLabel = PartyLabel(sample),
                    CurrencyCode = g.Key.Currency,
                    Obligation = SettlementMoney.Round(obligation),
                    Paid = SettlementMoney.Round(paid),
                    Outstanding = SettlementMoney.Round(outstanding),
                    OpenDocumentCount = g.Count(s => SettlementMoney.Remainder(s) > 0),
                    LastPaidAt = lastAt,
                    LastPaidAmount = lastAmount,
                };
            })
            .OrderByDescending(r => r.Outstanding > 0)
            .ThenBy(r => r.PartyLabel)
            .ToList();
    }

    public async Task<bool> CancelAsync(int settlementId, string? note, int? memberId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var s = await _context.Settlements.FirstOrDefaultAsync(x => x.SettlementID == settlementId, ct);
        if (s is null) return false;
        if (s.Status is (byte)SettlementStatus.Paid or (byte)SettlementStatus.PartiallyPaid) return false;
        if (s.PaidAmount > 0) return false;

        s.Status = (byte)SettlementStatus.Cancelled;
        if (!string.IsNullOrWhiteSpace(note))
            s.Note = string.IsNullOrWhiteSpace(s.Note) ? note.Trim() : $"{s.Note} | Cancelled: {note.Trim()}";
        s.ApprovedByMemberID ??= memberId;
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<SettlementFxReportRow>> GetFxReportAsync(
        int websiteId, DateOnly? from, DateOnly? to, int? vendorId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var q = _context.Settlements.AsNoTracking()
            .Include(s => s.Vendor)
            .Include(s => s.Supplier)
            .Include(s => s.TargetWebsite)
            .Where(s => s.WebsiteID == websiteId
                        && s.Status != (byte)SettlementStatus.Cancelled);

        if (from is DateOnly f)
        {
            var fromDt = f.ToDateTime(TimeOnly.MinValue);
            q = q.Where(s => s.CreatedAt >= fromDt);
        }
        if (to is DateOnly t)
        {
            var toDt = t.ToDateTime(TimeOnly.MaxValue);
            q = q.Where(s => s.CreatedAt <= toDt);
        }
        if (vendorId is int vid)
            q = q.Where(s => s.VendorID == vid);

        var rows = await q
            .OrderByDescending(s => s.CreatedAt)
            .Take(500)
            .ToListAsync(ct);

        return rows.Select(s => new SettlementFxReportRow
        {
            SettlementID = s.SettlementID,
            CreatedAt = s.CreatedAt,
            VendorName = s.Vendor?.Name,
            PartyLabel = s.Vendor?.Name ?? s.Supplier?.Name ?? s.TargetWebsite?.BrandName,
            Status = s.Status,
            SourceCurrencyCode = s.SourceCurrencyCode ?? s.CurrencyCode,
            SourceNetAmount = s.SourceNetAmount,
            SourceTaxAmount = s.SourceTaxAmount,
            SourceTotalAmount = s.SourceTotalAmount > 0 ? s.SourceTotalAmount : s.TotalAmount,
            BridgeUsdAmount = s.BridgeUsdAmount,
            SettleCurrencyCode = s.CurrencyCode,
            NetAmount = s.NetAmount,
            TaxAmount = s.TaxAmount,
            TotalAmount = s.TotalAmount,
            ExchangeRateToUsd = s.ExchangeRateToUsd,
            ExchangeRateUsdToSettle = s.ExchangeRateUsdToSettle,
            Note = s.Note,
        }).ToList();
    }

    private async Task<SettlementPayResult> PayInNewContextAsync(SettlementPayRequest request, CancellationToken ct)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);
        return await PayAsync(_context, request, ct);
    }

    private async Task<SettlementPayResult> PayAsync(AppDbContext _context, SettlementPayRequest request, CancellationToken ct)
    {
        var currency = (request.CurrencyCode ?? "").Trim().ToUpperInvariant();
        if (currency.Length == 0) return SettlementPayResult.Fail("Currency is required.");

        var open = await _context.Settlements
            .Where(s => s.WebsiteID == request.WebsiteId
                        && s.Status != (byte)SettlementStatus.Paid
                        && s.Status != (byte)SettlementStatus.Cancelled)
            .OrderBy(s => s.CreatedAt)
            .ThenBy(s => s.SettlementID)
            .ToListAsync(ct);

        var docs = open.Where(s =>
        {
            var party = SettlementMoney.PartyOf(s);
            if (party.Kind != request.PartyKind || party.Id != request.PartyId) return false;
            if (!string.Equals(SettlementMoney.CurrencyOf(s), currency, StringComparison.OrdinalIgnoreCase)) return false;
            if (request.SettlementId is int only && s.SettlementID != only) return false;
            return SettlementMoney.Remainder(s) > 0;
        }).ToList();

        if (docs.Count == 0) return SettlementPayResult.Fail("Nothing is left to settle.");

        var outstanding = SettlementMoney.Round(docs.Sum(SettlementMoney.Remainder));
        var amount = request.Amount is null ? outstanding : SettlementMoney.Round(request.Amount.Value);
        if (amount <= 0) return SettlementPayResult.Fail("Amount must be greater than zero.");
        if (amount > outstanding + SettlementMoney.Tolerance)
            return SettlementPayResult.Fail("Amount is more than the outstanding balance.");
        if (amount > outstanding) amount = outstanding;

        var now = DateTime.UtcNow;
        var left = amount;
        var slices = new List<(Settlement Doc, decimal Amount)>();
        foreach (var doc in docs)
        {
            if (left <= SettlementMoney.Tolerance) break;
            var rem = SettlementMoney.Remainder(doc);
            var slice = left < rem ? left : rem;
            slice = SettlementMoney.Round(slice);
            if (slice <= 0) continue;
            var obligation = SettlementMoney.Obligation(doc);
            var paid = SettlementMoney.RecognizedPaid(doc) + slice;
            if (paid + SettlementMoney.Tolerance >= obligation)
            {
                doc.PaidAmount = obligation;
                doc.Status = (byte)SettlementStatus.Paid;
            }
            else
            {
                doc.PaidAmount = SettlementMoney.Round(paid);
                doc.Status = (byte)SettlementStatus.PartiallyPaid;
            }
            doc.PaidAt = now;
            doc.BankAccountID = request.BankAccountId ?? doc.BankAccountID;
            if (!string.IsNullOrWhiteSpace(request.PaymentRef))
                doc.PaymentRefNumber = request.PaymentRef.Trim();
            doc.ApprovedByMemberID ??= request.MemberId;
            slices.Add((doc, slice));
            left = SettlementMoney.Round(left - slice);
        }

        var applied = SettlementMoney.Round(slices.Sum(s => s.Amount));
        if (applied <= 0) return SettlementPayResult.Fail("Nothing is left to settle.");

        var note = string.Join(", ", slices.Select(s => $"S-{s.Doc.SettlementID}:{s.Amount:0.####}"));
        if (note.Length > 500) note = note[..500];
        var payment = new SettlementPayment
        {
            WebsiteID = request.WebsiteId,
            PartyKind = request.PartyKind,
            PartyId = request.PartyId,
            CurrencyCode = currency,
            Amount = applied,
            OutstandingBefore = outstanding,
            OutstandingAfter = SettlementMoney.Round(outstanding - applied),
            BankAccountID = request.BankAccountId,
            PaymentRefNumber = string.IsNullOrWhiteSpace(request.PaymentRef) ? null : request.PaymentRef.Trim(),
            Note = note,
            CreatedByMemberID = request.MemberId,
            PaidAt = now,
        };
        foreach (var slice in slices)
        {
            payment.Allocations.Add(new SettlementPaymentAllocation
            {
                SettlementID = slice.Doc.SettlementID,
                Amount = slice.Amount,
            });
        }
        _context.SettlementPayments.Add(payment);
        await _context.SaveChangesAsync(ct);

        foreach (var slice in slices)
        {
            var obligation = SettlementMoney.Obligation(slice.Doc);
            var usd = obligation > 0
                ? SettlementMoney.Round(slice.Doc.BridgeUsdAmount * slice.Amount / obligation)
                : 0;
            try
            {
                await _ledger.PostAsync(new PostFinancialEntryRequest
                {
                    WebsiteId = slice.Doc.WebsiteID,
                    TransactionType = FinancialTransactionTypes.SettlementPaid,
                    Flow = FinancialFlow.Out,
                    Amount = slice.Amount,
                    AmountUsd = usd,
                    CurrencyCode = currency,
                    Title = $"Settlement S-{slice.Doc.SettlementID} paid",
                    Description = payment.PaymentRefNumber,
                    ReportToTax = true,
                    VendorVisible = true,
                    VendorId = slice.Doc.VendorID,
                    SettlementId = slice.Doc.SettlementID,
                    MemberId = request.MemberId,
                    MetaJson = "{\"asset\":\"bank\"}",
                }, ct);
            }
            catch { /* books must not block the recorded payment */ }
        }

        return SettlementPayResult.Ok(applied, payment.OutstandingAfter, payment.SettlementPaymentID);
    }

    private static string PartyLabel(Settlement s)
    {
        var party = SettlementMoney.PartyOf(s);
        return party.Kind switch
        {
            SettlementPartyKind.Vendor => s.Vendor?.Name ?? $"Vendor {party.Id}",
            SettlementPartyKind.Website => s.TargetWebsite?.BrandName ?? $"Website {party.Id}",
            SettlementPartyKind.Supplier => s.Supplier?.Name ?? $"Supplier {party.Id}",
            _ => $"S-{party.Id}",
        };
    }
}
