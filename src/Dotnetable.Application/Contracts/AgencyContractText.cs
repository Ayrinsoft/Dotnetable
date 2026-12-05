using Dotnetable.Domain.Enums;

namespace Dotnetable.Application.Contracts;

public static class AgencyContractText
{
    public const string AttachmentEntityType = "AgencyContract";

    public static string KindName(byte kind) => ((AgencyContractKind)kind) switch
    {
        AgencyContractKind.WebsiteBuild => "Website build",
        AgencyContractKind.Maintenance => "Maintenance",
        AgencyContractKind.Hosting => "Hosting",
        AgencyContractKind.Domain => "Domain",
        AgencyContractKind.ContentProduction => "Content production",
        AgencyContractKind.Seo => "SEO",
        AgencyContractKind.CustomDevelopment => "Custom development",
        AgencyContractKind.Advertising => "Advertising",
        AgencyContractKind.Training => "Training",
        AgencyContractKind.Ssl => "SSL certificate",
        AgencyContractKind.Backup => "Backup",
        AgencyContractKind.Consulting => "Consulting",
        AgencyContractKind.Other => "Other",
        _ => "Contract",
    };

    public static string StatusName(byte status) => ((AgencyContractStatus)status) switch
    {
        AgencyContractStatus.Draft => "Draft",
        AgencyContractStatus.Active => "Active",
        AgencyContractStatus.Completed => "Completed",
        AgencyContractStatus.Cancelled => "Cancelled",
        AgencyContractStatus.Renewed => "Renewed",
        _ => "Contract",
    };

    public static string InstallmentStatusName(byte status) => ((AgencyInstallmentStatus)status) switch
    {
        AgencyInstallmentStatus.Open => "Open",
        AgencyInstallmentStatus.Partial => "Partial",
        AgencyInstallmentStatus.Paid => "Paid",
        AgencyInstallmentStatus.Waived => "Waived",
        _ => "Open",
    };

    public static IReadOnlyList<(byte Value, string Name)> Kinds { get; } =
        Enum.GetValues<AgencyContractKind>().Select(k => ((byte)k, KindName((byte)k))).ToList();
}
