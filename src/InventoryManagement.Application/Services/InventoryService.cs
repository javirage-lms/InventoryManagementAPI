using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Domain.Exceptions;

namespace InventoryManagement.Application.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _repository;

        public InventoryService(IInventoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProductResponse> CreateProductAsync(
            CreateProductRequest request,
            CancellationToken cancellationToken = default)
        {
            var normalizedSku = request.Sku.Trim().ToUpperInvariant();

            if (await _repository.SkuExistsAsync(normalizedSku, cancellationToken))
                throw new DomainException($"Product with SKU '{normalizedSku}' already exists.");

            var product = new Product(
                sku: normalizedSku,
                name: request.Name,
                unitPrice: request.Price,
                currentStock: request.InitialStock,
                minimumStock: request.MinimumStock,
                description: request.Description);

            await _repository.AddProductAsync(product, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return MapProduct(product);
        }

        public async Task<ProductResponse?> GetProductByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var product = await _repository.GetProductByIdAsync(id, cancellationToken);
            return product is null ? null : MapProduct(product);
        }

        public async Task<IReadOnlyList<ProductResponse>> ListProductsAsync(
            string? searchText = null,
            bool activeOnly = true,
            CancellationToken cancellationToken = default)
        {
            var productos = await _repository.GetProductsAsync(searchText, activeOnly, cancellationToken);
            return productos.Select(MapProduct).ToList();
        }

        public async Task<IReadOnlyList<ProductResponse>> ListLowStockProductsAsync(
            CancellationToken cancellationToken = default)
        {
            var productos = await _repository.GetLowStockProductsAsync(cancellationToken);
            return productos.Select(MapProduct).ToList();
        }

        public async Task<ProductResponse> UpdateProductAsync(
            int id,
            UpdateProductRequest request,
            CancellationToken cancellationToken = default)
        {
            var product = await _repository.GetProductByIdAsync(id, cancellationToken)
                ?? throw new DomainException($"Product with ID {id} not found.");

            product.UpdateDetails(
                name: request.Name,
                unitPrice: request.Price,
                minimumStock: request.MinimumStock,
                description: request.Description);

            await _repository.SaveChangesAsync(cancellationToken);

            return MapProduct(product);
        }

        public async Task<InventoryMovementResponse> RegisterMovementAsync(
            RegisterMovementRequest request,
            CancellationToken cancellationToken = default)
        {
            var product = await _repository.GetProductByIdAsync(request.ProductId, cancellationToken)
                ?? throw new DomainException($"Product with ID {request.ProductId} not found.");

            InventoryMovement movement = request.Type switch
            {
                MovementType.Entry => product.EntryRegistration(request.Quantity, request.Reason),
                MovementType.Exit => product.ExitRegistration(request.Quantity, request.Reason),
                _ => throw new DomainException("El tipo de movimiento especificado no es válido.")
            };

            await _repository.AddMovementAsync(movement, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return MapMovement(movement, product);
        }

        public async Task<IReadOnlyList<InventoryMovementResponse>> GetMovementHistoryAsync(
            int productId,
            CancellationToken cancellationToken = default)
        {
            var product = await _repository.GetProductByIdAsync(productId, cancellationToken)
                ?? throw new DomainException($"Product with ID {productId} not found.");

            var movimientos = await _repository.GetMovementsByProductAsync(productId, cancellationToken);
            return movimientos.Select(m => MapMovement(m, product)).ToList();
        }

        private static ProductResponse MapProduct(Product p) => new(
            Id: p.Id,
            Sku: p.Sku,
            Name: p.Name,
            Description: p.Description,
            Price: p.UnitPrice,
            CurrentStock: p.CurrentStock,
            MinimumStock: p.MinimumStock,
            HasLowStock: p.HasLowStock,
            Active: p.Active,
            CreationDate: p.CreationDate
        );

        private static InventoryMovementResponse MapMovement(InventoryMovement m, Product p) => new(
            Id: m.Id,
            ProductId: p.Id,
            ProductSku: p.Sku,
            ProductName: p.Name,
            Type: m.Type,
            Quantity: m.Quantity,
            ResultingStock: m.ResultantStock,
            LowStockAlert: p.HasLowStock,
            UtcDate: m.UtcDate,
            Reason: m.Reason
        );
    }
}
