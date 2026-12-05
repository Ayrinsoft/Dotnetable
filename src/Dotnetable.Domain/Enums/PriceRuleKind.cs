namespace Dotnetable.Domain.Enums;

/// <summary>
/// How a catalog price rule moves the stored sell price.
/// Markup adds. Underlay and discount subtract. Discount also keeps the previous price as compare-at.
/// </summary>
public enum PriceRuleKind : byte
{
    Markup = 1,
    Underlay = 2,
    Discount = 3,
}
