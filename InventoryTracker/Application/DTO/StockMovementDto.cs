namespace InventoryTracker.Application.DTO
{
    public class StockMovementDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public int? TargetWarehouseId { get; set; }
        public string? TargetWarehouseName { get; set; }
        public int Quantity { get; set; }
        public string MovementType { get; set; } = string.Empty; 
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }
}
