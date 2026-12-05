using Dotnetable.Application.DTOs;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Entities;
using Dotnetable.Infrastructure.Data;
using Dotnetable.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Dotnetable.Infrastructure.Services;

public class WarehouseService : IWarehouseService
{
    // Contexts come from DbLease per operation: it joins an ambient transaction when one is in
    // flight and otherwise opens a short-lived context, so nothing is shared across a circuit.
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public WarehouseService(IDbContextFactory<AppDbContext> contextFactory) => _contextFactory = contextFactory;

    public async Task EnsureDefaultAsync(int websiteId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        if (await _context.Warehouses.AnyAsync(w => w.WebsiteID == websiteId, ct)) return;
        _context.Warehouses.Add(new Warehouse
        {
            WebsiteID = websiteId,
            Code = "MAIN",
            Name = "Main warehouse",
            IsDefault = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        });
        await _context.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Warehouse>> GetAllAsync(int websiteId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        await EnsureDefaultAsync(websiteId, ct);
        return await _context.Warehouses.AsNoTracking()
            .Where(w => w.WebsiteID == websiteId)
            .OrderByDescending(w => w.IsDefault).ThenBy(w => w.Name)
            .ToListAsync(ct);
    }

    public async Task<PagedResult<Warehouse>> GetPagedAsync(int websiteId, GridQuery query, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        await EnsureDefaultAsync(websiteId, ct);

        var q = _context.Warehouses.AsNoTracking()
            .Where(w => w.WebsiteID == websiteId);

        if (query.GetSearch(nameof(Warehouse.Code)) is string code)
            q = q.Where(w => w.Code.Contains(code));
        if (query.GetSearch(nameof(Warehouse.Name)) is string name)
            q = q.Where(w => w.Name.Contains(name));
        if (query.GetSearch(nameof(Warehouse.IsDefault)) is string def && bool.TryParse(def, out var isDefault))
            q = q.Where(w => w.IsDefault == isDefault);
        if (query.GetSearch(nameof(Warehouse.IsActive)) is string active && bool.TryParse(active, out var isActive))
            q = q.Where(w => w.IsActive == isActive);

        var total = await q.CountAsync(ct);
        var ordered = string.IsNullOrWhiteSpace(query.OrderBy)
            ? q.OrderByDescending(w => w.IsDefault).ThenBy(w => w.Name)
            : q.ApplyOrderBy(query.OrderBy, nameof(Warehouse.Name));
        var items = await ordered.Skip(query.Skip).Take(query.Take).ToListAsync(ct);

        return new PagedResult<Warehouse> { Items = items, TotalCount = total };
    }

    public async Task<Warehouse> UpsertAsync(Warehouse warehouse, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        warehouse.Code = warehouse.Code.Trim();
        warehouse.Name = warehouse.Name.Trim();
        warehouse.Address = string.IsNullOrWhiteSpace(warehouse.Address) ? null : warehouse.Address.Trim();

        var codeTaken = await _context.Warehouses.AnyAsync(w =>
            w.WebsiteID == warehouse.WebsiteID
            && w.WarehouseID != warehouse.WarehouseID
            && w.Code == warehouse.Code, ct);
        if (codeTaken)
            throw new InvalidOperationException("A warehouse with this code already exists on the site.");

        if (warehouse.IsDefault)
        {
            var others = await _context.Warehouses
                .Where(w => w.WebsiteID == warehouse.WebsiteID && w.WarehouseID != warehouse.WarehouseID && w.IsDefault)
                .ToListAsync(ct);
            foreach (var o in others) o.IsDefault = false;
        }

        if (warehouse.WarehouseID == 0)
        {
            warehouse.CreatedAt = DateTime.UtcNow;
            _context.Warehouses.Add(warehouse);
        }
        else
        {
            var existing = await _context.Warehouses.FirstAsync(w => w.WarehouseID == warehouse.WarehouseID, ct);
            existing.Code = warehouse.Code;
            existing.Name = warehouse.Name;
            existing.Address = warehouse.Address;
            existing.IsDefault = warehouse.IsDefault;
            existing.IsActive = warehouse.IsActive;
            warehouse = existing;
        }
        await _context.SaveChangesAsync(ct);
        return warehouse;
    }

    public async Task<IReadOnlyList<WarehouseStock>> GetStockAsync(int warehouseId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        return await _context.WarehouseStocks.AsNoTracking()
            .Include(s => s.ProductVariant).ThenInclude(v => v.Product)
            .Where(s => s.WarehouseID == warehouseId)
            .OrderBy(s => s.ProductVariant.Sku)
            .ToListAsync(ct);
    }

    public async Task<int?> GetDefaultWarehouseIdAsync(int websiteId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var hasAny = await _context.Warehouses.AsNoTracking()
            .AnyAsync(w => w.WebsiteID == websiteId && w.IsActive, ct);
        if (!hasAny) return null;

        await EnsureDefaultAsync(websiteId, ct);
        return await _context.Warehouses.AsNoTracking()
            .Where(w => w.WebsiteID == websiteId && w.IsActive)
            .OrderByDescending(w => w.IsDefault)
            .Select(w => (int?)w.WarehouseID)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<int> GetAvailableAsync(int warehouseId, int productVariantId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var stock = await _context.WarehouseStocks.AsNoTracking()
            .FirstOrDefaultAsync(s => s.WarehouseID == warehouseId && s.ProductVariantID == productVariantId, ct);
        if (stock is null) return 0;
        return Math.Max(0, stock.QuantityOnHand - stock.QuantityReserved);
    }

    // Atomic conditional UPDATE — see the note on InventoryService.ReserveAsync.
    public async Task<bool> ReserveAsync(int warehouseId, int productVariantId, int qty, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        if (qty <= 0) return true;

        var affected = await _context.WarehouseStocks
            .Where(s => s.WarehouseID == warehouseId
                        && s.ProductVariantID == productVariantId
                        && s.QuantityOnHand - s.QuantityReserved >= qty)
            .ExecuteUpdateAsync(u => u.SetProperty(s => s.QuantityReserved, s => s.QuantityReserved + qty), ct);

        if (affected > 0) await RefreshTrackedAsync(_context, warehouseId, productVariantId, ct);
        return affected > 0;
    }

    public async Task ReleaseReservationAsync(int warehouseId, int productVariantId, int qty, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        if (qty <= 0) return;

        await _context.WarehouseStocks
            .Where(s => s.WarehouseID == warehouseId && s.ProductVariantID == productVariantId)
            .ExecuteUpdateAsync(u => u.SetProperty(
                s => s.QuantityReserved,
                s => s.QuantityReserved > qty ? s.QuantityReserved - qty : 0), ct);

        await RefreshTrackedAsync(_context, warehouseId, productVariantId, ct);
    }

    /// <summary>
    /// ExecuteUpdate bypasses the change tracker, so a WarehouseStock this context already loaded
    /// would keep serving the pre-reservation counter. See InventoryService.RefreshTrackedAsync.
    /// </summary>
    private async Task RefreshTrackedAsync(AppDbContext _context, int warehouseId, int productVariantId, CancellationToken ct)
    {
        var tracked = _context.ChangeTracker.Entries<WarehouseStock>()
            .FirstOrDefault(e => e.Entity.WarehouseID == warehouseId && e.Entity.ProductVariantID == productVariantId);

        if (tracked is not null)
            await tracked.ReloadAsync(ct);
    }

    public async Task<int> SumOnHandForVariantAsync(int websiteId, int productVariantId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        return await _context.WarehouseStocks.AsNoTracking()
            .Where(s => s.Warehouse.WebsiteID == websiteId && s.ProductVariantID == productVariantId)
            .SumAsync(s => (int?)s.QuantityOnHand, ct) ?? 0;
    }

    public async Task<IReadOnlyList<WarehouseReserveSlice>?> ReserveAcrossAsync(
        int websiteId, int productVariantId, int qty, CancellationToken ct = default)
    {
        if (qty <= 0) return Array.Empty<WarehouseReserveSlice>();

        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var warehouses = await _context.Warehouses.AsNoTracking()
            .Where(w => w.WebsiteID == websiteId && w.IsActive)
            .OrderByDescending(w => w.IsDefault)
            .ThenBy(w => w.WarehouseID)
            .Select(w => w.WarehouseID)
            .ToListAsync(ct);
        if (warehouses.Count == 0) return Array.Empty<WarehouseReserveSlice>();

        var stocks = await _context.WarehouseStocks
            .Where(s => s.ProductVariantID == productVariantId && warehouses.Contains(s.WarehouseID))
            .ToListAsync(ct);

        var plan = new List<WarehouseReserveSlice>();
        var left = qty;
        foreach (var warehouseId in warehouses)
        {
            if (left <= 0) break;
            var stock = stocks.FirstOrDefault(s => s.WarehouseID == warehouseId);
            var available = stock is null ? 0 : stock.QuantityOnHand - stock.QuantityReserved;
            if (available <= 0) continue;
            var take = Math.Min(left, available);
            plan.Add(new WarehouseReserveSlice(warehouseId, take));
            left -= take;
        }
        if (left > 0) return null;

        foreach (var slice in plan)
        {
            var stock = stocks.First(s => s.WarehouseID == slice.WarehouseId);
            stock.QuantityReserved += slice.Quantity;
        }
        await _context.SaveChangesAsync(ct);
        return plan;
    }

    public async Task<bool> ReleaseOrderHoldsAsync(int orderId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var rows = await _context.OrderWarehouseReservations
            .Where(r => r.OrderID == orderId)
            .ToListAsync(ct);
        if (rows.Count == 0) return false;

        foreach (var row in rows)
        {
            var stock = await _context.WarehouseStocks
                .FirstOrDefaultAsync(s => s.WarehouseID == row.WarehouseID && s.ProductVariantID == row.ProductVariantID, ct);
            if (stock is not null)
                stock.QuantityReserved = Math.Max(0, stock.QuantityReserved - row.Quantity);
        }

        _context.OrderWarehouseReservations.RemoveRange(rows);
        await _context.SaveChangesAsync(ct);
        return true;
    }
}
