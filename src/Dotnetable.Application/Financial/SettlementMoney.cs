using Dotnetable.Domain.Entities;
using Dotnetable.Domain.Enums;

namespace Dotnetable.Application.Financial;

/// <summary>Who a settlement balance is grouped by. Stored as <c>SettlementPayment.PartyKind</c>.</summary>
public static class SettlementPartyKind
{
    public const byte Vendor = 1;
    public const byte Website = 2;
    public const byte Supplier = 3;
    /// <summary>A settlement with no vendor, website, or supplier. The id is the settlement id.</summary>
    public const byte Document = 4;
}

/// <summary>
/// Payable math shared by the settlement balance report and the pay action.
/// The obligation is the source (site) total when that was stored, otherwise the destination total.
/// A legacy row marked paid with no paid amount counts as fully paid.
/// </summary>
public static class SettlementMoney
{
    public const decimal Tolerance = 0.0001m;

    public static decimal Round(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    public static decimal Obligation(Settlement settlement) =>
        settlement.SourceTotalAmount > 0 ? settlement.SourceTotalAmount : settlement.TotalAmount;

    public static decimal RecognizedPaid(Settlement settlement)
    {
        var obligation = Obligation(settlement);
        if (settlement.Status == (byte)SettlementStatus.Paid && settlement.PaidAmount <= 0)
            return obligation;
        return settlement.PaidAmount;
    }

    public static decimal Remainder(Settlement settlement)
    {
        var left = Obligation(settlement) - RecognizedPaid(settlement);
        return left <= Tolerance ? 0 : Round(left);
    }

    public static string CurrencyOf(Settlement settlement)
    {
        var code = string.IsNullOrWhiteSpace(settlement.SourceCurrencyCode)
            ? settlement.CurrencyCode
            : settlement.SourceCurrencyCode;
        return string.IsNullOrWhiteSpace(code) ? "" : code.Trim().ToUpperInvariant();
    }

    /// <summary>Vendor wins over linked website and supplier so one seller is one balance.</summary>
    public static (byte Kind, int Id) PartyOf(Settlement settlement)
    {
        if (settlement.VendorID is int vendorId) return (SettlementPartyKind.Vendor, vendorId);
        if (settlement.TargetWebsiteID is int websiteId) return (SettlementPartyKind.Website, websiteId);
        if (settlement.SupplierID is int supplierId) return (SettlementPartyKind.Supplier, supplierId);
        return (SettlementPartyKind.Document, settlement.SettlementID);
    }
}
