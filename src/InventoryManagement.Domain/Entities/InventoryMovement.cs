using InventoryManagement.Domain.Exceptions;

namespace InventoryManagement.Domain.Entities
{
    public class InventoryMovement
    {
        public int Id { get; private set; }
        public int ProductId { get; private set; }
        public Product Product { get; private set; } = null!;
        public Enums.MovementType Type { get; private set; }
        public int Quantity { get; private set; }
        public int ResultantStock { get; private set; }
        public DateTime UtcDate { get; private set; }
        public string? Reason { get; private set; }

        // Constructor protegido para Entity Framework Core
        protected InventoryMovement() { }

        internal InventoryMovement(
            int productId,
            Product product,
            Enums.MovementType type,
            int quantity,
            string? reason = null)
        {
            if (quantity <= 0)
                throw new DomainException("The quantity of the movement must be greater than zero.");

            ProductId = productId;
            Product = product ?? throw new ArgumentNullException(nameof(product));
            Type = type;
            Quantity = quantity;
            ResultantStock = product.CurrentStock;
            UtcDate = DateTime.UtcNow;
            Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        }
    }
}
