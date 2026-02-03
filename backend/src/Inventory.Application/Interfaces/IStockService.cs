using Inventory.Domain.Entities;

namespace Inventory.Application.Interfaces
{
    public interface IStockService
    {
        int CalculateStock(Guid productId, IEnumerable<StockMovement> movements);
        void ValidateExit(Guid productId, int quantity, IEnumerable<StockMovement> movements);
    }
}
