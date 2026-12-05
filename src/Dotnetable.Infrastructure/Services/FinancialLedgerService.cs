using Dotnetable.Application.DTOs;
using Dotnetable.Application.Financial;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Entities;
using Dotnetable.Infrastructure.Data;
using Dotnetable.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Dotnetable.Infrastructure.Services;

public class FinancialLedgerService : IFinancialLedgerService
{
    // Contexts come from DbLease per operation: it joins an ambient transaction when one is in
    // flight and otherwise opens a short-lived context, so nothing is shared across a circuit.
    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    private readonly IGlProjector _gl;
    private readonly IJournalService? _journals;
    private readonly IChartOfAccountService? _coa;

    public FinancialLedgerService(
        IDbContextFactory<AppDbContext> contextFactory, IGlProjector gl,
        IJournalService? journals = null, IChartOfAccountService? coa = null)
    {
        _contextFactory = contextFactory;
        _gl = gl;
        _journals = journals;
        _coa = coa;
    }

    public async Task<PagedResult<FinancialLedgerEntryDto>> GetPagedAsync(
        FinancialLedgerFilter filter, GridQuery query, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var q = ApplyFilter(_context.FinancialLedgerEntries.AsNoTracking(), filter);
        var total = await q.CountAsync(ct);
        var items = await q
            .Include(e => e.Vendor)
            .Include(e => e.Order)
            .OrderByDescending(e => e.OccurredDate)
            .ThenByDescending(e => e.OccurredTime)
            .ThenByDescending(e => e.FinancialLedgerEntryID)
            .Skip(query.Skip).Take(query.Take)
            .ToListAsync(ct);
        return new PagedResult<FinancialLedgerEntryDto>
        {
            Items = items.Select(MapDto).ToList(),
            TotalCount = total,
        };
    }

    public async Task<IReadOnlyList<FinancialLedgerEntryDto>> GetByOrderAsync(
        int orderId, bool currentOnly = true, bool includeHistory = false, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var q = _context.FinancialLedgerEntries.AsNoTracking()
            .Include(e => e.Vendor)
            .Include(e => e.Order)
            .Where(e => e.OrderID == orderId);
        if (currentOnly && !includeHistory)
            q = q.Where(e => e.IsCurrent);
        else if (!includeHistory)
            q = q.Where(e => e.IsCurrent);

        var items = await q
            .OrderBy(e => e.OccurredDate).ThenBy(e => e.OccurredTime).ThenBy(e => e.FinancialLedgerEntryID)
            .ToListAsync(ct);

        if (includeHistory)
            return items.Select(MapDto).ToList();

        return items.Where(e => e.IsCurrent).Select(MapDto).ToList();
    }

    public async Task<OrderFinancialSummaryDto?> GetOrderSummaryAsync(int orderId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var order = await _context.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.OrderID == orderId, ct);
        if (order is null) return null;

        var all = await _context.FinancialLedgerEntries.AsNoTracking()
            .Include(e => e.Vendor)
            .Include(e => e.Order)
            .Where(e => e.OrderID == orderId)
            .OrderByDescending(e => e.OccurredAtUtc)
            .ThenByDescending(e => e.FinancialLedgerEntryID)
            .ToListAsync(ct);

        var current = all.Where(e => e.IsCurrent).ToList();
        decimal Sum(string type, byte? flow = null) =>
            current.Where(e => e.TransactionType == type && (flow is null || e.Flow == flow))
                .Sum(e => e.Amount);

        var paid = Sum(FinancialTransactionTypes.CustomerPayment, FinancialFlow.In)
                   + Sum(FinancialTransactionTypes.AdditionalCharge, FinancialFlow.In);
        var refunds = Sum(FinancialTransactionTypes.CustomerRefund, FinancialFlow.Out);
        var additional = Sum(FinancialTransactionTypes.AdditionalCharge, FinancialFlow.In);

