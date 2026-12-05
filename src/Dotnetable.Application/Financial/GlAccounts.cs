using Dotnetable.Domain.Enums;

namespace Dotnetable.Application.Financial;

/// <summary>
/// The accounts the books always use. The number is the chart code, so a screen can offer the
/// name and the posting code is not typed by hand.
/// </summary>
public enum GlAccount
{
    Cash = 1100,
    Bank = 1200,
    AccountsReceivable = 1300,
    Inventory = 1400,
    AccountsPayable = 2100,
    CustomerDeposits = 2150,
    VatPayable = 2200,
    PayrollTaxPayable = 2250,
    InsurancePayable = 2300,
    PayrollPayable = 2400,
    Equity = 3100,
    RetainedEarnings = 3200,
    Sales = 4100,
    ShippingIncome = 4200,
    MarkupIncome = 4300,
    OtherIncome = 4400,
    AgencyContractIncome = 4500,
    AgencyFinancingIncome = 4510,
    Cogs = 5100,
    PayrollExpense = 5200,
    EmployerInsurance = 5300,
    RefundsAndDiscounts = 5400,
    VendorSettlements = 5500,
    OperatingExpenses = 5600,
    GatewayFees = 5610,
    AgencyContractCost = 5700,
}

public static class GlAccounts
{
    public static string Code(this GlAccount account) => ((int)account).ToString(System.Globalization.CultureInfo.InvariantCulture);

    public static GlAccount? Find(string? code)
    {
        if (!int.TryParse(code, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var number))
            return null;
        return Enum.IsDefined(typeof(GlAccount), number) ? (GlAccount)number : null;
    }

    public static string NameEn(this GlAccount account) => account switch
    {
        GlAccount.Cash => "Cash",
        GlAccount.Bank => "Bank",
        GlAccount.AccountsReceivable => "Accounts receivable",
        GlAccount.Inventory => "Inventory",
        GlAccount.AccountsPayable => "Accounts payable",
        GlAccount.CustomerDeposits => "Customer wallet deposits",
        GlAccount.VatPayable => "VAT payable",
        GlAccount.PayrollTaxPayable => "Payroll tax payable",
        GlAccount.InsurancePayable => "Insurance payable",
        GlAccount.PayrollPayable => "Payroll payable",
        GlAccount.Equity => "Equity",
        GlAccount.RetainedEarnings => "Retained earnings",
        GlAccount.Sales => "Sales",
        GlAccount.ShippingIncome => "Shipping income",
        GlAccount.MarkupIncome => "Markup income",
        GlAccount.OtherIncome => "Other income",
        GlAccount.AgencyContractIncome => "Agency contract income",
        GlAccount.AgencyFinancingIncome => "Agency contract financing income",
        GlAccount.Cogs => "Cost of goods sold",
        GlAccount.PayrollExpense => "Payroll expense",
        GlAccount.EmployerInsurance => "Employer insurance expense",
        GlAccount.RefundsAndDiscounts => "Refunds and discounts",
        GlAccount.VendorSettlements => "Vendor settlements",
        GlAccount.OperatingExpenses => "Operating expenses",
        GlAccount.GatewayFees => "Payment gateway fees",
        GlAccount.AgencyContractCost => "Agency contract cost",
        _ => account.ToString(),
    };

    public static string NameFa(this GlAccount account) => account switch
    {
        GlAccount.Cash => "صندوق",
        GlAccount.Bank => "بانک",
        GlAccount.AccountsReceivable => "حساب‌های دریافتنی",
        GlAccount.Inventory => "موجودی کالا",
        GlAccount.AccountsPayable => "حساب‌های پرداختنی",
        GlAccount.CustomerDeposits => "پیش‌دریافت مشتری (کیف پول)",
        GlAccount.VatPayable => "مالیات ارزش افزوده",
        GlAccount.PayrollTaxPayable => "مالیات حقوق",
        GlAccount.InsurancePayable => "بیمه پرداختنی",
        GlAccount.PayrollPayable => "حقوق پرداختنی",
        GlAccount.Equity => "سرمایه",
        GlAccount.RetainedEarnings => "سود انباشته",
        GlAccount.Sales => "فروش",
        GlAccount.ShippingIncome => "درآمد پست",
        GlAccount.MarkupIncome => "درآمد روکشی",
        GlAccount.OtherIncome => "سایر درآمدها",
        GlAccount.AgencyContractIncome => "درآمد قرارداد آژانس",
        GlAccount.AgencyFinancingIncome => "درآمد سود اقساط قرارداد",
        GlAccount.Cogs => "بهای تمام‌شده کالا",
        GlAccount.PayrollExpense => "هزینه حقوق",
        GlAccount.EmployerInsurance => "بیمه سهم کارفرما",
        GlAccount.RefundsAndDiscounts => "برگشت از فروش و تخفیف",
        GlAccount.VendorSettlements => "تسویه فروشنده",
        GlAccount.OperatingExpenses => "هزینه‌های عملیاتی",
        GlAccount.GatewayFees => "کارمزد درگاه پرداخت",
        GlAccount.AgencyContractCost => "هزینه قرارداد آژانس",
        _ => account.ToString(),
    };

    public static GlAccountType Type(this GlAccount account) => account switch
    {
        GlAccount.Cash or GlAccount.Bank or GlAccount.AccountsReceivable or GlAccount.Inventory => GlAccountType.Asset,
        GlAccount.AccountsPayable or GlAccount.CustomerDeposits or GlAccount.VatPayable
            or GlAccount.PayrollTaxPayable or GlAccount.InsurancePayable or GlAccount.PayrollPayable => GlAccountType.Liability,
        GlAccount.Equity or GlAccount.RetainedEarnings => GlAccountType.Equity,
        GlAccount.Sales or GlAccount.ShippingIncome or GlAccount.MarkupIncome or GlAccount.OtherIncome
            or GlAccount.AgencyContractIncome or GlAccount.AgencyFinancingIncome => GlAccountType.Income,
        _ => GlAccountType.Expense,
    };

    public static int Sort(this GlAccount account) => ((int)account);

    public static string Label(this GlAccount account) => $"{account.NameFa()} — {account.NameEn()} ({account.Code()})";
}

/// <summary>Who a journal line is about. The chart account stays the fixed enum; this is the sub-ledger.</summary>
public enum JournalPartyKind : byte
{
    Customer = 1,
    Vendor = 2,
    Bank = 3,
}
