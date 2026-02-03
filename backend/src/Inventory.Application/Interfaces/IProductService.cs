using Inventory.Application.DTOs.Product;

namespace Inventory.Application.Interfaces
{
    public interface IProductService
    {
        ProductResponseDto Create(CreateProductDto dto);
        IEnumerable<ProductResponseDto> GetAll();
        ProductResponseDto? GetById(Guid id);
    }
}