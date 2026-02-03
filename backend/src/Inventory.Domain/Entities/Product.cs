using Inventory.Domain.Exceptions;

namespace Inventory.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
        public string Sku { get; private set; } = null!;
        public bool IsActive { get; private set; }

        protected Product() { }

        public Product(string name, string sku)
        {
            Id = Guid.NewGuid();
            Name = name;
            Sku = sku;
            IsActive = true;

            Validate();
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new DomainException("Product name is required");

            if (string.IsNullOrWhiteSpace(Sku))
                throw new DomainException("Product SKU is required");
        }
    }
}