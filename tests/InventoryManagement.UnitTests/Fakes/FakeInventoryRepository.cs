using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.UnitTests.Fakes;

public class FakeInventoryRepository: IInventoryRepository
{
    public List<Product> Products { get; } = new();
    public List<InventoryMovement> Movements { get; } = new();
    public int SaveChangesCalls { get; private set; }

    public Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken = default)
    {
        var normalizado = sku.Trim().ToUpperInvariant();
        return Task.FromResult(Products.Any(p => p.Sku == normalizado));
    }

    public Task<Product?> GetProductByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Products.FirstOrDefault(p => p.Id == id));
    }

    public Task<IReadOnlyList<Product>> GetProductsAsync(
        string? filter = null,
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        var query = Products.AsEnumerable();

        if (activeOnly)
            query = query.Where(p => p.Active);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var texto = filter.Trim().ToUpperInvariant();
            query = query.Where(p =>
                p.Name.ToUpperInvariant().Contains(texto) ||
                p.Sku.ToUpperInvariant().Contains(texto));
        }

        IReadOnlyList<Product> result = query.OrderBy(p => p.Name).ToList();
        return Task.FromResult(result);
    }

    public Task<IReadOnlyList<Product>> GetLowStockProductsAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Product> result = Products
            .Where(p => p.Active && p.CurrentStock <= p.MinimumStock)
            .OrderBy(p => p.CurrentStock)
            .ToList();

        return Task.FromResult(result);
    }

    public Task AddProductAsync(Product product, CancellationToken cancellationToken = default)
    {
        if (product.Id == 0)
        {
            var nextId = Products.Count == 0 ? 1 : Products.Max(p => p.Id) + 1;
            typeof(Product).GetProperty(nameof(Product.Id))?.SetValue(product, nextId);
        }

        Products.Add(product);
        return Task.CompletedTask;
    }

    public Task AddMovementAsync(InventoryMovement movement, CancellationToken cancellationToken = default)
    {
        if (movement.Id == 0)
        {
            var nextId = Movements.Count == 0 ? 1 : Movements.Max(m => m.Id) + 1;
            typeof(InventoryMovement).GetProperty(nameof(InventoryMovement.Id))?.SetValue(movement, nextId);
        }

        Movements.Add(movement);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<InventoryMovement>> GetMovementsByProductAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InventoryMovement> result = Movements
            .Where(m => m.ProductId == productId)
            .OrderByDescending(m => m.UtcDate)
            .ToList();

        return Task.FromResult(result);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveChangesCalls++;
        return Task.CompletedTask;
    }
}