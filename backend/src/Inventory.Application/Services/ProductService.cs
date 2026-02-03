using Inventory.Application.DTOs.Product;
using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;

namespace Inventory.Application.Services
{
    public class ProductService : IProductService
    {
        private static readonly List<Product> _products = new();

        public ProductResponseDto Create(CreateProductDto dto)
        {
            var product = new Product(dto.Name, dto.Sku);
            _products.Add(product);

            return Map(product);
        }

        public IEnumerable<ProductResponseDto> GetAll()
        {
            return _products.Select(Map);
        }

        public ProductResponseDto? GetById(Guid id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return product is null ? null : Map(product);
        }

        private static ProductResponseDto Map(Product product)
        {
            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Sku = product.Sku,
                IsActive = product.IsActive
            };
        }
    }
}