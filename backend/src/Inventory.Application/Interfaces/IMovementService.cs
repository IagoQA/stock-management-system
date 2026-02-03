using Inventory.Application.DTOs.Movement;

namespace Inventory.Application.Interfaces
{
    public interface IMovementService
    {
        void Create(CreateMovementDto dto);
        IEnumerable<object> GetByProduct(Guid productId);
    }
}