        return new OrderFinancialSummaryDto
        {
            OrderId = order.OrderID,
            OrderNumber = order.OrderNumber,
            CurrencyCode = order.CurrencyCode,
            ReportToTax = order.ReportToTax,
            CustomerPaidTotal = paid - additional,
            AdditionalChargesTotal = additional,
            RefundsTotal = refunds,
            NetReceived = paid - refunds,
            ShippingTotal = Sum(FinancialTransactionTypes.OrderShipping),
            MarkupTotal = Sum(FinancialTransactionTypes.OrderMarkup),
            ProductRevenueTotal = Sum(FinancialTransactionTypes.OrderLineRevenue),
            ProductCostTotal = Sum(FinancialTransactionTypes.OrderLineCost),
            ProductProfitTotal = Sum(FinancialTransactionTypes.OrderLineProfit),
            DiscountTotal = Sum(FinancialTransactionTypes.OrderDiscount),
            TaxTotal = Sum(FinancialTransactionTypes.OrderTax),
            VendorSettlementTotal = Sum(FinancialTransactionTypes.VendorSettlement, FinancialFlow.Out)
                                    + Sum(FinancialTransactionTypes.VendorSettlement, FinancialFlow.Component),
            ReturnShippingTotal = Sum(FinancialTransactionTypes.ReturnShipping, FinancialFlow.Out),
            GatewayFeeTotal = Sum(FinancialTransactionTypes.GatewayFee, FinancialFlow.Out),
            ReturnSiteImpactTotal = current
                .Where(e => e.TransactionType == FinancialTransactionTypes.ReturnSiteImpact)
                .Sum(e => e.Flow == FinancialFlow.Out ? -e.Amount : e.Amount),
            OrderGrandTotalSnapshot = order.GrandTotal,
            Lines = current.OrderBy(e => e.OccurredDate).ThenBy(e => e.OccurredTime).Select(MapDto).ToList(),
            History = all.Where(e => !e.IsCurrent).Select(MapDto).ToList(),
        };
    }

    public async Task<IReadOnlyList<FinancialLedgerEntryDto>> GetVendorVisibleAsync(
        int vendorId, DateOnly? from = null, DateOnly? to = null, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var q = _context.FinancialLedgerEntries.AsNoTracking()
            .Include(e => e.Order)
            .Where(e => e.VendorID == vendorId && e.VendorVisible && e.IsCurrent);
        if (from is DateOnly f) q = q.Where(e => e.OccurredDate >= f);
        if (to is DateOnly t) q = q.Where(e => e.OccurredDate <= t);
        var items = await q
            .OrderByDescending(e => e.OccurredDate).ThenByDescending(e => e.OccurredTime)
            .Take(500)
            .ToListAsync(ct);
        return items.Select(MapDto).ToList();
    }

    public async Task<FinancialLedgerEntry> PostAsync(PostFinancialEntryRequest request, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        if (string.IsNullOrWhiteSpace(request.TransactionType))
            throw new ArgumentException("TransactionType is required.");
        if (request.Amount < 0)
            throw new ArgumentException("Amount must be >= 0.");

        var occurredLocal = request.OccurredAtLocal ?? DateTime.Now;
        var occurredUtc = DateTime.SpecifyKind(occurredLocal, DateTimeKind.Local).ToUniversalTime();
        var amountUsd = request.AmountUsd ?? request.Amount;

        var entry = new FinancialLedgerEntry
        {
            WebsiteID = request.WebsiteId,
            TransactionType = request.TransactionType.Trim(),
            Flow = request.Flow,
            Amount = request.Amount,
            AmountUsd = amountUsd,
            CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "USD" : request.CurrencyCode.Trim().ToUpperInvariant(),
            OccurredDate = DateOnly.FromDateTime(occurredLocal),
            OccurredTime = TimeOnly.FromDateTime(occurredLocal),
            OccurredAtUtc = occurredUtc,
            Title = string.IsNullOrWhiteSpace(request.Title) ? request.TransactionType : request.Title.Trim(),
            Description = request.Description,
            ReportToTax = request.ReportToTax,
            VendorVisible = request.VendorVisible,
            VendorID = request.VendorId,
            OrderID = request.OrderId,
            OrderItemID = request.OrderItemId,
            PaymentID = request.PaymentId,
            SettlementID = request.SettlementId,
            WebsiteClientID = request.WebsiteClientId,
            EventGroupId = request.EventGroupId ?? Guid.NewGuid(),
            Version = 1,
            IsCurrent = true,
            CreatedByMemberID = request.MemberId,
            CreatedAt = DateTime.UtcNow,
            MetaJson = request.MetaJson,
        };
        _context.FinancialLedgerEntries.Add(entry);
        await _context.SaveChangesAsync(ct);
        if (!request.SkipGlProjection)
        {
            try { await _gl.ProjectLedgerEntryAsync(entry.FinancialLedgerEntryID, ct); }
            catch { /* never break commercial flows */ }
        }
        return entry;
    }

    public async Task PostOrderPaidBreakdownAsync(int orderId, int? paymentId, int? memberId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.OrderID == orderId, ct);
        if (order is null) return;

        // Drop previous current analytical/payment components for this order (keep history via supersede pattern:
        // mark non-current instead of delete).
        var existing = await _context.FinancialLedgerEntries
            .Where(e => e.OrderID == orderId && e.IsCurrent
                        && (e.TransactionType == FinancialTransactionTypes.CustomerPayment
                            || e.TransactionType == FinancialTransactionTypes.OrderShipping
                            || e.TransactionType == FinancialTransactionTypes.OrderTax
                            || e.TransactionType == FinancialTransactionTypes.OrderDiscount
                            || e.TransactionType == FinancialTransactionTypes.OrderMarkup
                            || e.TransactionType == FinancialTransactionTypes.OrderLineRevenue
                            || e.TransactionType == FinancialTransactionTypes.OrderLineCost
                            || e.TransactionType == FinancialTransactionTypes.OrderLineProfit
                            || e.TransactionType == FinancialTransactionTypes.GatewayFee))
            .ToListAsync(ct);

        // If we already have a matching payment posting for this payment id, skip re-post of payment only.
        var oldGroups = existing.Select(e => e.EventGroupId).Distinct().ToList();
        var groupId = Guid.NewGuid();
        var nowLocal = DateTime.Now;
        if (order.PaidAt is DateTime paidAt)
            nowLocal = paidAt.Kind == DateTimeKind.Utc ? paidAt.ToLocalTime() : paidAt;

        foreach (var old in existing)
        {
            old.IsCurrent = false;
            old.ChangeNote = string.IsNullOrWhiteSpace(old.ChangeNote)
                ? "Superseded by order paid re-breakdown"
                : old.ChangeNote;
        }

        var reportTax = order.ReportToTax;
        var rate = order.ExchangeRateToUsd <= 0 ? 1m : order.ExchangeRateToUsd;

        decimal ToUsd(decimal local) =>
            order.GrandTotal > 0 && order.GrandTotalUsd > 0
                ? Math.Round(local * (order.GrandTotalUsd / order.GrandTotal), 4)
                : Math.Round(local * rate, 4);

        // Customer payment (cash in)
        var payAmount = order.GrandTotal;
        var payUsd = order.GrandTotalUsd;
        if (paymentId is int pid)
        {
            var payment = await _context.Payments.AsNoTracking().FirstOrDefaultAsync(p => p.PaymentID == pid, ct);
            if (payment is not null)
            {
                payAmount = payment.Amount;
                payUsd = payment.AmountUsd;
            }
        }

        AddEntry(_context, order, groupId, FinancialTransactionTypes.CustomerPayment, FinancialFlow.In,
            payAmount, payUsd,
            $"Payment for order {order.OrderNumber}",
            "Customer receipt", reportTax, vendorVisible: false, paymentId, null, null, memberId, nowLocal);

        var feePayments = await _context.Payments.AsNoTracking()
            .Where(p => p.OrderID == orderId
                        && p.Status == (byte)PaymentStatus.Paid
                        && p.GatewayFee > 0
                        && p.GatewayFeeOnMerchant)
            .ToListAsync(ct);
        foreach (var feePayment in feePayments)
        {
            var feeUsd = feePayment.Amount > 0
                ? Math.Round(feePayment.GatewayFee * (feePayment.AmountUsd / feePayment.Amount), 4)
                : feePayment.GatewayFee;
            AddEntry(_context, order, groupId, FinancialTransactionTypes.GatewayFee, FinancialFlow.Out,
                feePayment.GatewayFee, feeUsd,
                $"Gateway fee for order {order.OrderNumber}",
                "Withheld by the payment gateway", reportTax, false, feePayment.PaymentID, null, null, memberId, nowLocal);
        }

        // Components (memo)
        if (order.ShippingTotal > 0)
            AddEntry(_context, order, groupId, FinancialTransactionTypes.OrderShipping, FinancialFlow.Component,
                order.ShippingTotal, ToUsd(order.ShippingTotal),
                "Shipping", null, reportTax, false, paymentId, null, null, memberId, nowLocal);

        if (order.TaxTotal > 0)
            AddEntry(_context, order, groupId, FinancialTransactionTypes.OrderTax, FinancialFlow.Component,
                order.TaxTotal, ToUsd(order.TaxTotal),
                "Tax", null, reportTax, false, paymentId, null, null, memberId, nowLocal);

        if (order.DiscountTotal > 0)
            AddEntry(_context, order, groupId, FinancialTransactionTypes.OrderDiscount, FinancialFlow.Component,
                order.DiscountTotal, ToUsd(order.DiscountTotal),
                "Discount", null, reportTax, false, paymentId, null, null, memberId, nowLocal);

        if (order.MarkupTotal > 0)
            AddEntry(_context, order, groupId, FinancialTransactionTypes.OrderMarkup, FinancialFlow.Component,
                order.MarkupTotal, ToUsd(order.MarkupTotal),
                "Instant markup (روکشی)", null, reportTax, false, paymentId, null, null, memberId, nowLocal);

        foreach (var item in order.OrderItems)
        {
            var qty = item.Quantity <= 0 ? 1 : item.Quantity;
            var lineCatalog = item.CatalogUnitPrice > 0
                ? item.CatalogUnitPrice * qty
                : Math.Max(0, item.TotalPrice - item.UnitMarkup * qty);
            var lineMarkup = item.UnitMarkup * qty;
            // Cost: prefer USD dual converted proportionally to line currency
            var costUnitLocal = ResolveCostLocal(item);
            var lineCost = costUnitLocal * qty;
            var lineProfit = Math.Max(0, lineCatalog - lineCost);

            if (lineCatalog > 0)
                AddEntry(_context, order, groupId, FinancialTransactionTypes.OrderLineRevenue, FinancialFlow.Component,
                    lineCatalog, ToUsd(lineCatalog),
                    $"Product revenue: {item.TitleSnapshot}",
                    $"SKU {item.SkuSnapshot} × {qty}", reportTax, false, paymentId, item.OrderItemID, item.VendorID, memberId, nowLocal);

            if (lineCost > 0)
                AddEntry(_context, order, groupId, FinancialTransactionTypes.OrderLineCost, FinancialFlow.Component,
                    lineCost, item.UnitCostUsd > 0 ? item.UnitCostUsd * qty : ToUsd(lineCost),
                    $"Product cost: {item.TitleSnapshot}",
                    null, reportTax, vendorVisible: false, paymentId, item.OrderItemID, item.VendorID, memberId, nowLocal);

            if (lineProfit > 0)
                AddEntry(_context, order, groupId, FinancialTransactionTypes.OrderLineProfit, FinancialFlow.Component,
                    lineProfit, ToUsd(lineProfit),
                    $"Product profit: {item.TitleSnapshot}",
                    null, reportTax, false, paymentId, item.OrderItemID, item.VendorID, memberId, nowLocal);

            // Markup already at order level; if per-line markup and order markup is 0, post per line
            if (order.MarkupTotal <= 0 && lineMarkup > 0)
                AddEntry(_context, order, groupId, FinancialTransactionTypes.OrderMarkup, FinancialFlow.Component,
                    lineMarkup, ToUsd(lineMarkup),
                    $"Markup: {item.TitleSnapshot}",
                    null, reportTax, false, paymentId, item.OrderItemID, item.VendorID, memberId, nowLocal);
        }

        await _context.SaveChangesAsync(ct);
        try { await ReverseSupersededJournalsAsync(order.WebsiteID, oldGroups, memberId, ct); }
        catch { /* a closed period must not block the new receipt */ }
        try { await _gl.ProjectEventGroupAsync(order.WebsiteID, groupId, ct); }
        catch { /* never break commercial flows */ }
        try { await SyncProductCostJournalAsync(order.OrderID, memberId, warehouseTakesOver: false, ct); }
        catch { /* cost estimate is secondary to the receipt */ }
    }

    public async Task PostGatewayFeeAsync(int paymentId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var payment = await _context.Payments.AsNoTracking().FirstOrDefaultAsync(p => p.PaymentID == paymentId, ct);
        if (payment is null || payment.GatewayFee <= 0 || !payment.GatewayFeeOnMerchant) return;
        if (payment.OrderID is not null) return;

        var already = await _context.FinancialLedgerEntries.AnyAsync(
            e => e.PaymentID == paymentId && e.IsCurrent && e.TransactionType == FinancialTransactionTypes.GatewayFee, ct);
        if (already) return;

        var usd = payment.Amount > 0
            ? Math.Round(payment.GatewayFee * (payment.AmountUsd / payment.Amount), 4)
            : payment.GatewayFee;
        await PostAsync(new PostFinancialEntryRequest
        {
            WebsiteId = payment.WebsiteID,
            TransactionType = FinancialTransactionTypes.GatewayFee,
            Flow = FinancialFlow.Out,
            Amount = payment.GatewayFee,
            AmountUsd = usd,
            CurrencyCode = payment.CurrencyCode,
            Title = "Payment gateway fee",
            Description = "Withheld by the payment gateway",
            ReportToTax = true,
            VendorVisible = false,
            PaymentId = paymentId,
            WebsiteClientId = payment.WebsiteClientID,
        }, ct);
    }

    public async Task PostCustomerRefundAsync(int orderId, int paymentId, decimal amount, string? note, int? memberId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        if (amount <= 0) return;
        var order = await _context.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.OrderID == orderId, ct);
        if (order is null) return;
        var payment = await _context.Payments.AsNoTracking().FirstOrDefaultAsync(p => p.PaymentID == paymentId, ct);
        var usd = payment is not null && payment.Amount > 0
            ? Math.Round(amount * (payment.AmountUsd / payment.Amount), 4)
            : amount;

        var refundRow = await _context.PaymentRefunds.AsNoTracking()
            .Where(r => r.PaymentID == paymentId)
            .OrderByDescending(r => r.PaymentRefundID)
            .FirstOrDefaultAsync(ct);
        var asset = refundRow?.ClientWalletTransactionID is not null ? "wallet"
            : refundRow?.BankAccountID is not null ? "bank"
            : "cash";
        var meta = "{\"asset\":\"" + asset + "\"}";
        var groupId = Guid.NewGuid();

        await PostAsync(new PostFinancialEntryRequest
        {
            WebsiteId = order.WebsiteID,
            TransactionType = FinancialTransactionTypes.CustomerRefund,
            Flow = FinancialFlow.Out,
            Amount = amount,
            AmountUsd = usd,
            CurrencyCode = order.CurrencyCode,
            Title = $"Refund for order {order.OrderNumber}",
            Description = note,
            ReportToTax = order.ReportToTax,
            VendorVisible = false,
            OrderId = orderId,
            PaymentId = paymentId,
            WebsiteClientId = order.WebsiteClientID,
            MemberId = memberId,
            EventGroupId = groupId,
            MetaJson = meta,
            SkipGlProjection = true,
        }, ct);

        // A full refund treats the merchant fee as returned by the gateway. A partial refund keeps it.
        if (payment is not null
            && amount >= payment.Amount
            && payment.GatewayFeeOnMerchant
            && payment.GatewayFee > 0)
        {
            var feeUsd = payment.Amount > 0
                ? Math.Round(payment.GatewayFee * (payment.AmountUsd / payment.Amount), 4)
                : payment.GatewayFee;
            await PostAsync(new PostFinancialEntryRequest
            {
                WebsiteId = order.WebsiteID,
                TransactionType = FinancialTransactionTypes.GatewayFeeReversal,
                Flow = FinancialFlow.In,
                Amount = payment.GatewayFee,
                AmountUsd = feeUsd,
                CurrencyCode = order.CurrencyCode,
                Title = $"Gateway fee returned for order {order.OrderNumber}",
                Description = note,
                ReportToTax = order.ReportToTax,
                VendorVisible = false,
                OrderId = orderId,
                PaymentId = paymentId,
                WebsiteClientId = order.WebsiteClientID,
                MemberId = memberId,
                EventGroupId = groupId,
                MetaJson = meta,
                SkipGlProjection = true,
            }, ct);
        }

        try { await _gl.ProjectEventGroupAsync(order.WebsiteID, groupId, ct); }
        catch { /* never break commercial flows */ }
    }

    public async Task PostCustomerReturnImpactAsync(
        int orderId, int customerReturnRequestId,
        decimal siteShippingShare, decimal siteImpactAmount,
        string currencyCode, string? note, int? vendorId, decimal sellerShippingShare,
        int? memberId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var order = await _context.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.OrderID == orderId, ct);
        if (order is null) return;

        var sourceKey = $"RETURN-IMPACT:{customerReturnRequestId}";
        if (await _context.FinancialLedgerEntries.AnyAsync(
                e => e.WebsiteID == order.WebsiteID && e.IsCurrent
                     && e.MetaJson != null && e.MetaJson.Contains(sourceKey), ct))
            return;

        var groupId = Guid.NewGuid();
        var rate = order.ExchangeRateToUsd > 0 ? order.ExchangeRateToUsd : 1m;
        decimal ToUsd(decimal local) => decimal.Round(local * rate, 4);
        var meta = $"{{\"sourceKey\":\"{sourceKey}\",\"customerReturnRequestId\":{customerReturnRequestId}}}";

        if (siteShippingShare > 0)
        {
            await PostAsync(new PostFinancialEntryRequest
            {
                WebsiteId = order.WebsiteID,
                TransactionType = FinancialTransactionTypes.ReturnShipping,
                Flow = FinancialFlow.Out,
                Amount = siteShippingShare,
                AmountUsd = ToUsd(siteShippingShare),
                CurrencyCode = string.IsNullOrWhiteSpace(currencyCode) ? order.CurrencyCode : currencyCode,
                Title = $"Return shipping RMA #{customerReturnRequestId}",
                Description = note,
                ReportToTax = order.ReportToTax,
                VendorVisible = false,
                OrderId = orderId,
                WebsiteClientId = order.WebsiteClientID,
                EventGroupId = groupId,
                MemberId = memberId,
                MetaJson = meta,
                SkipGlProjection = true,
            }, ct);
        }

        if (sellerShippingShare > 0 && vendorId is int vid && vid > 0)
        {
            await PostAsync(new PostFinancialEntryRequest
            {
                WebsiteId = order.WebsiteID,
                TransactionType = FinancialTransactionTypes.ReturnShipping,
                Flow = FinancialFlow.Component,
                Amount = sellerShippingShare,
                AmountUsd = ToUsd(sellerShippingShare),
                CurrencyCode = string.IsNullOrWhiteSpace(currencyCode) ? order.CurrencyCode : currencyCode,
                Title = $"Seller return shipping RMA #{customerReturnRequestId}",
                Description = note,
                ReportToTax = order.ReportToTax,
                VendorVisible = true,
                VendorId = vid,
                OrderId = orderId,
                WebsiteClientId = order.WebsiteClientID,
                EventGroupId = groupId,
                MemberId = memberId,
                MetaJson = meta,
                SkipGlProjection = true,
            }, ct);
        }

        if (siteImpactAmount != 0)
        {
            await PostAsync(new PostFinancialEntryRequest
            {
                WebsiteId = order.WebsiteID,
                TransactionType = FinancialTransactionTypes.ReturnSiteImpact,
                Flow = siteImpactAmount < 0 ? FinancialFlow.Out : FinancialFlow.In,
                Amount = Math.Abs(siteImpactAmount),
                AmountUsd = ToUsd(Math.Abs(siteImpactAmount)),
                CurrencyCode = string.IsNullOrWhiteSpace(currencyCode) ? order.CurrencyCode : currencyCode,
                Title = siteImpactAmount < 0
                    ? $"Return site loss RMA #{customerReturnRequestId}"
                    : $"Return site profit RMA #{customerReturnRequestId}",
                Description = note,
                ReportToTax = order.ReportToTax,
                VendorVisible = false,
                OrderId = orderId,
                WebsiteClientId = order.WebsiteClientID,
                EventGroupId = groupId,
                MemberId = memberId,
                MetaJson = meta,
                SkipGlProjection = true,
            }, ct);
        }

        try { await _gl.ProjectEventGroupAsync(order.WebsiteID, groupId, ct); }
        catch { /* never break commercial flows */ }
    }

    public async Task PostInventoryCogsForOrderAsync(int orderId, int? stockDocumentId, int? memberId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.OrderID == orderId, ct);
        if (order is null) return;

        var sourceKey = stockDocumentId is int docId
            ? $"STOCK-COGS:{docId}"
            : $"STOCK-COGS:ORD:{orderId}";
        var already = await _context.FinancialLedgerEntries.AnyAsync(
                e => e.WebsiteID == order.WebsiteID && e.IsCurrent
                     && e.TransactionType == FinancialTransactionTypes.InventoryCogs
                     && e.MetaJson != null && e.MetaJson.Contains(sourceKey), ct);
        if (already) return;

        try { await SyncProductCostJournalAsync(orderId, memberId, warehouseTakesOver: true, ct); }
        catch { /* the warehouse cost is the one that must post */ }

        var usdToLocal = await SiteFx.UsdToLocalAsync(_context, order.WebsiteID, ct);
        decimal totalLocal = 0, totalUsd = 0;
        foreach (var item in order.OrderItems)
        {
            var qty = item.Quantity <= 0 ? 1 : item.Quantity;
            var costUnit = ResolveCostLocal(item);
            if (costUnit <= 0) continue;
            totalLocal += costUnit * qty;
            totalUsd += StockCost.TrustedUsd(costUnit, item.UnitCostUsd, usdToLocal) * qty;
        }
        if (totalLocal <= 0) return;

        var groupId = Guid.NewGuid();
        await PostAsync(new PostFinancialEntryRequest
        {
            WebsiteId = order.WebsiteID,
            TransactionType = FinancialTransactionTypes.InventoryCogs,
            Flow = FinancialFlow.Component,
            Amount = totalLocal,
            AmountUsd = Math.Round(totalUsd, 4),
            CurrencyCode = order.CurrencyCode,
            Title = $"COGS stock-out order {order.OrderNumber}",
            Description = stockDocumentId is int d
                ? $"Warehouse outbound #{d}"
                : "Non-WMS fulfill (inventory left on payment)",
            ReportToTax = order.ReportToTax,
            VendorVisible = false,
            OrderId = orderId,
            WebsiteClientId = order.WebsiteClientID,
            EventGroupId = groupId,
            MemberId = memberId,
            MetaJson = $"{{\"sourceKey\":\"{sourceKey}\",\"stockDocumentId\":{(stockDocumentId?.ToString() ?? "null")}}}",
        }, ct);
    }

    public async Task PostInventoryCogsReversalForReturnAsync(int orderId, int stockDocumentId, int? memberId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var order = await _context.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.OrderID == orderId, ct);
        if (order is null) return;

        var sourceKey = $"STOCK-COGS-REV:{stockDocumentId}";
        if (await _context.FinancialLedgerEntries.AnyAsync(
                e => e.WebsiteID == order.WebsiteID && e.IsCurrent
                     && e.TransactionType == FinancialTransactionTypes.InventoryCogsReversal
                     && e.MetaJson != null && e.MetaJson.Contains(sourceKey), ct))
            return;

        // Only reverse sellable return lines (defective scrap stays out of inventory asset).
        var lines = await _context.StockDocumentLines.AsNoTracking()
            .Where(l => l.StockDocumentID == stockDocumentId
                        && l.ReturnCondition != (byte)Domain.Enums.StockItemCondition.Defective)
            .ToListAsync(ct);
        if (lines.Count == 0) return;

        var usdToLocal = await SiteFx.UsdToLocalAsync(_context, order.WebsiteID, ct);
        decimal totalLocal = 0, totalUsd = 0;
        foreach (var line in lines)
        {
            var qty = Math.Abs(line.Quantity);
            if (qty <= 0) continue;
            totalLocal += line.UnitCost * qty;
            totalUsd += StockCost.TrustedUsd(line.UnitCost, line.UnitCostUsd, usdToLocal) * qty;
        }
        if (totalLocal <= 0)
        {
            // Fall back to original order cost proportion if return lines have zero unit cost.
            var items = await _context.OrderItems.AsNoTracking().Where(i => i.OrderID == orderId).ToListAsync(ct);
            foreach (var item in items)
            {
                var qty = item.Quantity <= 0 ? 1 : item.Quantity;
                var costUnit = ResolveCostLocal(item);
                if (costUnit <= 0) continue;
                totalLocal += costUnit * qty;
                totalUsd += StockCost.TrustedUsd(costUnit, item.UnitCostUsd, usdToLocal) * qty;
            }
        }
        if (totalLocal <= 0) return;

        var groupId = Guid.NewGuid();
        await PostAsync(new PostFinancialEntryRequest
        {
            WebsiteId = order.WebsiteID,
            TransactionType = FinancialTransactionTypes.InventoryCogsReversal,
            Flow = FinancialFlow.Component,
            Amount = totalLocal,
            AmountUsd = Math.Round(totalUsd, 4),
            CurrencyCode = order.CurrencyCode,
            Title = $"COGS reverse return order {order.OrderNumber}",
            Description = $"Warehouse return #{stockDocumentId}",
            ReportToTax = order.ReportToTax,
            VendorVisible = false,
            OrderId = orderId,
            WebsiteClientId = order.WebsiteClientID,
            EventGroupId = groupId,
            MemberId = memberId,
            MetaJson = $"{{\"sourceKey\":\"{sourceKey}\",\"stockDocumentId\":{stockDocumentId}}}",
        }, ct);
    }

    public async Task PostStockValueAsync(
        int websiteId, int stockDocumentId, decimal amount, decimal amountUsd, string currencyCode,
        string transactionType, string title, int? memberId, CancellationToken ct = default)
    {
        if (amount <= 0 || stockDocumentId <= 0 || string.IsNullOrWhiteSpace(transactionType)) return;

        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var sourceKey = $"{transactionType}:{stockDocumentId}";
        if (await _context.FinancialLedgerEntries.AnyAsync(
                e => e.WebsiteID == websiteId && e.IsCurrent
                     && e.TransactionType == transactionType
                     && e.MetaJson != null && e.MetaJson.Contains(sourceKey), ct))
            return;

        await PostAsync(new PostFinancialEntryRequest
        {
            WebsiteId = websiteId,
            TransactionType = transactionType,
            Flow = FinancialFlow.Component,
            Amount = amount,
            AmountUsd = Math.Round(amountUsd, 4),
            CurrencyCode = string.IsNullOrWhiteSpace(currencyCode) ? "USD" : currencyCode,
            Title = title,
            Description = sourceKey,
            ReportToTax = true,
            VendorVisible = false,
            EventGroupId = Guid.NewGuid(),
            MemberId = memberId,
            MetaJson = $"{{\"sourceKey\":\"{sourceKey}\",\"stockDocumentId\":{stockDocumentId}}}",
        }, ct);
    }

    public async Task PostVendorSettlementAsync(
        int websiteId, int? vendorId, int? settlementId, int? orderId, int? orderItemId,
        decimal amount, string currencyCode, decimal amountUsd, string title, bool reportToTax,
        int? memberId, CancellationToken ct = default)
    {
        if (amount <= 0) return;
        await PostAsync(new PostFinancialEntryRequest
        {
            WebsiteId = websiteId,
            TransactionType = FinancialTransactionTypes.VendorSettlement,
            Flow = FinancialFlow.Out,
            Amount = amount,
            AmountUsd = amountUsd,
            CurrencyCode = currencyCode,
            Title = title,
            ReportToTax = reportToTax,
            VendorVisible = true,
            VendorId = vendorId,
            OrderId = orderId,
            OrderItemId = orderItemId,
            SettlementId = settlementId,
            MemberId = memberId,
        }, ct);
    }

    public async Task<(bool Success, string? Error, FinancialLedgerEntry? Entry)> PostAdditionalChargeAsync(
        PostAdditionalChargeRequest request, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        if (request.Amount <= 0)
            return (false, "Amount must be positive.", null);

        var order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderID == request.OrderId, ct);
        if (order is null) return (false, "Order not found.", null);

        var title = string.IsNullOrWhiteSpace(request.Title) ? "Additional charge" : request.Title.Trim();
        var rate = order.GrandTotal > 0 && order.GrandTotalUsd > 0
            ? order.GrandTotalUsd / order.GrandTotal
            : (order.ExchangeRateToUsd <= 0 ? 1m : order.ExchangeRateToUsd);
        var usd = Math.Round(request.Amount * rate, 4);

        var groupId = Guid.NewGuid();
        var entry = await PostAsync(new PostFinancialEntryRequest
        {
            WebsiteId = order.WebsiteID,
            TransactionType = FinancialTransactionTypes.AdditionalCharge,
            Flow = FinancialFlow.In,
            Amount = request.Amount,
            AmountUsd = usd,
            CurrencyCode = order.CurrencyCode,
            Title = title,
            Description = request.Description,
            ReportToTax = request.ReportToTax,
            VendorVisible = false,
            OrderId = order.OrderID,
            WebsiteClientId = order.WebsiteClientID,
            EventGroupId = groupId,
            MemberId = request.MemberId,
            MetaJson = $"{{\"kind\":\"additional_charge\"}}",
        }, ct);

        if (request.RecordPayment)
        {
            var payment = new Payment
            {
                WebsiteID = order.WebsiteID,
                OrderID = order.OrderID,
                WebsiteClientID = order.WebsiteClientID,
                Method = request.PaymentMethod ?? (byte)3, // Manual
                Amount = request.Amount,
                CurrencyCode = order.CurrencyCode,
                ExchangeRateToUsd = order.ExchangeRateToUsd,
                AmountUsd = usd,
                Status = 2, // Paid
                TrackingCode = request.PaymentReference,
                PaidAt = DateTime.UtcNow,
                CreatedByMemberID = request.MemberId,
                CreatedAt = DateTime.UtcNow,
            };
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync(ct);
            entry.PaymentID = payment.PaymentID;
            await _context.SaveChangesAsync(ct);
        }

        return (true, null, entry);
    }

    public async Task<(bool Success, string? Error, FinancialLedgerEntry? Entry)> SupersedeAsync(
        long entryId, decimal newAmount, string? newTitle, string? newDescription,
        bool? reportToTax, string changeNote, int? memberId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        if (newAmount < 0) return (false, "Amount must be >= 0.", null);
        var old = await _context.FinancialLedgerEntries.FirstOrDefaultAsync(e => e.FinancialLedgerEntryID == entryId, ct);
        if (old is null) return (false, "Entry not found.", null);
        if (!old.IsCurrent) return (false, "Only current entries can be edited.", null);

        var oldAmount = old.Amount;
        old.IsCurrent = false;
        old.ChangeNote = string.IsNullOrWhiteSpace(changeNote)
            ? $"Edited: {oldAmount:0.####} → {newAmount:0.####}"
            : changeNote;

        var ratio = old.Amount > 0 ? newAmount / old.Amount : 1m;
        var entry = new FinancialLedgerEntry
        {
            WebsiteID = old.WebsiteID,
            TransactionType = old.TransactionType,
            Flow = old.Flow,
            Amount = newAmount,
            AmountUsd = Math.Round(old.AmountUsd * ratio, 4),
            CurrencyCode = old.CurrencyCode,
            OccurredDate = old.OccurredDate,
            OccurredTime = old.OccurredTime,
            OccurredAtUtc = old.OccurredAtUtc,
            Title = string.IsNullOrWhiteSpace(newTitle) ? old.Title : newTitle.Trim(),
            Description = newDescription ?? old.Description,
            ReportToTax = reportToTax ?? old.ReportToTax,
            VendorVisible = old.VendorVisible,
            VendorID = old.VendorID,
            OrderID = old.OrderID,
            OrderItemID = old.OrderItemID,
            PaymentID = old.PaymentID,
            SettlementID = old.SettlementID,
            WebsiteClientID = old.WebsiteClientID,
            EventGroupId = old.EventGroupId,
            Version = old.Version + 1,
            SupersedesEntryID = old.FinancialLedgerEntryID,
            IsCurrent = true,
            ChangeNote = $"Was {oldAmount:0.####} {old.CurrencyCode}",
            CreatedByMemberID = memberId,
            CreatedAt = DateTime.UtcNow,
            MetaJson = old.MetaJson,
        };
        _context.FinancialLedgerEntries.Add(entry);
        await _context.SaveChangesAsync(ct);
        return (true, null, entry);
    }

    // ── helpers ──────────────────────────────────────────────────────

    // Takes the caller's context: this only stages the row and the caller's SaveChanges writes it.
    private static void AddEntry(
        AppDbContext _context,
        Order order, Guid groupId, string type, byte flow,
        decimal amount, decimal amountUsd, string title, string? description,
        bool reportToTax, bool vendorVisible, int? paymentId, int? orderItemId, int? vendorId,
        int? memberId, DateTime occurredLocal)
    {
        if (amount <= 0) return;
        var occurredUtc = DateTime.SpecifyKind(occurredLocal, DateTimeKind.Local).ToUniversalTime();
        _context.FinancialLedgerEntries.Add(new FinancialLedgerEntry
        {
            WebsiteID = order.WebsiteID,
            TransactionType = type,
            Flow = flow,
            Amount = amount,
            AmountUsd = amountUsd,
            CurrencyCode = order.CurrencyCode,
            OccurredDate = DateOnly.FromDateTime(occurredLocal),
            OccurredTime = TimeOnly.FromDateTime(occurredLocal),
            OccurredAtUtc = occurredUtc,
            Title = title,
            Description = description,
            ReportToTax = reportToTax,
            VendorVisible = vendorVisible,
            VendorID = vendorId,
            OrderID = order.OrderID,
            OrderItemID = orderItemId,
            PaymentID = paymentId,
            WebsiteClientID = order.WebsiteClientID,
            EventGroupId = groupId,
            Version = 1,
            IsCurrent = true,
            CreatedByMemberID = memberId,
            CreatedAt = DateTime.UtcNow,
        });
    }

    private static decimal ResolveCostLocal(OrderItem item) =>
        ProductCost.Local(item.UnitCost, item.UnitCostUsd, item.UnitPrice, item.UnitPriceUsd, item.CatalogUnitPrice);

    public async Task PostWalletLiabilityAsync(
        int websiteId, decimal amount, string currencyCode, bool incoming,
        int? memberId, string? note, string sourceKey, CancellationToken ct = default)
    {
        if (amount <= 0 || string.IsNullOrWhiteSpace(sourceKey)) return;
        await using var lease = await DbLease.OpenAsync(_contextFactory, ct);
        var context = lease.Context;
        if (await context.FinancialLedgerEntries.AnyAsync(
                e => e.WebsiteID == websiteId && e.IsCurrent && e.MetaJson != null && e.MetaJson.Contains(sourceKey), ct))
            return;

        await PostAsync(new PostFinancialEntryRequest
        {
            WebsiteId = websiteId,
            TransactionType = incoming ? FinancialTransactionTypes.WalletDeposit : FinancialTransactionTypes.WalletWithdrawal,
            Flow = incoming ? FinancialFlow.In : FinancialFlow.Out,
            Amount = amount,
            AmountUsd = amount,
            CurrencyCode = string.IsNullOrWhiteSpace(currencyCode) ? "USD" : currencyCode,
            Title = incoming ? "Wallet top-up" : "Wallet withdrawal",
            Description = note,
            ReportToTax = true,
            VendorVisible = false,
            MemberId = memberId,
            MetaJson = "{\"sourceKey\":\"" + sourceKey + "\"}",
        }, ct);
    }

    private async Task ReverseSupersededJournalsAsync(int websiteId, IReadOnlyList<Guid> oldGroups, int? memberId, CancellationToken ct)
    {
        if (_journals is null || oldGroups.Count == 0) return;
        var keys = oldGroups.Select(g => $"L1:{g:N}").ToList();
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var ids = await context.JournalEntries.AsNoTracking()
            .Where(j => j.WebsiteID == websiteId && j.SourceKey != null && keys.Contains(j.SourceKey) && j.IsPosted && !j.IsReversed)
            .Select(j => j.JournalEntryID)
            .ToListAsync(ct);
        foreach (var id in ids)
            await _journals.ReverseAsync(id, memberId, "Superseded by a new order breakdown", ct);
    }

    private async Task SyncProductCostJournalAsync(int orderId, int? memberId, bool warehouseTakesOver, CancellationToken ct)
    {
        if (_journals is null || _coa is null) return;
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var order = await context.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.OrderID == orderId, ct);
        if (order is null) return;

        var prefix = $"ORDER-COST:{orderId}";
        var open = await context.JournalEntries.Include(j => j.JournalEntryLines)
            .Where(j => j.WebsiteID == order.WebsiteID && j.IsPosted && !j.IsReversed
                        && j.SourceKey != null && j.SourceKey.StartsWith(prefix))
            .ToListAsync(ct);

        var hasWarehouse = warehouseTakesOver || await context.FinancialLedgerEntries.AnyAsync(
            e => e.OrderID == orderId && e.IsCurrent && e.TransactionType == FinancialTransactionTypes.InventoryCogs, ct);

        decimal cost = 0;
        if (!hasWarehouse)
        {
            foreach (var item in order.OrderItems)
            {
                var qty = item.Quantity <= 0 ? 1 : item.Quantity;
                var unit = ResolveCostLocal(item);
                if (unit > 0) cost += unit * qty;
            }
        }

        var current = open.FirstOrDefault();
        var currentDebit = current?.JournalEntryLines.Sum(l => l.Debit) ?? 0;
        if (!hasWarehouse && current is not null && cost > 0 && Math.Abs(currentDebit - cost) < 0.0001m)
            return;

        foreach (var journal in open)
            await _journals.ReverseAsync(journal.JournalEntryID, memberId, "Product cost replaced", ct);
        if (cost <= 0) return;

        var when = order.PaidAt ?? order.CreatedAt;
        var date = DateOnly.FromDateTime(when);
        await _coa.EnsureSeededAsync(order.WebsiteID, ct);
        await _coa.EnsurePeriodForDateAsync(order.WebsiteID, date, ct);
        var accounts = await context.ChartOfAccounts.AsNoTracking()
            .Where(a => a.WebsiteID == order.WebsiteID && a.IsSystem)
            .ToDictionaryAsync(a => a.Code, a => a.ChartOfAccountID, StringComparer.OrdinalIgnoreCase, ct);
        if (!accounts.TryGetValue(GlAccount.Cogs.Code(), out var cogs) || cogs == 0) return;
        if (!accounts.TryGetValue(GlAccount.AccountsPayable.Code(), out var ap) || ap == 0) return;

        var key = prefix;
        if (await context.JournalEntries.AnyAsync(j => j.WebsiteID == order.WebsiteID && j.SourceKey == key, ct))
            key = $"{prefix}:{DateTime.UtcNow:yyyyMMddHHmmssfff}";

        var lines = new List<JournalLineDto>
        {
            new() { ChartOfAccountID = cogs, Debit = cost, Credit = 0, Description = "Product cost" },
            new() { ChartOfAccountID = ap, Debit = 0, Credit = cost, Description = "Product cost payable" },
        };
        var (ok, _, entry) = await _journals.CreateDraftAsync(
            order.WebsiteID, date, $"Product cost {order.OrderNumber}", order.CurrencyCode, order.ReportToTax, lines, memberId,
            "OrderCost", key, ct);
        if (ok && entry is not null)
            await _journals.PostAsync(entry.JournalEntryID, memberId, ct);
    }

    private static IQueryable<FinancialLedgerEntry> ApplyFilter(
        IQueryable<FinancialLedgerEntry> q, FinancialLedgerFilter filter)
    {
        if (filter.WebsiteId is int wid) q = q.Where(e => e.WebsiteID == wid);
        if (filter.CurrentOnly) q = q.Where(e => e.IsCurrent);
        if (filter.VendorVisibleOnly) q = q.Where(e => e.VendorVisible);
        if (!string.IsNullOrWhiteSpace(filter.TransactionType))
            q = q.Where(e => e.TransactionType == filter.TransactionType);
        if (filter.Flow is byte flow) q = q.Where(e => e.Flow == flow);
        if (filter.OrderId is int oid) q = q.Where(e => e.OrderID == oid);
        if (filter.VendorId is int vid) q = q.Where(e => e.VendorID == vid);
        if (filter.WebsiteClientId is int cid) q = q.Where(e => e.WebsiteClientID == cid);
        if (filter.FromDate is DateOnly from) q = q.Where(e => e.OccurredDate >= from);
        if (filter.ToDate is DateOnly to) q = q.Where(e => e.OccurredDate <= to);
        if (filter.ReportToTax is bool tax) q = q.Where(e => e.ReportToTax == tax);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var s = filter.Search.Trim();
            q = q.Where(e => e.Title.Contains(s)
                             || (e.Description != null && e.Description.Contains(s))
                             || e.TransactionType.Contains(s));
        }
        return q;
    }

    private static FinancialLedgerEntryDto MapDto(FinancialLedgerEntry e) => new()
    {
        FinancialLedgerEntryID = e.FinancialLedgerEntryID,
        WebsiteID = e.WebsiteID,
        TransactionType = e.TransactionType,
        Flow = e.Flow,
        Amount = e.Amount,
        AmountUsd = e.AmountUsd,
        CurrencyCode = e.CurrencyCode,
        OccurredDate = e.OccurredDate,
        OccurredTime = e.OccurredTime,
        OccurredAtUtc = e.OccurredAtUtc,
        Title = e.Title,
        Description = e.Description,
        ReportToTax = e.ReportToTax,
        VendorVisible = e.VendorVisible,
        VendorID = e.VendorID,
        VendorName = e.Vendor?.Name,
        OrderID = e.OrderID,
        OrderNumber = e.Order?.OrderNumber,
        OrderItemID = e.OrderItemID,
        PaymentID = e.PaymentID,
        SettlementID = e.SettlementID,
        WebsiteClientID = e.WebsiteClientID,
        EventGroupId = e.EventGroupId,
        Version = e.Version,
        SupersedesEntryID = e.SupersedesEntryID,
        IsCurrent = e.IsCurrent,
        ChangeNote = e.ChangeNote,
        CreatedByMemberID = e.CreatedByMemberID,
        CreatedAt = e.CreatedAt,
        MetaJson = e.MetaJson,
    };
}
