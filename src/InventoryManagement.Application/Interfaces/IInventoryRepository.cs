using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Interfaces
{
    public interface IInventoryRepository
    {
        Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken = default);
        Task<Product?> GetProductByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Product>> GetProductsAsync(
            string? filter = null,
            bool activeOnly = true,
            CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Product>> GetLowStockProductsAsync(
            CancellationToken cancellationToken = default);
        Task AddProductAsync(Product product, CancellationToken cancellationToken = default);
        Task AddMovementAsync(InventoryMovement movement, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<InventoryMovement>> GetMovementsByProductAsync(
            int productId,
            CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
