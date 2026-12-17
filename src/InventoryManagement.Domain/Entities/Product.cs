using InventoryManagement.Domain.Exceptions;

namespace InventoryManagement.Domain.Entities
{
    public class Product
    {
        public int Id { get; private set; }
        public string Sku { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public decimal UnitPrice { get; private set; }
        public int CurrentStock { get; private set; }
        public int MinimumStock { get; private set; }
        public bool Active { get; private set; } = true;
        public DateTime CreationDate { get; private set; } = DateTime.UtcNow;

        private readonly List<InventoryMovement> _movements = new();
        public IReadOnlyCollection<InventoryMovement> Movements => _movements.AsReadOnly();

        protected Product() { }

        public Product(
            string sku,
            string name,
            decimal unitPrice,
            int currentStock,
            int minimumStock,
            string? description = null)
        {
            if (string.IsNullOrWhiteSpace(sku))
                throw new DomainException("Product SKY is mandatory.");

            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Product name is mandatory.");

            if (unitPrice < 0)
                throw new DomainException("Unit price cannot be negative.");

            if (currentStock < 0)
                throw new DomainException("Initial stock cannot be negative.");

            if (minimumStock < 0)
                throw new DomainException("Minimum stock cannot be negative.");

            Sku = sku.Trim().ToUpperInvariant();
            Name = name.Trim();
            Description = description?.Trim();
            UnitPrice = unitPrice;
            CurrentStock = currentStock;
            MinimumStock = minimumStock;
            Active = true;
        }

        public bool HasLowStock => Active && CurrentStock <= MinimumStock;

        public void UpdateDetails(string name, decimal unitPrice, int minimumStock, string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Product name is mandatory.");

            if (unitPrice < 0)
                throw new DomainException("Unit price cannot be negative.");

            if (minimumStock < 0)
                throw new DomainException("Minimum stock cannot be negative.");

            Name = name.Trim();
            UnitPrice = unitPrice;
            MinimumStock = minimumStock;
            Description = description?.Trim();
        }

        public InventoryMovement EntryRegistration(int quantity, string? reason = null)
        {
            if (!Active)
                throw new DomainException("Is not possible to register movements in an inactive product.");

            if (quantity <= 0)
                throw new DomainException("The entry quantity must be greater than zero.");

            CurrentStock += quantity;

            var movement = new InventoryMovement(
                productId: Id,
                product: this,
                type: Enums.MovementType.Entry,
                quantity: quantity,
                reason: reason);

            _movements.Add(movement);
            return movement;
        }

        public InventoryMovement ExitRegistration(int quantity, string? reason = null)
        {
            if (!Active)
                throw new DomainException("Is not possible to register movements in an inactive product.");

            if (quantity <= 0)
                throw new DomainException("The exit quantity must be greater than zero.");

            if (CurrentStock < quantity)
                throw new DomainException(
                    $"Not enough '{Name}'. Available: {CurrentStock}, requested: {quantity}.");

            CurrentStock -= quantity;

            var movement = new InventoryMovement(
                productId: Id,
                product: this,
                type: Enums.MovementType.Exit,
                quantity: quantity,
                reason: reason);

            _movements.Add(movement);
            return movement;
        }

        public void Deactivate() => Active = false;
    }
}
