using Inventory.Application.DTOs.Movement;
using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;

namespace Inventory.Application.Services
{
    public class MovementService : IMovementService
    {
        private static readonly List<StockMovement> _movements = new();
        private readonly IStockService _stockService;

        public MovementService(IStockService stockService)
        {
            _stockService = stockService;
        }

        public void Create(CreateMovementDto dto)
        {
            var type = dto.Type.ToUpper() == "EXIT"
                ? MovementType.Exit
                : MovementType.Entry;

            if (type == MovementType.Exit)
            {
                _stockService.ValidateExit(dto.ProductId, dto.Quantity, _movements);
            }

            var movement = new StockMovement(dto.ProductId, type, dto.Quantity);
            _movements.Add(movement);
        }

        public IEnumerable<object> GetByProduct(Guid productId)
        {
            return _movements
                .Where(m => m.ProductId == productId)
                .Select(m => new
                {
                    m.Id,
                    m.Type,
                    m.Quantity,
                    m.Date
                });
        }
    }
}
