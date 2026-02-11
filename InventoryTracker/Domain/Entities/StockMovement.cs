using InventoryTracker.Domain.Enums;

namespace InventoryTracker.Domain.Entities
{
    public class StockMovement
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int? FromWarehouseId { get; set; }

        public int? ToWarehouseId { get; set; }

        public int Quantity { get; set; }

        public StockMovementType MovementType { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; } = null!;

        public Warehouse? FromWarehouse { get; set; }
        public Warehouse? ToWarehouse { get; set; }
    }
}