namespace InventoryTracker.Application.DTO
{
    public class InventoryViewDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        
        public string SKU { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;

        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        

        public int Quantity { get; set; }
        public int ReorderLevel { get; set; }
        public bool IsLowStock { get; set; }
        
        public bool IsOutOfStock { get; set; }

    }
}