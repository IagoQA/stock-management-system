using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;

namespace Inventory.Application.Services
{
    public class StockService : IStockService
    {
        public int CalculateStock(Guid productId, IEnumerable<StockMovement> movements)
        {
            var entries = movements
                .Where(m => m.ProductId == productId && m.Type == MovementType.Entry)
                .Sum(m => m.Quantity);

            var exits = movements
                .Where(m => m.ProductId == productId && m.Type == MovementType.Exit)
                .Sum(m => m.Quantity);

            return entries - exits;
        }

        public void ValidateExit(Guid productId, int quantity, IEnumerable<StockMovement> movements)
        {
            var currentStock = CalculateStock(productId, movements);

            if (quantity > currentStock)
                throw new InvalidOperationException("Insufficient stock");
        }
    }
}