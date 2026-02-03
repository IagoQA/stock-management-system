using Inventory.Domain.Enums;
using Inventory.Domain.Exceptions;

namespace Inventory.Domain.Entities
{
    public class StockMovement
    {
        public Guid Id { get; private set; }
        public Guid ProductId { get; private set; }
        public MovementType Type { get; private set; }
        public int Quantity { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public string? Note { get; private set; }

        protected StockMovement() { }

        public StockMovement(
            Guid productId,
            MovementType type,
            int quantity,
            string? note = null)
        {
            Id = Guid.NewGuid();
            ProductId = productId;
            Type = type;
            Quantity = quantity;
            CreatedAt = DateTime.UtcNow;
            Note = note;

            Validate();
        }

        private void Validate()
        {
            if (Quantity <= 0)
                throw new DomainException("Quantity must be greater than zero");
        }
    }
}
