namespace Inventory.Application.DTOs.Movement
{
    public class CreateMovementDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public string Type { get; set; } = string.Empty; // ENTRY | EXIT
    }
}