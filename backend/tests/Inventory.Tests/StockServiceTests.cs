using Inventory.Application.Services;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using FluentAssertions;

namespace Inventory.Tests
{
    public class StockServiceTests
    {
        private readonly StockService _service = new();

        [Fact]
        public void Should_calculate_stock_correctly()
        {
            var productId = Guid.NewGuid();

            var movements = new List<StockMovement>
            {
                new(productId, MovementType.Entry, 10),
                new(productId, MovementType.Exit, 3)
            };

            var stock = _service.CalculateStock(productId, movements);

            stock.Should().Be(7);
        }

        [Fact]
        public void Should_throw_when_exit_is_greater_than_stock()
        {
            var productId = Guid.NewGuid();

            var movements = new List<StockMovement>
            {
                new(productId, MovementType.Entry, 5)
            };

            Action act = () =>
                _service.ValidateExit(productId, 10, movements);

            act.Should().Throw<InvalidOperationException>();
        }
    }
}