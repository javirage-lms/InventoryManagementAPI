namespace InventoryManagement.Application.DTOs
{
    public record CreateProductRequest(
    string Sku,
    string Name,
    decimal Price,
    int InitialStock,
    int MinimumStock,
    string? Description = null
);

    public record UpdateProductRequest(
        string Name,
        decimal Price,
        int MinimumStock,
        string? Description = null
    );

    public record ProductResponse(
        int Id,
        string Sku,
        string Name,
        string? Description,
        decimal Price,
        int CurrentStock,
        int MinimumStock,
        bool HasLowStock,
        bool Active,
        DateTime CreationDate
    );
}
