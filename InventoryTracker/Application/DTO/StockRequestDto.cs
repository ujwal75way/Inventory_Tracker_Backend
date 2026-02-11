using InventoryTracker.Domain.Enums;

namespace InventoryTracker.Application.DTO
{
    public class StockRequestDto
    {
        public int ProductId { get; set; }
        public int WarehouseId { get; set; }
        public int? TargetWarehouseId { get; set; }
        public int Quantity { get; set; }
        public StockMovementType MovementType { get; set; }
    }
}