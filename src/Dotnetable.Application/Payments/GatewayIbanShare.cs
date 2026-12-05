namespace Dotnetable.Application.Payments;

/// <summary>One destination on a multi-merchant gateway. Which share is principal is decided later.</summary>
public sealed class GatewayIbanShare
{
    public string Iban { get; set; } = "";

    /// <summary>Percent of the charged amount, 0–100. The shares on one gateway must total 100.</summary>
    public decimal Percent { get; set; }
}
