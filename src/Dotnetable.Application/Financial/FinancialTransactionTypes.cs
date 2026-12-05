namespace Dotnetable.Application.Financial;

/// <summary>
/// Well-known <c>FinancialLedgerEntry.TransactionType</c> codes.
/// Not exhaustive — callers may post any non-empty string for future kinds.
/// </summary>
public static class FinancialTransactionTypes
{
    public const string CustomerPayment = "CustomerPayment";
    /// <summary>Fee a payment gateway withheld. Cash out and an operating expense of the sale when the payment has an order.</summary>
    public const string GatewayFee = "GatewayFee";
    /// <summary>Full refund of a payment whose gateway returned the fee. Reverses <see cref="GatewayFee"/>.</summary>
    public const string GatewayFeeReversal = "GatewayFeeReversal";
    /// <summary>Product cost when no warehouse issue has been posted. Dr COGS, Cr accounts payable. Replaced by <see cref="InventoryCogs"/>.</summary>
    public const string ProductCost = "ProductCost";
    /// <summary>Customer wallet top-up. Dr cash, Cr customer deposits.</summary>
    public const string WalletDeposit = "WalletDeposit";
    /// <summary>Customer wallet paid out. Dr customer deposits, Cr cash.</summary>
    public const string WalletWithdrawal = "WalletWithdrawal";
    public const string CustomerRefund = "CustomerRefund";
    public const string AdditionalCharge = "AdditionalCharge";
    public const string OrderShipping = "OrderShipping";
    public const string OrderTax = "OrderTax";
    public const string OrderDiscount = "OrderDiscount";
    public const string OrderMarkup = "OrderMarkup";
    public const string OrderLineRevenue = "OrderLineRevenue";
    public const string OrderLineCost = "OrderLineCost";
    public const string OrderLineProfit = "OrderLineProfit";
    /// <summary>GL inventory issue (Dr COGS · Cr Inventory) when goods leave stock (outbound post / non-WMS fulfill).</summary>
    public const string InventoryCogs = "InventoryCogs";
    /// <summary>GL reverse of <see cref="InventoryCogs"/> when a return is posted sellable (Dr Inventory · Cr COGS).</summary>
    public const string InventoryCogsReversal = "InventoryCogsReversal";
    /// <summary>Goods received. Dr inventory, Cr accounts payable. Not a vendor-settlement expense.</summary>
    public const string InventoryReceipt = "InventoryReceipt";
    /// <summary>Stock count or adjustment that increases warehouse value. Dr inventory, Cr other income.</summary>
    public const string InventoryIncrease = "InventoryIncrease";
    /// <summary>Stock count or adjustment that decreases warehouse value. Dr COGS, Cr inventory.</summary>
    public const string InventoryDecrease = "InventoryDecrease";
    public const string VendorSettlement = "VendorSettlement";
    /// <summary>Unpaid vendor accrual dropped because the order was cancelled or refunded. Dr accounts payable, Cr vendor settlements.</summary>
    public const string VendorSettlementReversal = "VendorSettlementReversal";
    public const string VendorCreditGrant = "VendorCreditGrant";
    public const string VendorCreditSale = "VendorCreditSale";
    public const string VendorCreditRefund = "VendorCreditRefund";
    public const string WalletCredit = "WalletCredit";
    public const string WalletDebit = "WalletDebit";
    public const string SettlementPaid = "SettlementPaid";
    public const string Adjustment = "Adjustment";
    public const string Manual = "Manual";
    /// <summary>Site-paid share of customer-return shipping (cash/expense).</summary>
    public const string ReturnShipping = "ReturnShipping";
    /// <summary>Analytical site profit or loss of a completed customer return (not a second cash movement).</summary>
    public const string ReturnSiteImpact = "ReturnSiteImpact";

    /// <summary>Agency contract billed to a client site. Dr accounts receivable, Cr agency contract income. Website 1 only.</summary>
    public const string AgencyContractRevenue = "AgencyContractRevenue";

    /// <summary>Agency supplier cost of a contract, in the sale currency. Dr contract cost, Cr accounts payable.</summary>
    public const string AgencyContractCost = "AgencyContractCost";

    /// <summary>Client installment received. Dr cash, Cr accounts receivable.</summary>
    public const string AgencyContractReceipt = "AgencyContractReceipt";

    /// <summary>Supplier cost paid. Dr accounts payable, Cr cash.</summary>
    public const string AgencyContractCostPayment = "AgencyContractCostPayment";

    /// <summary>Uncollected service principal forgiven. Dr contract income, Cr accounts receivable.</summary>
    public const string AgencyContractWaiver = "AgencyContractWaiver";

    /// <summary>Installment financing. Dr accounts receivable, Cr financing income (4510). Not service revenue.</summary>
    public const string AgencyContractFinancing = "AgencyContractFinancing";

    /// <summary>Unearned financing forgiven. Dr financing income, Cr accounts receivable.</summary>
    public const string AgencyContractFinancingWaiver = "AgencyContractFinancingWaiver";

    /// <summary>VAT on the service price. Dr accounts receivable, Cr tax payable (2200).</summary>
    public const string AgencyContractTax = "AgencyContractTax";

    /// <summary>VAT forgiven with an unpaid installment. Dr tax payable, Cr accounts receivable.</summary>
    public const string AgencyContractTaxWaiver = "AgencyContractTaxWaiver";
}

/// <summary>Values for <c>FinancialLedgerEntry.Flow</c>.</summary>
public static class FinancialFlow
{
    public const byte In = 1;
    public const byte Out = 2;
    /// <summary>Analytical component (shipping/markup/profit breakdown) — not a separate cash movement.</summary>
    public const byte Component = 3;
}
