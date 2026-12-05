CREATE TABLE [dbo].[OrderWarehouseReservations] (
    [OrderWarehouseReservationID] INT IDENTITY (1, 1) NOT NULL,
    [OrderID]                     INT NOT NULL,
    [WarehouseID]                 INT NOT NULL,
    [ProductVariantID]            INT NOT NULL,
    [Quantity]                    INT NOT NULL,
    CONSTRAINT [PK_OrderWarehouseReservations] PRIMARY KEY CLUSTERED ([OrderWarehouseReservationID] ASC),
    CONSTRAINT [FK_OrderWarehouseReservations_Orders] FOREIGN KEY ([OrderID]) REFERENCES [dbo].[Orders] ([OrderID]),
    CONSTRAINT [FK_OrderWarehouseReservations_Warehouses] FOREIGN KEY ([WarehouseID]) REFERENCES [dbo].[Warehouses] ([WarehouseID]),
    CONSTRAINT [FK_OrderWarehouseReservations_ProductVariants] FOREIGN KEY ([ProductVariantID]) REFERENCES [dbo].[ProductVariants] ([ProductVariantID])
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [UQ_OrderWarehouseReservations_Order_Warehouse_Variant]
    ON [dbo].[OrderWarehouseReservations] ([OrderID] ASC, [WarehouseID] ASC, [ProductVariantID] ASC);
GO
