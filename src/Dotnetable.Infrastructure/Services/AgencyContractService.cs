using System.Text.Json;
using Dotnetable.Application;
using Dotnetable.Application.Authorization;
using Dotnetable.Application.Contracts;
using Dotnetable.Application.DTOs;
using Dotnetable.Application.Financial;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Entities;
using Dotnetable.Domain.Enums;
using Dotnetable.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Dotnetable.Infrastructure.Services;

public sealed class AgencyContractService : IAgencyContractService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    private readonly IFinancialLedgerService _ledger;
    private readonly IGlProjector _gl;
    private readonly IChartOfAccountService _coa;
    private readonly IJournalService _journals;
    private readonly ICurrencyConversionService _currency;
    private readonly IAdminNotificationService _notifications;
    private readonly ITaxService _tax;
    private readonly ILogger<AgencyContractService> _logger;

    public AgencyContractService(
        IDbContextFactory<AppDbContext> contextFactory,
        IFinancialLedgerService ledger,
        IGlProjector gl,
        IChartOfAccountService coa,
        IJournalService journals,
        ICurrencyConversionService currency,
        IAdminNotificationService notifications,
        ITaxService tax,
        ILogger<AgencyContractService> logger)
    {
        _contextFactory = contextFactory;
        _ledger = ledger;
        _gl = gl;
        _coa = coa;
        _journals = journals;
        _currency = currency;
        _notifications = notifications;
        _tax = tax;
        _logger = logger;
    }

    public async Task<IReadOnlyList<AgencyContractListItem>> ListAsync(
        AgencyContractFilter filter, int viewerWebsiteId, bool viewerIsMaster, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var today = LocalToday();
        var q = context.AgencyContracts.AsNoTracking().Include(c => c.Installments).Include(c => c.ClientWebsite).AsQueryable();
        if (!viewerIsMaster)
            q = q.Where(c => c.ClientWebsiteID == viewerWebsiteId);
        else if (filter.ClientWebsiteID is int site)
            q = q.Where(c => c.ClientWebsiteID == site);
        if (filter.Kind is byte kind)
            q = q.Where(c => c.Kind == kind);
        if (filter.Status is byte status)
            q = q.Where(c => c.Status == status);

        var attention = filter.Attention?.Trim().ToLowerInvariant();
        if (attention == "ending")
        {
            var until = today.AddDays(30);
            q = q.Where(c => c.Status == (byte)AgencyContractStatus.Active && c.EndDate >= today && c.EndDate <= until);
        }
        else if (attention == "expired")
            q = q.Where(c => c.Status == (byte)AgencyContractStatus.Active && c.EndDate < today);
        else if (attention == "due")
        {
            var until = today.AddDays(7);
            q = q.Where(c => c.Status == (byte)AgencyContractStatus.Active && c.Installments.Any(i =>
                (i.Status == (byte)AgencyInstallmentStatus.Open || i.Status == (byte)AgencyInstallmentStatus.Partial)
                && i.DueDate >= today && i.DueDate <= until));
        }
        else if (attention == "overdue")
            q = q.Where(c => c.Status == (byte)AgencyContractStatus.Active && c.Installments.Any(i =>
                (i.Status == (byte)AgencyInstallmentStatus.Open || i.Status == (byte)AgencyInstallmentStatus.Partial)
                && i.DueDate < today));

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            q = q.Where(c => c.ContractNumber.Contains(term) || c.Title.Contains(term)
                || (c.DomainName != null && c.DomainName.Contains(term))
                || c.ClientWebsite.TradeName.Contains(term)
                || c.ClientWebsite.BrandName.Contains(term)
                || c.ClientWebsite.WebsiteAddress.Contains(term));
        }

        var rows = await q.OrderBy(c => c.EndDate).ThenByDescending(c => c.AgencyContractID).Take(500).ToListAsync(ct);
        return rows.Select(c => MapList(c, viewerIsMaster, today)).ToList();
    }

    public async Task<AgencyContractDetail?> GetAsync(
        int agencyContractId, int viewerWebsiteId, bool viewerIsMaster, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var contract = await context.AgencyContracts.AsNoTracking()
            .Include(c => c.Installments)
            .Include(c => c.ClientWebsite)
            .FirstOrDefaultAsync(c => c.AgencyContractID == agencyContractId, ct);
        if (contract is null) return null;
        if (!viewerIsMaster && contract.ClientWebsiteID != viewerWebsiteId) return null;
        var invoiceNumber = await context.VatInvoices.AsNoTracking()
            .Where(v => v.AgencyContractID == contract.AgencyContractID && v.Direction == (byte)VatInvoiceDirection.Issued)
            .Select(v => v.InvoiceNumber)
            .FirstOrDefaultAsync(ct);
        return MapDetail(contract, viewerIsMaster, invoiceNumber);
    }

    public async Task<(bool Success, string? Error, int AgencyContractId)> SaveDraftAsync(
        AgencyContractSaveRequest request, int memberId, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var error = await ValidateSave(context, request, ct);
        if (error is not null) return (false, error, 0);

        var (costInSale, rate, costError) = AgencyContractSchedule.ResolveCost(
            request.CostAmount, request.CostCurrencyCode, request.SaleCurrencyCode, request.FxRateToSale, request.CostInSaleCurrency);
        if (costError is not null) return (false, costError, 0);

        AgencyContract contract;
        if (request.AgencyContractID == 0)
        {
            var year = request.StartDate.Year;
            var seq = await context.AgencyContracts.CountAsync(c => c.ClientWebsiteID == request.ClientWebsiteID && c.StartDate.Year == year, ct) + 1;
            contract = new AgencyContract
            {
                ClientWebsiteID = request.ClientWebsiteID,
                ContractNumber = $"AC-{request.ClientWebsiteID}-{year}-{seq:D4}",
                Status = (byte)AgencyContractStatus.Draft,
                CreatedByMemberID = memberId > 0 ? memberId : null,
                CreatedAt = DateTime.UtcNow,
            };
            context.AgencyContracts.Add(contract);
        }
        else
        {
            contract = await context.AgencyContracts.Include(c => c.Installments)
                .FirstOrDefaultAsync(c => c.AgencyContractID == request.AgencyContractID, ct)
                ?? throw new InvalidOperationException("Contract not found.");
            if (contract.Status != (byte)AgencyContractStatus.Draft)
                return (false, "Only a draft can be edited. Cancel an unpaid active contract if the terms must change.", 0);
            context.AgencyContractInstallments.RemoveRange(contract.Installments);
            contract.Installments.Clear();
        }

        Apply(contract, request, costInSale, rate);
        var priced = AgencyContractSchedule.ApplyFinancing(
            request.Installments.Select(i => (i.DueDate, i.Amount)).ToList(),
            request.ChargeInstallmentInterest,
            AgencyContractSchedule.DefaultInterestRate);
        contract.ChargeInstallmentInterest = request.ChargeInstallmentInterest;
        contract.InterestRate = request.ChargeInstallmentInterest && priced.Count > 1
            ? AgencyContractSchedule.DefaultInterestRate
            : 0m;
        contract.FinancingAmount = priced.Sum(r => r.Interest);
        var notes = request.Installments.OrderBy(i => i.DueDate).Select(i => Clean(i.Note, 500)).ToList();
        var sequence = 1;
        for (var i = 0; i < priced.Count; i++)
        {
            var row = priced[i];
            contract.Installments.Add(new AgencyContractInstallment
            {
                Sequence = sequence++,
                DueDate = row.Due,
                PrincipalAmount = row.Principal,
                InterestAmount = row.Interest,
                TaxAmount = 0,
                Amount = row.Amount,
                PaidAmount = 0,
                Status = (byte)AgencyInstallmentStatus.Open,
                Note = i < notes.Count ? notes[i] : null,
            });
        }

        await context.SaveChangesAsync(ct);
        return (true, null, contract.AgencyContractID);
    }

    public async Task<(bool Success, string? Error)> ActivateAsync(
        int agencyContractId, int memberId, bool settleCost, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var contract = await context.AgencyContracts.Include(c => c.Installments).Include(c => c.ClientWebsite)
            .FirstOrDefaultAsync(c => c.AgencyContractID == agencyContractId, ct);
        if (contract is null) return (false, "Contract not found.");
        if (contract.Status != (byte)AgencyContractStatus.Draft) return (false, "Only a draft can be activated.");
        if (contract.Installments.Count == 0) return (false, "Add installments before activating.");

        var periodError = await RequireOpenPeriod(context, contract.StartDate, ct);
        if (periodError is not null) return (false, periodError);

        var agency = await context.Websites.AsNoTracking()
            .FirstAsync(w => w.WebsiteID == AppConstants.MasterWebsiteId, ct);
        var (netIncome, tax, pricesIncludeTax) = await ServiceTaxAsync(agency, contract, ct);
        var financing = contract.Installments.Sum(i => i.InterestAmount);

        var group = Guid.NewGuid();
        if (netIncome > 0)
            await PostMoneyAsync(contract, FinancialTransactionTypes.AgencyContractRevenue, FinancialFlow.Component,
                netIncome, contract.SaleCurrencyCode, contract.StartDate, group,
                $"Contract {contract.ContractNumber} billed", memberId, ct);
        if (tax > 0)
            await PostMoneyAsync(contract, FinancialTransactionTypes.AgencyContractTax, FinancialFlow.Component,
                tax, contract.SaleCurrencyCode, contract.StartDate, group,
                $"Contract {contract.ContractNumber} tax", memberId, ct);
        if (financing > 0)
            await PostMoneyAsync(contract, FinancialTransactionTypes.AgencyContractFinancing, FinancialFlow.Component,
                financing, contract.SaleCurrencyCode, contract.StartDate, group,
                $"Contract {contract.ContractNumber} installment financing", memberId, ct);
        if (contract.CostInSaleCurrency > 0)
            await PostMoneyAsync(contract, FinancialTransactionTypes.AgencyContractCost, FinancialFlow.Component,
                contract.CostInSaleCurrency, contract.SaleCurrencyCode, contract.StartDate, group,
                $"Contract {contract.ContractNumber} supplier cost", memberId, ct);

        if (netIncome > 0 || tax > 0 || financing > 0 || contract.CostInSaleCurrency > 0)
        {
            var posted = await ProjectOrRollbackAsync(context, group, ct);
            if (posted is not null) return (false, posted);
            contract.RecognitionEventGroupId = group;
        }

        ApplyTaxToInstallments(contract, tax, pricesIncludeTax);
        contract.TaxAmount = tax;
        contract.PricesIncludeTax = pricesIncludeTax;
        contract.FinancingAmount = financing;
        var hasInvoice = await context.VatInvoices.AnyAsync(v => v.AgencyContractID == contract.AgencyContractID, ct);
        if (contract.ReportToTax && !hasInvoice)
            AddTaxInvoice(context, contract, agency, contract.ClientWebsite, netIncome, tax, financing, pricesIncludeTax, memberId);

        contract.Status = (byte)AgencyContractStatus.Active;
        contract.UpdatedAt = DateTime.UtcNow;
        try
        {
            await context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "Tax invoice for {Contract} was not stored. The contract is still activated.", contract.ContractNumber);
            var pending = context.ChangeTracker.Entries<VatInvoice>().Where(e => e.State == EntityState.Added).ToList();
            var pendingLines = context.ChangeTracker.Entries<VatInvoiceLine>().Where(e => e.State == EntityState.Added).ToList();
            foreach (var line in pendingLines) line.State = EntityState.Detached;
            foreach (var invoice in pending) invoice.State = EntityState.Detached;
            await context.SaveChangesAsync(ct);
        }

        if (settleCost && contract.CostInSaleCurrency > 0)
        {
            var cost = await SettleCostAsync(contract.AgencyContractID, contract.StartDate, memberId, ct);
            if (!cost.Success)
                return (true, "The contract is active, but the supplier cost was not marked paid: " + cost.Error);
        }
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> CancelAsync(
        int agencyContractId, int memberId, string? reason, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var contract = await context.AgencyContracts.Include(c => c.Installments)
            .FirstOrDefaultAsync(c => c.AgencyContractID == agencyContractId, ct);
        if (contract is null) return (false, "Contract not found.");
        if (contract.Status == (byte)AgencyContractStatus.Cancelled) return (false, "Already cancelled.");
        if (contract.Status == (byte)AgencyContractStatus.Completed) return (false, "A completed contract stays on the books.");
        if (contract.Status == (byte)AgencyContractStatus.Renewed) return (false, "A renewed contract stays on the books. The next term is a separate contract.");
        if (contract.Installments.Any(i => i.PaidAmount > 0))
            return (false, "This contract already has payments. Waive the remainder or leave it active.");

        if (contract.Status == (byte)AgencyContractStatus.Active)
        {
            var reverseError = await ReverseGroupAsync(context, contract.RecognitionEventGroupId, memberId, reason, ct);
            if (reverseError is not null) return (false, reverseError);
            reverseError = await ReverseGroupAsync(context, contract.CostPaymentEventGroupId, memberId, reason, ct);
            if (reverseError is not null) return (false, reverseError);
            await RetireGroupsAsync(context, contract.RecognitionEventGroupId, contract.CostPaymentEventGroupId, ct);
            var invoices = await context.VatInvoices.Include(v => v.Lines)
                .Where(v => v.AgencyContractID == contract.AgencyContractID).ToListAsync(ct);
            context.VatInvoiceLines.RemoveRange(invoices.SelectMany(v => v.Lines));
            context.VatInvoices.RemoveRange(invoices);
        }

        contract.Status = (byte)AgencyContractStatus.Cancelled;
        contract.CancelledAt = DateTime.UtcNow;
        contract.CancelReason = Clean(reason, 500);
        contract.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> RecordPaymentAsync(
        int installmentId, decimal amount, DateOnly paidOn, string? note, int memberId, CancellationToken ct = default)
    {
        amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        if (amount <= 0) return (false, "Enter the amount received.");

        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var row = await context.AgencyContractInstallments.Include(i => i.AgencyContract).ThenInclude(c => c.ClientWebsite)
            .FirstOrDefaultAsync(i => i.AgencyContractInstallmentID == installmentId, ct);
        if (row is null) return (false, "Installment not found.");
        var contract = row.AgencyContract;
        if (contract.Status != (byte)AgencyContractStatus.Active) return (false, "Payments are recorded on active contracts.");
        if (row.Status == (byte)AgencyInstallmentStatus.Waived) return (false, "This installment was waived.");
        var remaining = row.Amount - row.PaidAmount;
        if (amount > remaining + 0.009m) return (false, "That is more than the remaining installment.");

        var periodError = await RequireOpenPeriod(context, paidOn, ct);
        if (periodError is not null) return (false, periodError);

        var group = Guid.NewGuid();
        await PostMoneyAsync(contract, FinancialTransactionTypes.AgencyContractReceipt, FinancialFlow.In,
            amount, contract.SaleCurrencyCode, paidOn, group,
            $"Contract {contract.ContractNumber} installment {row.Sequence}", memberId, ct, installmentId);
        var posted = await ProjectOrRollbackAsync(context, group, ct);
        if (posted is not null) return (false, posted);

        row.PaidAmount = Math.Round(row.PaidAmount + amount, 2, MidpointRounding.AwayFromZero);
        row.PaidAt = DateTime.UtcNow;
        row.Status = row.PaidAmount + 0.009m >= row.Amount
            ? (byte)AgencyInstallmentStatus.Paid
            : (byte)AgencyInstallmentStatus.Partial;
        if (!string.IsNullOrWhiteSpace(note))
            row.Note = Clean(note, 500);
        contract.UpdatedAt = DateTime.UtcNow;
        await MaybeCompleteAsync(context, contract, ct);
        await context.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> WaiveRemainingAsync(
        int installmentId, int memberId, string? note, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var row = await context.AgencyContractInstallments.Include(i => i.AgencyContract).ThenInclude(c => c.ClientWebsite)
            .FirstOrDefaultAsync(i => i.AgencyContractInstallmentID == installmentId, ct);
        if (row is null) return (false, "Installment not found.");
        var contract = row.AgencyContract;
        if (contract.Status != (byte)AgencyContractStatus.Active) return (false, "Only an active contract can waive an installment.");
        var remaining = Math.Round(row.Amount - row.PaidAmount, 2, MidpointRounding.AwayFromZero);
        if (remaining <= 0) return (false, "Nothing left to waive.");

        var today = LocalToday();
        var periodError = await RequireOpenPeriod(context, today, ct);
        if (periodError is not null) return (false, periodError);

        var (income, tax, financing) = SplitWaiver(row);
        var group = Guid.NewGuid();
        if (income > 0)
            await PostMoneyAsync(contract, FinancialTransactionTypes.AgencyContractWaiver, FinancialFlow.Component,
                income, contract.SaleCurrencyCode, today, group,
                $"Contract {contract.ContractNumber} installment {row.Sequence} waived", memberId, ct, installmentId);
        if (tax > 0)
            await PostMoneyAsync(contract, FinancialTransactionTypes.AgencyContractTaxWaiver, FinancialFlow.Component,
                tax, contract.SaleCurrencyCode, today, group,
                $"Contract {contract.ContractNumber} installment {row.Sequence} tax waived", memberId, ct, installmentId);
        if (financing > 0)
            await PostMoneyAsync(contract, FinancialTransactionTypes.AgencyContractFinancingWaiver, FinancialFlow.Component,
                financing, contract.SaleCurrencyCode, today, group,
                $"Contract {contract.ContractNumber} installment {row.Sequence} financing waived", memberId, ct, installmentId);
        var posted = await ProjectOrRollbackAsync(context, group, ct);
        if (posted is not null) return (false, posted);

        row.Status = (byte)AgencyInstallmentStatus.Waived;
        if (!string.IsNullOrWhiteSpace(note))
            row.Note = Clean(note, 500);
        contract.UpdatedAt = DateTime.UtcNow;
        await MaybeCompleteAsync(context, contract, ct);
        await context.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> SettleCostAsync(
        int agencyContractId, DateOnly paidOn, int memberId, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var contract = await context.AgencyContracts.Include(c => c.ClientWebsite)
            .FirstOrDefaultAsync(c => c.AgencyContractID == agencyContractId, ct);
        if (contract is null) return (false, "Contract not found.");
        if (contract.Status != (byte)AgencyContractStatus.Active) return (false, "Activate the contract before settling the supplier cost.");
        if (contract.CostSettledAt is not null) return (false, "The supplier cost is already settled.");
        if (contract.CostInSaleCurrency <= 0) return (false, "This contract has no supplier cost to settle.");

        var periodError = await RequireOpenPeriod(context, paidOn, ct);
        if (periodError is not null) return (false, periodError);

        var group = Guid.NewGuid();
        await PostMoneyAsync(contract, FinancialTransactionTypes.AgencyContractCostPayment, FinancialFlow.Out,
            contract.CostInSaleCurrency, contract.SaleCurrencyCode, paidOn, group,
            $"Contract {contract.ContractNumber} supplier paid", memberId, ct);
        var posted = await ProjectOrRollbackAsync(context, group, ct);
        if (posted is not null) return (false, posted);

        contract.CostPaymentEventGroupId = group;
        contract.CostSettledAt = DateTime.UtcNow;
        contract.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task SweepRemindersAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var today = LocalToday();
        var contracts = await context.AgencyContracts
            .Include(c => c.Installments)
            .Include(c => c.ClientWebsite)
            .Include(c => c.Reminders)
            .Where(c => c.Status == (byte)AgencyContractStatus.Active)
            .ToListAsync(ct);

        foreach (var contract in contracts)
        {
            try
            {
                await RemindContractAsync(context, contract, today, ct);
                await MaybeCompleteAsync(context, contract, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "Agency contract reminder failed for {Contract}", contract.ContractNumber);
            }
        }
        await context.SaveChangesAsync(ct);
    }

    private async Task RemindContractAsync(AppDbContext context, AgencyContract contract, DateOnly today, CancellationToken ct)
    {
        var site = SiteLabel(contract.ClientWebsite);
        var url = $"/finance/contracts/{contract.AgencyContractID}";
        var paymentNotice = contract.PaymentNoticeDays <= 0 ? AgencyContractSchedule.DefaultPaymentNoticeDays : contract.PaymentNoticeDays;
        var renewalNotice = contract.RenewalNoticeDays <= 0 ? AgencyContractSchedule.DefaultRenewalNoticeDays : contract.RenewalNoticeDays;

        foreach (var row in contract.Installments.Where(i =>
                     i.Status == (byte)AgencyInstallmentStatus.Open || i.Status == (byte)AgencyInstallmentStatus.Partial))
        {
            var days = row.DueDate.DayNumber - today.DayNumber;
            var remaining = row.Amount - row.PaidAmount;
            if (remaining <= 0) continue;
            var inWindow = days >= 0 && days <= paymentNotice;
            await SendEveryOtherDayAsync(context, contract, row.AgencyContractInstallmentID, AgencyReminderKind.PaymentDue,
                inWindow, today, includeClient: true,
                days == 0 ? $"Payment due today — {site}" : $"Payment due — {site}",
                $"{AgencyContractText.KindName(contract.Kind)} {contract.ContractNumber} for {site}: installment {row.Sequence} of {remaining:0.##} {contract.SaleCurrencyCode} is due on {row.DueDate:yyyy-MM-dd} ({days} days).",
                url, AdminNotificationType.AgencyContractPayment, ct);
        }

        var endDays = contract.EndDate.DayNumber - today.DayNumber;
        if (contract.RenewalPriceSetAt is null && endDays <= renewalNotice)
        {
            if (await TryApplyFixedTariffAsync(context, contract, ct))
            {
                await SendEveryOtherDayAsync(context, contract, null, AgencyReminderKind.PriceUpdate,
                    inWindow: true, today, includeClient: false,
                    $"Renewal price applied — {site}",
                    $"A fixed price was applied to {contract.ContractNumber} for {site}: {contract.RenewalSaleAmount:0.##} {contract.RenewalSaleCurrencyCode}. Client expiry notices use this price.",
                    url, AdminNotificationType.AgencyContractPrice, ct);
            }
        }

        if (contract.RenewalPriceSetAt is null && endDays <= renewalNotice)
        {
            await SendEveryOtherDayAsync(context, contract, null, AgencyReminderKind.PriceUpdate,
                inWindow: true, today, includeClient: false,
                $"Set the renewal price — {site}",
                $"{AgencyContractText.KindName(contract.Kind)} {contract.ContractNumber} for {site} ends on {contract.EndDate:yyyy-MM-dd}. Set the next price before the client is told the contract is ending. There is no fixed price for this contract.",
                url, AdminNotificationType.AgencyContractPrice, ct);
        }

        var priceReady = contract.RenewalPriceSetAt is not null;
        await SendEveryOtherDayAsync(context, contract, null, AgencyReminderKind.ContractExpiring,
            priceReady && endDays >= 0 && endDays <= paymentNotice, today, includeClient: true,
            endDays == 0 ? $"Contract ends today — {site}" : $"Contract ending — {site}",
            $"{AgencyContractText.KindName(contract.Kind)} {contract.ContractNumber} for {site} ends on {contract.EndDate:yyyy-MM-dd} ({endDays} days). Next term: {contract.RenewalSaleAmount:0.##} {contract.RenewalSaleCurrencyCode}.",
            url, AdminNotificationType.AgencyContractExpiring, ct);

        if (contract.IncludeSupport && contract.SupportEndDate is DateOnly supportEnd)
        {
            var supportDays = supportEnd.DayNumber - today.DayNumber;
            await SendEveryOtherDayAsync(context, contract, null, AgencyReminderKind.SupportExpiring,
                supportDays >= 0 && supportDays <= paymentNotice, today, includeClient: true,
                $"Support ending — {site}",
                $"Included support on {contract.ContractNumber} for {site} ends on {supportEnd:yyyy-MM-dd} ({supportDays} days).",
                url, AdminNotificationType.AgencyContractExpiring, ct);
        }
    }

    private async Task SendEveryOtherDayAsync(
        AppDbContext context, AgencyContract contract, int? installmentId, AgencyReminderKind kind,
        bool inWindow, DateOnly today, bool includeClient,
        string title, string message, string url, AdminNotificationType type, CancellationToken ct)
    {
        var installmentKey = installmentId ?? 0;
        var last = LastSentOn(contract, installmentKey, kind);
        if (!AgencyContractSchedule.DueForEveryOtherDay(inWindow, today, last)) return;
        if (contract.Reminders.Any(r =>
                r.AgencyContractInstallmentID == installmentKey && r.Kind == (byte)kind && r.ThresholdDays == today.DayNumber))
            return;

        contract.Reminders.Add(new AgencyContractReminder
        {
            AgencyContractID = contract.AgencyContractID,
            AgencyContractInstallmentID = installmentKey,
            Kind = (byte)kind,
            ThresholdDays = today.DayNumber,
            SentAt = DateTime.UtcNow,
        });
        await context.SaveChangesAsync(ct);

        try
        {
            if (includeClient)
            {
                await _notifications.NotifySiteAdminsAsync(
                    contract.ClientWebsiteID, type, title, message, url, contract.AgencyContractID, ct);
            }
            await _notifications.NotifyRoleAsync(
                AppConstants.MasterWebsiteId,
                [RoleKeys.AccountingView, RoleKeys.PaymentsView],
                type, title, message, url, contract.AgencyContractID, ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to deliver agency contract reminder {Contract} {Kind}", contract.ContractNumber, kind);
        }
    }

    private static DateOnly? LastSentOn(AgencyContract contract, int installmentKey, AgencyReminderKind kind)
    {
        DateOnly? best = null;
        foreach (var reminder in contract.Reminders)
        {
            if (reminder.AgencyContractInstallmentID != installmentKey || reminder.Kind != (byte)kind) continue;
            var sentOn = reminder.ThresholdDays > 365
                ? DateOnly.FromDayNumber(reminder.ThresholdDays)
                : DateOnly.FromDateTime(reminder.SentAt.ToLocalTime());
            if (best is null || sentOn > best) best = sentOn;
        }
        return best;
    }

    private async Task PostMoneyAsync(
        AgencyContract contract, string type, byte flow, decimal amount, string currency, DateOnly occurred,
        Guid group, string title, int memberId, CancellationToken ct, int? installmentId = null)
    {
        decimal? usd = null;
        try
        {
            usd = await _currency.ToUsdAsync(AppConstants.MasterWebsiteId, amount, currency, ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "USD conversion skipped for contract {Contract}", contract.ContractNumber);
        }

        var meta = JsonSerializer.Serialize(new
        {
            agencyContractId = contract.AgencyContractID,
            installmentId,
            clientWebsiteId = contract.ClientWebsiteID,
        });
        await _ledger.PostAsync(new PostFinancialEntryRequest
        {
            WebsiteId = AppConstants.MasterWebsiteId,
            TransactionType = type,
            Flow = flow,
            Amount = amount,
            AmountUsd = usd,
            CurrencyCode = currency,
            OccurredAtLocal = occurred.ToDateTime(TimeOnly.MinValue),
            Title = title,
            Description = $"{SiteLabel(contract.ClientWebsite)} — {AgencyContractText.KindName(contract.Kind)}",
            ReportToTax = contract.ReportToTax,
            EventGroupId = group,
            MetaJson = meta,
            MemberId = memberId > 0 ? memberId : null,
            SkipGlProjection = true,
        }, ct);
    }

    private async Task<string?> ProjectOrRollbackAsync(AppDbContext context, Guid group, CancellationToken ct)
    {
        await _coa.EnsureSeededAsync(AppConstants.MasterWebsiteId, ct);
        await EnsureContractAccountsAsync(context, ct);
        try
        {
            await _gl.ProjectEventGroupAsync(AppConstants.MasterWebsiteId, group, ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "GL projection threw for agency contract group {Group}", group);
        }

        var key = $"L1:{group:N}";
        var journal = await context.JournalEntries.AsNoTracking()
            .FirstOrDefaultAsync(j => j.WebsiteID == AppConstants.MasterWebsiteId && j.SourceKey == key, ct);
        if (journal is { IsPosted: true })
            return null;

        if (journal is { IsPosted: false })
        {
            var draft = await context.JournalEntries.Include(j => j.JournalEntryLines)
                .FirstOrDefaultAsync(j => j.JournalEntryID == journal.JournalEntryID, ct);
            if (draft is not null)
            {
                context.JournalEntryLines.RemoveRange(draft.JournalEntryLines);
                context.JournalEntries.Remove(draft);
            }
        }

        var rows = await context.FinancialLedgerEntries.Where(e => e.EventGroupId == group && e.IsCurrent).ToListAsync(ct);
        context.FinancialLedgerEntries.RemoveRange(rows);
        await context.SaveChangesAsync(ct);
        return "Website 1's books were not updated. Generate an open fiscal period that covers this date, then try again.";
    }

    private static async Task EnsureContractAccountsAsync(AppDbContext context, CancellationToken ct)
    {
        var websiteId = AppConstants.MasterWebsiteId;
        var existing = await context.ChartOfAccounts
            .Where(a => a.WebsiteID == websiteId)
            .Select(a => a.Code)
            .ToListAsync(ct);
        var have = existing.ToHashSet(StringComparer.OrdinalIgnoreCase);
        void Add(string code, string name, GlAccountType type, int sort)
        {
            if (have.Contains(code)) return;
            context.ChartOfAccounts.Add(new ChartOfAccount
            {
                WebsiteID = websiteId,
                Code = code,
                Name = name,
                AccountType = (byte)type,
                IsActive = true,
                IsSystem = true,
                SortOrder = sort,
            });
        }
        Add("1300", "Accounts receivable", GlAccountType.Asset, 30);
        Add("2200", "Tax payable", GlAccountType.Liability, 60);
        Add("4500", "Agency contract income", GlAccountType.Income, 135);
        Add("4510", "Agency contract financing income", GlAccountType.Income, 136);
        Add("5700", "Agency contract cost", GlAccountType.Expense, 195);
        await context.SaveChangesAsync(ct);
    }

    private async Task<string?> ReverseGroupAsync(
        AppDbContext context, Guid? group, int memberId, string? reason, CancellationToken ct)
    {
        if (group is null) return null;
        var key = $"L1:{group:N}";
        var journal = await context.JournalEntries.AsNoTracking()
            .FirstOrDefaultAsync(j => j.WebsiteID == AppConstants.MasterWebsiteId && j.SourceKey == key, ct);
        if (journal is null || journal.IsReversed) return null;
        if (!journal.IsPosted) return null;
        var reversed = await _journals.ReverseAsync(journal.JournalEntryID, memberId > 0 ? memberId : null,
            reason ?? $"Reversal of agency contract {key}", ct);
        return reversed.Success ? null : reversed.Error;
    }

    private static async Task RetireGroupsAsync(AppDbContext context, Guid? recognition, Guid? cost, CancellationToken ct)
    {
        var ids = new[] { recognition, cost }.Where(g => g is not null).Select(g => g!.Value).ToList();
        if (ids.Count == 0) return;
        var rows = await context.FinancialLedgerEntries.Where(e => ids.Contains(e.EventGroupId) && e.IsCurrent).ToListAsync(ct);
        foreach (var row in rows)
        {
            row.IsCurrent = false;
            row.ChangeNote = "Contract cancelled";
        }
    }

    private static async Task MaybeCompleteAsync(AppDbContext context, AgencyContract contract, CancellationToken ct)
    {
        if (contract.Status != (byte)AgencyContractStatus.Active) return;
        if (!context.Entry(contract).Collection(c => c.Installments).IsLoaded)
            await context.Entry(contract).Collection(c => c.Installments).LoadAsync(ct);
        var settled = contract.Installments.All(i =>
            i.Status == (byte)AgencyInstallmentStatus.Paid || i.Status == (byte)AgencyInstallmentStatus.Waived);
        if (settled && contract.EndDate < LocalToday())
        {
            contract.Status = (byte)AgencyContractStatus.Completed;
            contract.UpdatedAt = DateTime.UtcNow;
        }
    }

    private static async Task<string?> RequireOpenPeriod(AppDbContext context, DateOnly date, CancellationToken ct)
    {
        var period = await context.FiscalPeriods.AsNoTracking()
            .Where(p => p.WebsiteID == AppConstants.MasterWebsiteId && p.PeriodFrom <= date && p.PeriodTo >= date)
            .OrderByDescending(p => p.PeriodFrom)
            .FirstOrDefaultAsync(ct);
        if (period is null)
            return "No fiscal period on website 1 covers this date. Generate periods under Finance → Fiscal periods.";
        if (period.IsClosed)
            return "The fiscal period on website 1 is closed for this date.";
        return null;
    }

    private static async Task<string?> ValidateSave(AppDbContext context, AgencyContractSaveRequest request, CancellationToken ct)
    {
        if (request.ClientWebsiteID == AppConstants.MasterWebsiteId)
            return "Register the client website first. Contracts are for sites other than website 1.";
        var site = await context.Websites.AsNoTracking().FirstOrDefaultAsync(w => w.WebsiteID == request.ClientWebsiteID, ct);
        if (site is null) return "Website not found.";
        if (string.IsNullOrWhiteSpace(request.Title)) return "Enter a title.";
        if (!Enum.IsDefined(typeof(AgencyContractKind), request.Kind)) return "Choose a contract type.";
        request.SaleCurrencyCode = (request.SaleCurrencyCode ?? "").Trim().ToUpperInvariant();
        request.CostCurrencyCode = string.IsNullOrWhiteSpace(request.CostCurrencyCode)
            ? request.SaleCurrencyCode
            : request.CostCurrencyCode.Trim().ToUpperInvariant();
        if (request.SaleCurrencyCode.Length != 3 || request.CostCurrencyCode.Length != 3)
            return "Currency codes must be 3 letters.";
        var codes = new[] { request.SaleCurrencyCode, request.CostCurrencyCode };
        var known = await context.Currencies.AsNoTracking().CountAsync(c => codes.Contains(c.CurrencyCode), ct);
        if (known < codes.Distinct().Count()) return "Unknown currency. Add it under Finance → Currencies.";
        if (request.PaymentNoticeDays is < 1 or > 90) return "Payment notice must be between 1 and 90 days.";
        if (request.RenewalNoticeDays is < 1 or > 365) return "Renewal notice must be between 1 and 365 days.";
        if (request.IncludeSupport && request.SupportEndDate is DateOnly support
            && (support <= request.StartDate || support > request.EndDate))
            return "Support must end after the start and on or before the contract end.";
        var rows = request.Installments.Select(i => (i.DueDate, i.Amount)).ToList();
        return AgencyContractSchedule.Validate(request.StartDate, request.EndDate, rows, request.SaleAmount);
    }

    private static void Apply(AgencyContract contract, AgencyContractSaveRequest request, decimal costInSale, decimal rate)
    {
        contract.Kind = request.Kind;
        contract.Title = request.Title.Trim();
        contract.StartDate = request.StartDate;
        contract.EndDate = request.EndDate;
        contract.SaleAmount = Math.Round(request.SaleAmount, 2, MidpointRounding.AwayFromZero);
        contract.SaleCurrencyCode = request.SaleCurrencyCode.Trim().ToUpperInvariant();
        contract.CostAmount = Math.Round(request.CostAmount, 4, MidpointRounding.AwayFromZero);
        contract.CostCurrencyCode = request.CostCurrencyCode.Trim().ToUpperInvariant();
        contract.FxRateToSale = rate;
        contract.CostInSaleCurrency = costInSale;
        contract.IncludeSupport = request.Kind == (byte)AgencyContractKind.WebsiteBuild && request.IncludeSupport;
        contract.SupportEndDate = contract.IncludeSupport ? request.SupportEndDate ?? request.EndDate : null;
        contract.TermYears = request.TermYears is 1 or 5 ? request.TermYears : null;
        contract.DomainName = Clean(request.DomainName, 253);
        contract.ExternalReference = Clean(request.ExternalReference, 100);
        contract.Notes = Clean(request.Notes, 2000);
        contract.PaymentNoticeDays = request.PaymentNoticeDays;
        contract.RenewalNoticeDays = request.RenewalNoticeDays;
        contract.ReportToTax = request.ReportToTax;
        contract.UpdatedAt = DateTime.UtcNow;
    }

    public async Task<(bool Success, string? Error)> SetRenewalPriceAsync(
        AgencyRenewalPriceRequest request, int memberId, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var contract = await context.AgencyContracts.FirstOrDefaultAsync(c => c.AgencyContractID == request.AgencyContractID, ct);
        if (contract is null) return (false, "Contract not found.");
        if (contract.Status != (byte)AgencyContractStatus.Active) return (false, "Set the next price on an active contract.");
        if (request.SaleAmount <= 0) return (false, "Enter the next price.");
        request.SaleCurrencyCode = (request.SaleCurrencyCode ?? "").Trim().ToUpperInvariant();
        request.CostCurrencyCode = string.IsNullOrWhiteSpace(request.CostCurrencyCode)
            ? request.SaleCurrencyCode
            : request.CostCurrencyCode.Trim().ToUpperInvariant();
        if (request.SaleCurrencyCode.Length != 3 || request.CostCurrencyCode.Length != 3)
            return (false, "Currency codes must be 3 letters.");
        var codes = new[] { request.SaleCurrencyCode, request.CostCurrencyCode };
        var known = await context.Currencies.AsNoTracking().CountAsync(c => codes.Contains(c.CurrencyCode), ct);
        if (known < codes.Distinct().Count()) return (false, "Unknown currency. Add it under Finance → Currencies.");
        var (costInSale, _, costError) = AgencyContractSchedule.ResolveCost(
            request.CostAmount, request.CostCurrencyCode, request.SaleCurrencyCode, request.FxRateToSale, request.CostInSaleCurrency);
        if (costError is not null) return (false, costError);

        contract.RenewalSaleAmount = AgencyContractSchedule.RoundMoney(request.SaleAmount);
        contract.RenewalSaleCurrencyCode = request.SaleCurrencyCode;
        contract.RenewalCostAmount = Math.Round(request.CostAmount, 4, MidpointRounding.AwayFromZero);
        contract.RenewalCostCurrencyCode = request.CostCurrencyCode;
        contract.RenewalCostInSaleCurrency = costInSale;
        contract.RenewalPriceSetAt = DateTime.UtcNow;
        contract.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Success, string? Error, int AgencyContractId)> RenewAsync(
        int agencyContractId, int memberId, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var contract = await context.AgencyContracts.Include(c => c.Installments)
            .FirstOrDefaultAsync(c => c.AgencyContractID == agencyContractId, ct);
        if (contract is null) return (false, "Contract not found.", 0);
        if (contract.Status == (byte)AgencyContractStatus.Renewed)
            return (false, "This contract is already renewed.", 0);
        if (contract.Status != (byte)AgencyContractStatus.Active)
            return (false, "Renew an active contract.", 0);
        if (contract.RenewalPriceSetAt is null || contract.RenewalSaleAmount is not > 0)
            return (false, "Set the next price before renewing.", 0);

        var existing = await context.AgencyContracts
            .Where(c => c.RenewedFromContractID == contract.AgencyContractID && c.Status != (byte)AgencyContractStatus.Cancelled)
            .OrderByDescending(c => c.AgencyContractID)
            .FirstOrDefaultAsync(ct);
        if (existing is not null && existing.Status is (byte)AgencyContractStatus.Active or (byte)AgencyContractStatus.Completed or (byte)AgencyContractStatus.Renewed)
        {
            contract.Status = (byte)AgencyContractStatus.Renewed;
            contract.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync(ct);
            return (true, null, existing.AgencyContractID);
        }

        if (existing is { Status: (byte)AgencyContractStatus.Draft })
        {
            context.AgencyContracts.Remove(existing);
            await context.SaveChangesAsync(ct);
        }

        var created = await CreateSuccessorAsync(context, contract, memberId, ct);
        if (created.Error is not null) return (false, created.Error, 0);
        var successorId = created.Id;

        var activated = await ActivateAsync(successorId, memberId, settleCost: false, ct);
        if (!activated.Success) return (false, activated.Error, successorId);

        contract.Status = (byte)AgencyContractStatus.Renewed;
        contract.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(ct);
        return (true, null, successorId);
    }

    public async Task<IReadOnlyList<AgencyContractTariffDto>> ListTariffsAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var rows = await context.AgencyContractTariffs.AsNoTracking()
            .OrderBy(t => t.Kind).ThenBy(t => t.Title)
            .ToListAsync(ct);
        return rows.Select(MapTariff).ToList();
    }

    public async Task<(bool Success, string? Error, int TariffId)> SaveTariffAsync(
        AgencyContractTariffDto tariff, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(tariff.Title)) return (false, "Enter a title.", 0);
        if (tariff.SaleAmount < 0) return (false, "The price cannot be negative.", 0);
        if (!Enum.IsDefined(typeof(AgencyContractKind), tariff.Kind)) return (false, "Choose a contract type.", 0);
        tariff.SaleCurrencyCode = (tariff.SaleCurrencyCode ?? "").Trim().ToUpperInvariant();
        tariff.CostCurrencyCode = string.IsNullOrWhiteSpace(tariff.CostCurrencyCode)
            ? tariff.SaleCurrencyCode
            : tariff.CostCurrencyCode.Trim().ToUpperInvariant();
        if (tariff.SaleCurrencyCode.Length != 3 || tariff.CostCurrencyCode.Length != 3)
            return (false, "Currency codes must be 3 letters.", 0);

        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var codes = new[] { tariff.SaleCurrencyCode, tariff.CostCurrencyCode };
        var known = await context.Currencies.AsNoTracking().CountAsync(c => codes.Contains(c.CurrencyCode), ct);
        if (known < codes.Distinct().Count()) return (false, "Unknown currency.", 0);

        AgencyContractTariff row;
        if (tariff.AgencyContractTariffID == 0)
        {
            row = new AgencyContractTariff();
            context.AgencyContractTariffs.Add(row);
        }
        else
        {
            row = await context.AgencyContractTariffs.FirstOrDefaultAsync(t => t.AgencyContractTariffID == tariff.AgencyContractTariffID, ct)
                ?? throw new InvalidOperationException("Tariff not found.");
        }

        row.Kind = tariff.Kind;
        row.Title = tariff.Title.Trim();
        row.SaleAmount = AgencyContractSchedule.RoundMoney(tariff.SaleAmount);
        row.SaleCurrencyCode = tariff.SaleCurrencyCode;
        row.CostAmount = Math.Round(tariff.CostAmount, 4, MidpointRounding.AwayFromZero);
        row.CostCurrencyCode = tariff.CostCurrencyCode;
        row.CostInSaleCurrency = tariff.CostInSaleCurrency is decimal given
            ? AgencyContractSchedule.RoundMoney(given)
            : null;
        row.TermYears = tariff.TermYears is 1 or 5 ? tariff.TermYears : null;
        row.IsFixed = tariff.IsFixed;
        row.IsActive = tariff.IsActive;
        row.Notes = Clean(tariff.Notes, 500);
        await context.SaveChangesAsync(ct);
        return (true, null, row.AgencyContractTariffID);
    }

    public async Task<(bool Success, string? Error)> DeleteTariffAsync(int tariffId, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var row = await context.AgencyContractTariffs.FirstOrDefaultAsync(t => t.AgencyContractTariffID == tariffId, ct);
        if (row is null) return (false, "Tariff not found.");
        context.AgencyContractTariffs.Remove(row);
        await context.SaveChangesAsync(ct);
        return (true, null);
    }

    private static AgencyContractListItem MapList(AgencyContract c, bool economics, DateOnly today)
    {
        var paid = c.Installments.Sum(i => i.PaidAmount);
        var waived = c.Installments.Where(i => i.Status == (byte)AgencyInstallmentStatus.Waived).Sum(i => i.Amount - i.PaidAmount);
        var remaining = c.Installments
            .Where(i => i.Status == (byte)AgencyInstallmentStatus.Open || i.Status == (byte)AgencyInstallmentStatus.Partial)
            .Sum(i => i.Amount - i.PaidAmount);
        var next = c.Installments
            .Where(i => (i.Status == (byte)AgencyInstallmentStatus.Open || i.Status == (byte)AgencyInstallmentStatus.Partial) && i.DueDate >= today)
            .OrderBy(i => i.DueDate)
            .Select(i => (DateOnly?)i.DueDate)
            .FirstOrDefault();
        return new AgencyContractListItem
        {
            AgencyContractID = c.AgencyContractID,
            ContractNumber = c.ContractNumber,
            ClientWebsiteID = c.ClientWebsiteID,
            ClientWebsiteName = string.IsNullOrWhiteSpace(c.ClientWebsite.BrandName) ? c.ClientWebsite.TradeName : c.ClientWebsite.BrandName,
            ClientWebsiteAddress = c.ClientWebsite.WebsiteAddress,
            Kind = c.Kind,
            Title = c.Title,
            Status = c.Status,
            StartDate = c.StartDate,
            EndDate = c.EndDate,
            SupportEndDate = c.SupportEndDate,
            SaleAmount = c.SaleAmount,
            SaleCurrencyCode = c.SaleCurrencyCode,
            PaidAmount = paid,
            RemainingAmount = remaining,
            WaivedAmount = waived,
            NextDueDate = next,
            ShowEconomics = economics,
            CostAmount = economics ? c.CostAmount : null,
            CostCurrencyCode = economics ? c.CostCurrencyCode : null,
            CostInSaleCurrency = economics ? c.CostInSaleCurrency : null,
            FinancingAmount = economics ? c.FinancingAmount : null,
            ProfitAmount = economics ? AccountingProfit(c) : null,
        };
    }

    private static decimal AccountingProfit(AgencyContract c)
    {
        var net = c.PricesIncludeTax ? c.SaleAmount - c.TaxAmount : c.SaleAmount;
        return net + c.FinancingAmount - c.CostInSaleCurrency;
    }

    private static AgencyContractDetail MapDetail(AgencyContract c, bool economics, string? taxInvoiceNumber)
    {
        var list = MapList(c, economics, LocalToday());
        return new AgencyContractDetail
        {
            AgencyContractID = c.AgencyContractID,
            ContractNumber = c.ContractNumber,
            ClientWebsiteID = c.ClientWebsiteID,
            ClientWebsiteName = list.ClientWebsiteName,
            ClientWebsiteAddress = c.ClientWebsite.WebsiteAddress,
            Kind = c.Kind,
            Title = c.Title,
            Status = c.Status,
            StartDate = c.StartDate,
            EndDate = c.EndDate,
            SaleAmount = c.SaleAmount,
            SaleCurrencyCode = c.SaleCurrencyCode,
            ShowEconomics = economics,
            CostAmount = list.CostAmount,
            CostCurrencyCode = list.CostCurrencyCode,
            FxRateToSale = economics ? c.FxRateToSale : null,
            CostInSaleCurrency = list.CostInSaleCurrency,
            ProfitAmount = list.ProfitAmount,
            ChargeInstallmentInterest = c.ChargeInstallmentInterest,
            FinancingAmount = list.FinancingAmount,
            TaxAmount = economics ? c.TaxAmount : null,
            PricesIncludeTax = c.PricesIncludeTax,
            RenewalSaleAmount = c.RenewalSaleAmount,
            RenewalSaleCurrencyCode = c.RenewalSaleCurrencyCode,
            RenewalCostAmount = economics ? c.RenewalCostAmount : null,
            RenewalCostCurrencyCode = economics ? c.RenewalCostCurrencyCode : null,
            RenewalCostInSaleCurrency = economics ? c.RenewalCostInSaleCurrency : null,
            RenewalPriceSet = c.RenewalPriceSetAt is not null,
            TaxInvoiceNumber = taxInvoiceNumber,
            IncludeSupport = c.IncludeSupport,
            SupportEndDate = c.SupportEndDate,
            TermYears = c.TermYears,
            DomainName = c.DomainName,
            ExternalReference = c.ExternalReference,
            Notes = c.Notes,
            PaymentNoticeDays = c.PaymentNoticeDays,
            RenewalNoticeDays = c.RenewalNoticeDays,
            ReportToTax = c.ReportToTax,
            CostSettled = c.CostSettledAt is not null,
            CostSettledAt = c.CostSettledAt,
            PaidAmount = list.PaidAmount,
            RemainingAmount = list.RemainingAmount,
            WaivedAmount = list.WaivedAmount,
            Editable = economics && c.Status == (byte)AgencyContractStatus.Draft,
            Installments = c.Installments.OrderBy(i => i.Sequence).Select(i => new AgencyContractInstallmentDto
            {
                AgencyContractInstallmentID = i.AgencyContractInstallmentID,
                Sequence = i.Sequence,
                DueDate = i.DueDate,
                Amount = i.Amount,
                PrincipalAmount = economics ? i.PrincipalAmount : null,
                InterestAmount = economics ? i.InterestAmount : null,
                TaxAmount = economics ? i.TaxAmount : null,
                PaidAmount = i.PaidAmount,
                RemainingAmount = i.Status == (byte)AgencyInstallmentStatus.Waived ? 0 : i.Amount - i.PaidAmount,
                Status = i.Status,
                PaidAt = i.PaidAt,
                Note = i.Note,
            }).ToList(),
        };
    }

    private static string SiteLabel(Website website)
    {
        var name = string.IsNullOrWhiteSpace(website.BrandName) ? website.TradeName : website.BrandName;
        return string.IsNullOrWhiteSpace(website.WebsiteAddress) ? name : $"{name} ({website.WebsiteAddress})";
    }

    private static string? Clean(string? value, int max)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var trimmed = value.Trim();
        return trimmed.Length <= max ? trimmed : trimmed[..max];
    }

    /// <summary>Calendar date on the server. Due dates are dates the admin picked, not UTC instants.</summary>
    private static DateOnly LocalToday() => DateOnly.FromDateTime(DateTime.Now);

    private async Task<(decimal NetIncome, decimal Tax, bool PricesIncludeTax)> ServiceTaxAsync(
        Website agency, AgencyContract contract, CancellationToken ct)
    {
        if (!contract.ReportToTax || contract.SaleAmount <= 0)
            return (contract.SaleAmount, 0, false);
        var computed = await _tax.ComputeTaxDetailedAsync(
            AppConstants.MasterWebsiteId, agency.TaxCountryID, null, contract.SaleAmount, 0, ct);
        var tax = AgencyContractSchedule.RoundMoney(computed.TaxAmount);
        if (!computed.TaxEnabled || tax <= 0)
            return (contract.SaleAmount, 0, computed.PricesIncludeTax);
        if (computed.PricesIncludeTax)
        {
            if (tax > contract.SaleAmount) tax = contract.SaleAmount;
            return (AgencyContractSchedule.RoundMoney(contract.SaleAmount - tax), tax, true);
        }
        return (contract.SaleAmount, tax, false);
    }

    private static void ApplyTaxToInstallments(AgencyContract contract, decimal tax, bool pricesIncludeTax)
    {
        var rows = contract.Installments.OrderBy(i => i.Sequence).ToList();
        foreach (var row in rows)
        {
            if (row.PrincipalAmount <= 0 && row.InterestAmount <= 0)
                row.PrincipalAmount = row.Amount;
        }
        var shares = AgencyContractSchedule.Allocate(tax, rows.Select(r => r.PrincipalAmount).ToList());
        for (var i = 0; i < rows.Count; i++)
        {
            rows[i].TaxAmount = shares[i];
            rows[i].Amount = pricesIncludeTax
                ? rows[i].PrincipalAmount + rows[i].InterestAmount
                : rows[i].PrincipalAmount + rows[i].InterestAmount + shares[i];
        }
    }

    private static void AddTaxInvoice(
        AppDbContext context, AgencyContract contract, Website agency, Website client,
        decimal netIncome, decimal tax, decimal financing, bool pricesIncludeTax, int memberId)
    {
        if (context.VatInvoices.Local.Any(v => v.AgencyContractID == contract.AgencyContractID)) return;
        var servicePayable = pricesIncludeTax ? contract.SaleAmount : contract.SaleAmount + tax;
        var invoice = new VatInvoice
        {
            WebsiteID = AppConstants.MasterWebsiteId,
            Direction = (byte)VatInvoiceDirection.Issued,
            InvoiceNumber = contract.ContractNumber,
            InvoiceDate = contract.StartDate.ToDateTime(TimeOnly.MinValue),
            AgencyContractID = contract.AgencyContractID,
            CurrencyCode = contract.SaleCurrencyCode,
            OurName = Clip(First(agency.SellerLegalName, agency.TradeName, agency.BrandName), 200),
            OurNationalId = Clip(agency.SellerTaxId, 32),
            OurEconomicCode = Clip(agency.SellerEconomicCode, 50),
            OurVatNumber = Clip(agency.SellerVatNumber, 50),
            OurRegistrationNumber = Clip(agency.SellerRegistrationNumber, 50),
            OurPhone = Clip(agency.Mobile, 32),
            OurEmail = Clip(agency.Email, 120),
            OtherName = Clip(First(client.SellerLegalName, client.TradeName, client.BrandName), 200),
            OtherNationalId = Clip(client.SellerTaxId, 32),
            OtherEconomicCode = Clip(client.SellerEconomicCode, 50),
            OtherPhone = Clip(client.Mobile, 32),
            OtherEmail = Clip(client.Email, 120),
            NetTotal = netIncome + financing,
            DiscountTotal = 0,
            TaxTotal = tax,
            PayableTotal = servicePayable + financing,
            PricesIncludeTax = pricesIncludeTax,
            Note = Clip($"{contract.ContractNumber} — {contract.Title}", 1000),
            CreatedByMemberID = memberId > 0 ? memberId : null,
            CreatedAt = DateTime.UtcNow,
        };
        invoice.Lines.Add(new VatInvoiceLine
        {
            Description = Clip(contract.Title, 1000) ?? contract.ContractNumber,
            Quantity = 1,
            Unit = "خدمت",
            UnitPrice = servicePayable,
            DiscountAmount = 0,
            NetAmount = netIncome,
            TaxAmount = tax,
            PayableAmount = servicePayable,
        });
        if (financing > 0)
        {
            invoice.Lines.Add(new VatInvoiceLine
            {
                Description = "کارمزد اقساط",
                Quantity = 1,
                Unit = "خدمت",
                UnitPrice = financing,
                DiscountAmount = 0,
                NetAmount = financing,
                TaxAmount = 0,
                PayableAmount = financing,
            });
        }
        context.VatInvoices.Add(invoice);
    }

    private async Task<bool> TryApplyFixedTariffAsync(AppDbContext context, AgencyContract contract, CancellationToken ct)
    {
        var tariffs = await context.AgencyContractTariffs.AsNoTracking()
            .Where(t => t.IsActive && t.IsFixed && t.Kind == contract.Kind && t.SaleAmount > 0)
            .ToListAsync(ct);
        var match = tariffs.FirstOrDefault(t => t.TermYears == contract.TermYears)
            ?? tariffs.FirstOrDefault(t => t.TermYears is null);
        if (match is null) return false;
        contract.RenewalSaleAmount = match.SaleAmount;
        contract.RenewalSaleCurrencyCode = match.SaleCurrencyCode;
        contract.RenewalCostAmount = match.CostAmount;
        contract.RenewalCostCurrencyCode = match.CostCurrencyCode;
        contract.RenewalCostInSaleCurrency = match.CostInSaleCurrency
            ?? (string.Equals(match.CostCurrencyCode, match.SaleCurrencyCode, StringComparison.OrdinalIgnoreCase) ? match.CostAmount : null);
        contract.RenewalPriceSetAt = DateTime.UtcNow;
        contract.UpdatedAt = DateTime.UtcNow;
        return true;
    }

    private async Task<(int Id, string? Error)> CreateSuccessorAsync(
        AppDbContext context, AgencyContract contract, int memberId, CancellationToken ct)
    {
        var newStart = contract.EndDate;
        var newEnd = contract.TermYears is 1 or 5
            ? newStart.AddYears(contract.TermYears.Value)
            : newStart.AddDays(contract.EndDate.DayNumber - contract.StartDate.DayNumber);
        if (newEnd <= newStart) return (0, "The renewed term must be longer than a day.");

        var saleCurrency = contract.RenewalSaleCurrencyCode ?? contract.SaleCurrencyCode;
        var costCurrency = contract.RenewalCostCurrencyCode ?? contract.CostCurrencyCode;
        var costAmount = contract.RenewalCostAmount ?? contract.CostAmount;
        var explicitCost = contract.RenewalCostInSaleCurrency;
        var (costInSale, rate, costError) = AgencyContractSchedule.ResolveCost(
            costAmount, costCurrency, saleCurrency, contract.FxRateToSale, explicitCost);
        if (costError is not null) return (0, costError);

        var count = Math.Min(Math.Max(1, contract.Installments.Count), AgencyContractSchedule.MaxMonthlyInstallments(newStart, newEnd));
        if (count < 1) return (0, "The renewed term is too short for a payment before the end date.");
        var monthly = AgencyContractSchedule.BuildMonthly(newStart, newEnd, count, contract.RenewalSaleAmount!.Value);
        var priced = AgencyContractSchedule.ApplyFinancing(
            monthly.Select(r => (r.Due, r.Amount)).ToList(),
            contract.ChargeInstallmentInterest,
            AgencyContractSchedule.DefaultInterestRate);

        var year = newStart.Year;
        var seq = await context.AgencyContracts.CountAsync(
            c => c.ClientWebsiteID == contract.ClientWebsiteID && c.StartDate.Year == year, ct) + 1;
        DateOnly? support = null;
        if (contract.IncludeSupport && contract.SupportEndDate is DateOnly supportEnd)
        {
            var moved = newStart.AddDays(supportEnd.DayNumber - contract.StartDate.DayNumber);
            if (moved > newEnd) moved = newEnd;
            if (moved > newStart) support = moved;
        }

        var successor = new AgencyContract
        {
            ClientWebsiteID = contract.ClientWebsiteID,
            ContractNumber = $"AC-{contract.ClientWebsiteID}-{year}-{seq:D4}",
            Kind = contract.Kind,
            Title = contract.Title,
            Status = (byte)AgencyContractStatus.Draft,
            StartDate = newStart,
            EndDate = newEnd,
            SaleAmount = contract.RenewalSaleAmount.Value,
            SaleCurrencyCode = saleCurrency,
            CostAmount = Math.Round(costAmount, 4, MidpointRounding.AwayFromZero),
            CostCurrencyCode = costCurrency,
            FxRateToSale = rate,
            CostInSaleCurrency = costInSale,
            IncludeSupport = contract.IncludeSupport && support is not null,
            SupportEndDate = support,
            TermYears = contract.TermYears,
            DomainName = contract.DomainName,
            ChargeInstallmentInterest = contract.ChargeInstallmentInterest,
            InterestRate = priced.Any(r => r.Interest > 0) ? AgencyContractSchedule.DefaultInterestRate : 0,
            FinancingAmount = priced.Sum(r => r.Interest),
            PaymentNoticeDays = contract.PaymentNoticeDays,
            RenewalNoticeDays = contract.RenewalNoticeDays,
            ReportToTax = contract.ReportToTax,
            RenewedFromContractID = contract.AgencyContractID,
            Notes = Clean($"Renewed from {contract.ContractNumber}", 2000),
            CreatedByMemberID = memberId > 0 ? memberId : null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        var sequence = 1;
        foreach (var row in priced)
        {
            successor.Installments.Add(new AgencyContractInstallment
            {
                Sequence = sequence++,
                DueDate = row.Due,
                PrincipalAmount = row.Principal,
                InterestAmount = row.Interest,
                Amount = row.Amount,
                Status = (byte)AgencyInstallmentStatus.Open,
            });
        }
        context.AgencyContracts.Add(successor);
        await context.SaveChangesAsync(ct);
        return (successor.AgencyContractID, null);
    }

    private static (decimal Income, decimal Tax, decimal Financing) SplitWaiver(AgencyContractInstallment row)
    {
        var remaining = AgencyContractSchedule.RoundMoney(row.Amount - row.PaidAmount);
        if (remaining <= 0 || row.Amount <= 0) return (0, 0, 0);
        var ratio = remaining / row.Amount;
        var financing = AgencyContractSchedule.RoundMoney(row.InterestAmount * ratio);
        var tax = AgencyContractSchedule.RoundMoney(row.TaxAmount * ratio);
        var income = AgencyContractSchedule.RoundMoney(remaining - financing - tax);
        if (income < 0)
        {
            tax = AgencyContractSchedule.RoundMoney(tax + income);
            income = 0;
        }
        if (tax < 0)
        {
            financing = AgencyContractSchedule.RoundMoney(financing + tax);
            tax = 0;
        }
        return (income, tax, financing);
    }

    private static AgencyContractTariffDto MapTariff(AgencyContractTariff t) => new()
    {
        AgencyContractTariffID = t.AgencyContractTariffID,
        Kind = t.Kind,
        Title = t.Title,
        SaleAmount = t.SaleAmount,
        SaleCurrencyCode = t.SaleCurrencyCode,
        CostAmount = t.CostAmount,
        CostCurrencyCode = t.CostCurrencyCode,
        CostInSaleCurrency = t.CostInSaleCurrency,
        TermYears = t.TermYears,
        IsFixed = t.IsFixed,
        IsActive = t.IsActive,
        Notes = t.Notes,
    };

    private static string? Clip(string? value, int max) => Clean(value, max);

    private static string? First(params string?[] values) => values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
}
