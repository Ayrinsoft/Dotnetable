using Dotnetable.Application.DTOs;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Entities;
using Dotnetable.Infrastructure.Data;
using Dotnetable.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Dotnetable.Infrastructure.Services;

public class JournalService : IJournalService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public JournalService(IDbContextFactory<AppDbContext> contextFactory) => _contextFactory = contextFactory;

    public async Task<PagedResult<JournalEntryDto>> GetPagedAsync(
        int websiteId, DateOnly? from, DateOnly? to, bool? posted, GridQuery query,
        bool? reportToTax = null, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var q = _context.JournalEntries.AsNoTracking()
            .Include(j => j.JournalEntryLines)
            .Where(j => j.WebsiteID == websiteId);
        if (from is DateOnly f) q = q.Where(j => j.EntryDate >= f);
        if (to is DateOnly t) q = q.Where(j => j.EntryDate <= t);
        if (posted is bool p) q = q.Where(j => j.IsPosted == p);
        if (reportToTax is bool tax) q = q.Where(j => j.ReportToTax == tax);

        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(j => j.EntryDate).ThenByDescending(j => j.JournalEntryID)
            .Skip(query.Skip).Take(query.Take).ToListAsync(ct);
        return new PagedResult<JournalEntryDto>
        {
            Items = items.Select(MapDto).ToList(),
            TotalCount = total,
        };
    }

    public async Task<JournalEntryDto?> GetByIdAsync(int journalEntryId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var j = await _context.JournalEntries.AsNoTracking()
            .Include(x => x.JournalEntryLines).ThenInclude(l => l.ChartOfAccount)
            .FirstOrDefaultAsync(x => x.JournalEntryID == journalEntryId, ct);
        return j is null ? null : MapDto(j);
    }

    public async Task<(bool Success, string? Error, JournalEntry? Entry)> CreateDraftAsync(
        int websiteId, DateOnly entryDate, string? description, string currencyCode,
        bool reportToTax, IReadOnlyList<JournalLineDto> lines, int? memberId,
        string? sourceType = null, string? sourceKey = null, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var (ok, err) = ValidateLines(lines);
        if (!ok) return (false, err, null);
        var accountsError = await AccountsBelongToWebsite(_context, websiteId, lines, ct);
        if (accountsError is not null) return (false, accountsError, null);
        currencyCode = string.IsNullOrWhiteSpace(currencyCode) ? "USD" : currencyCode.Trim().ToUpperInvariant();
        if (!await _context.Currencies.AnyAsync(c => c.CurrencyCode == currencyCode, ct))
            return (false, "Unknown currency.", null);

        if (!string.IsNullOrWhiteSpace(sourceKey)
            && await _context.JournalEntries.AnyAsync(j => j.WebsiteID == websiteId && j.SourceKey == sourceKey, ct))
            return (false, "Journal already exists for this source.", null);

        var period = await OpenPeriod(_context, websiteId, entryDate, ct);
        if (period.Error is not null) return (false, period.Error, null);
        var periodId = period.Id;

        var seq = await NextNumberAsync(_context, websiteId, entryDate, ct);
        var entry = new JournalEntry
        {
            WebsiteID = websiteId,
            EntryNumber = $"JE-{entryDate:yyyyMM}-{seq:D5}",
            EntryDate = entryDate,
            Description = Clip(description, 500),
            SourceType = sourceType,
            SourceKey = sourceKey,
            CurrencyCode = currencyCode,
            ReportToTax = reportToTax,
            FiscalPeriodID = periodId,
            IsPosted = false,
            CreatedByMemberID = memberId,
            CreatedAt = DateTime.UtcNow,
        };
        foreach (var line in lines.Where(l => l.Debit > 0 || l.Credit > 0))
        {
            entry.JournalEntryLines.Add(new JournalEntryLine
            {
                ChartOfAccountID = line.ChartOfAccountID,
                Debit = Round(line.Debit),
                Credit = Round(line.Credit),
                Description = Clip(line.Description, 300),
                PartyKind = line.PartyKind,
                PartyId = line.PartyId,
            });
        }
        _context.JournalEntries.Add(entry);
        await _context.SaveChangesAsync(ct);
        return (true, null, entry);
    }

    public async Task<(bool Success, string? Error)> UpdateDraftAsync(
        int journalEntryId, DateOnly entryDate, string? description, string currencyCode,
        bool reportToTax, IReadOnlyList<JournalLineDto> lines, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);
        var entry = await _context.JournalEntries.Include(j => j.JournalEntryLines)
            .FirstOrDefaultAsync(j => j.JournalEntryID == journalEntryId, ct);
        if (entry is null) return (false, "Journal not found.");
        if (entry.IsPosted || entry.IsReversed) return (false, "A posted journal is sealed. Reverse it instead of editing it.");
        if (!string.IsNullOrEmpty(entry.SourceKey) || (entry.SourceType is not null && entry.SourceType != "Manual"))
            return (false, "This journal was posted by the system. Reverse it instead of editing it.");

        var (ok, err) = ValidateLines(lines);
        if (!ok) return (false, err);
        currencyCode = string.IsNullOrWhiteSpace(currencyCode) ? "USD" : currencyCode.Trim().ToUpperInvariant();
        if (!await _context.Currencies.AnyAsync(c => c.CurrencyCode == currencyCode, ct))
            return (false, "Unknown currency.");
        var accountsError = await AccountsBelongToWebsite(_context, entry.WebsiteID, lines, ct);
        if (accountsError is not null) return (false, accountsError);

        var period = await OpenPeriod(_context, entry.WebsiteID, entryDate, ct);
        if (period.Error is not null) return (false, period.Error);

        entry.EntryDate = entryDate;
        entry.Description = Clip(description, 500);
        entry.CurrencyCode = currencyCode;
        entry.ReportToTax = reportToTax;
        entry.FiscalPeriodID = period.Id;
        entry.SourceType = "Manual";
        _context.JournalEntryLines.RemoveRange(entry.JournalEntryLines);
        entry.JournalEntryLines.Clear();
        foreach (var line in lines.Where(l => l.Debit > 0 || l.Credit > 0))
        {
            entry.JournalEntryLines.Add(new JournalEntryLine
            {
                ChartOfAccountID = line.ChartOfAccountID,
                Debit = Round(line.Debit),
                Credit = Round(line.Credit),
                Description = Clip(line.Description, 300),
                PartyKind = line.PartyKind,
                PartyId = line.PartyId,
            });
        }
        await _context.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> PostAsync(int journalEntryId, int? memberId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var entry = await _context.JournalEntries
            .Include(j => j.JournalEntryLines)
            .FirstOrDefaultAsync(j => j.JournalEntryID == journalEntryId, ct);
        if (entry is null) return (false, "Journal not found.");
        if (entry.IsPosted) return (false, "Already posted.");
        if (entry.IsReversed) return (false, "Reversed entry cannot be posted.");

        var debit = entry.JournalEntryLines.Sum(l => l.Debit);
        var credit = entry.JournalEntryLines.Sum(l => l.Credit);
        if (debit <= 0 || debit != credit)
            return (false, "Journal must be balanced (total debit = total credit > 0).");

        var closed = await _context.FiscalPeriods.AnyAsync(p =>
            p.WebsiteID == entry.WebsiteID && p.IsClosed
            && p.PeriodFrom <= entry.EntryDate && p.PeriodTo >= entry.EntryDate, ct);
        if (closed) return (false, "Fiscal period is closed.");

        entry.IsPosted = true;
        entry.PostedAt = DateTime.UtcNow;
        entry.PostedByMemberID = memberId;
        await _context.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Success, string? Error, JournalEntry? Reversal)> ReverseAsync(
        int journalEntryId, int? memberId, string? note, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var original = await _context.JournalEntries
            .Include(j => j.JournalEntryLines)
            .FirstOrDefaultAsync(j => j.JournalEntryID == journalEntryId, ct);
        if (original is null) return (false, "Journal not found.", null);
        if (!original.IsPosted) return (false, "Only posted journals can be reversed.", null);
        if (original.IsReversed) return (false, "Already reversed.", null);

        var lines = original.JournalEntryLines.Select(l => new JournalLineDto
        {
            ChartOfAccountID = l.ChartOfAccountID,
            Debit = l.Credit,
            Credit = l.Debit,
            Description = l.Description,
            PartyKind = l.PartyKind,
            PartyId = l.PartyId,
        }).ToList();

        var (ok, err, rev) = await CreateDraftAsync(
            original.WebsiteID, DateOnly.FromDateTime(DateTime.UtcNow),
            note ?? $"Reversal of {original.EntryNumber}",
            original.CurrencyCode, original.ReportToTax, lines, memberId,
            "Reversal", $"REV:{original.JournalEntryID}", ct);
        if (!ok || rev is null) return (false, err, null);

        // CreateDraft saves on its own context, so the caller's copy of the reversal is detached.
        await using (var link = await _contextFactory.CreateDbContextAsync(ct))
        {
            var saved = await link.JournalEntries.FirstAsync(j => j.JournalEntryID == rev.JournalEntryID, ct);
            saved.ReversesJournalEntryID = original.JournalEntryID;
            await link.SaveChangesAsync(ct);
        }
        rev.ReversesJournalEntryID = original.JournalEntryID;
        original.IsReversed = true;
        await _context.SaveChangesAsync(ct);

        var post = await PostAsync(rev.JournalEntryID, memberId, ct);
        if (!post.Success) return (false, post.Error, rev);
        return (true, null, rev);
    }

    private static (bool Ok, string? Error) ValidateLines(IReadOnlyList<JournalLineDto> lines)
    {
        if (lines.Count == 0) return (false, "At least one line is required.");
        var debit = lines.Sum(l => l.Debit);
        var credit = lines.Sum(l => l.Credit);
        if (debit <= 0 || debit != credit)
            return (false, "Lines must balance (Σ debit = Σ credit > 0).");
        if (lines.Any(l => l.Debit < 0 || l.Credit < 0 || (l.Debit > 0 && l.Credit > 0)))
            return (false, "Each line must have debit or credit (not both, not negative).");
        return (true, null);
    }

    private static async Task<string?> AccountsBelongToWebsite(
        AppDbContext context, int websiteId, IReadOnlyList<JournalLineDto> lines, CancellationToken ct)
    {
        var ids = lines.Where(l => l.Debit > 0 || l.Credit > 0).Select(l => l.ChartOfAccountID).Distinct().ToList();
        if (ids.Count == 0) return "Choose an account on each line.";
        var found = await context.ChartOfAccounts.CountAsync(
            a => a.WebsiteID == websiteId && a.IsActive && ids.Contains(a.ChartOfAccountID), ct);
        return found == ids.Count ? null : "Each line needs an active account on this website.";
    }

    private static async Task<(int? Id, string? Error)> OpenPeriod(
        AppDbContext context, int websiteId, DateOnly entryDate, CancellationToken ct)
    {
        var period = await context.FiscalPeriods.AsNoTracking()
            .Where(p => p.WebsiteID == websiteId && p.PeriodFrom <= entryDate && p.PeriodTo >= entryDate)
            .OrderByDescending(p => p.PeriodFrom)
            .FirstOrDefaultAsync(ct);
        if (period is null)
            return (null, "No fiscal period covers this date. Generate periods under Finance → Fiscal periods.");
        if (period.IsClosed)
            return (null, "Fiscal period is closed for this date. Closed periods are report-only.");
        return (period.FiscalPeriodID, null);
    }

    private static string? Clip(string? value, int max)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var trimmed = value.Trim();
        return trimmed.Length <= max ? trimmed : trimmed[..max];
    }

    private static decimal Round(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    private static async Task<int> NextNumberAsync(AppDbContext context, int websiteId, DateOnly entryDate, CancellationToken ct)
    {
        var prefix = $"JE-{entryDate:yyyyMM}-";
        var numbers = await context.JournalEntries.AsNoTracking()
            .Where(j => j.WebsiteID == websiteId && j.EntryNumber.StartsWith(prefix))
            .Select(j => j.EntryNumber)
            .ToListAsync(ct);
        var seq = 0;
        foreach (var number in numbers)
        {
            var tail = number.Length > prefix.Length ? number[prefix.Length..] : "";
            if (int.TryParse(tail, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var parsed) && parsed > seq)
                seq = parsed;
        }
        return seq + 1;
    }

    private static JournalEntryDto MapDto(JournalEntry j)
    {
        var lines = j.JournalEntryLines.Select(l => new JournalLineDto
        {
            ChartOfAccountID = l.ChartOfAccountID,
            AccountCode = l.ChartOfAccount?.Code,
            AccountName = l.ChartOfAccount?.Name,
            Debit = l.Debit,
            Credit = l.Credit,
            Description = l.Description,
            PartyKind = l.PartyKind,
            PartyId = l.PartyId,
        }).ToList();
        return new JournalEntryDto
        {
            JournalEntryID = j.JournalEntryID,
            WebsiteID = j.WebsiteID,
            EntryNumber = j.EntryNumber,
            EntryDate = j.EntryDate,
            Description = j.Description,
            SourceType = j.SourceType,
            SourceKey = j.SourceKey,
            CurrencyCode = j.CurrencyCode,
            ReportToTax = j.ReportToTax,
            IsPosted = j.IsPosted,
            IsReversed = j.IsReversed,
            CreatedAt = j.CreatedAt,
            PostedAt = j.PostedAt,
            TotalDebit = lines.Sum(l => l.Debit),
            TotalCredit = lines.Sum(l => l.Credit),
            Lines = lines,
        };
    }
}
