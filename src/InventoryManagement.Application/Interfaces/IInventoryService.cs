using InventoryManagement.Application.DTOs;

namespace InventoryManagement.Application.Interfaces
{
    public interface IInventoryService
    {
        Task<ProductResponse> CreateProductAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default);

        Task<ProductResponse?> GetProductByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ProductResponse>> ListProductsAsync(
            string? filterText = null,
            bool activeOnly = true,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ProductResponse>> ListLowStockProductsAsync(
            CancellationToken cancellationToken = default);

        Task<ProductResponse> UpdateProductAsync(
            int id,
            UpdateProductRequest request,
            CancellationToken cancellationToken = default);

        Task<InventoryMovementResponse> RegisterMovementAsync(
            RegisterMovementRequest request,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<InventoryMovementResponse>> GetMovementHistoryAsync(
            int productId,
            CancellationToken cancellationToken = default);
    }
}
