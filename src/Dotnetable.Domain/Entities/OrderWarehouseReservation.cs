namespace Dotnetable.Domain.Entities;

/// <summary>
/// Units a checkout held in one warehouse for one order line.
/// Release and the outbound pick use these rows so a second warehouse is not dropped.
/// </summary>
public class OrderWarehouseReservation
{
    public int OrderWarehouseReservationID { get; set; }

    public int OrderID { get; set; }

    public int WarehouseID { get; set; }

    public int ProductVariantID { get; set; }

    public int Quantity { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Warehouse Warehouse { get; set; } = null!;

    public virtual ProductVariant ProductVariant { get; set; } = null!;
}
