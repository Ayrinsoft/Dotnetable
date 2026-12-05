namespace Dotnetable.Domain.Enums;

/// <summary>Commercial contract a client website holds with the agency (website 1).</summary>
public enum AgencyContractKind : byte
{
    WebsiteBuild = 1,
    Maintenance = 2,
    Hosting = 3,
    Domain = 4,
    ContentProduction = 5,
    Seo = 6,
    CustomDevelopment = 7,
    Advertising = 8,
    Training = 9,
    Ssl = 10,
    Backup = 11,
    Consulting = 12,
    Other = 99,
}
