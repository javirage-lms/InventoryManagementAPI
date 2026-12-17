using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Application.DTOs;

    public record RegisterMovementRequest(
        int ProductId,
        MovementType Type,
        int Quantity,
        string? Reason = null
    );

    public record InventoryMovementResponse(
        int Id,
        int ProductId,
        string ProductSku,
        string ProductName,
        MovementType Type,
        int Quantity,
        int ResultingStock,
        bool LowStockAlert,
        DateTime UtcDate,
        string? Reason
    );
