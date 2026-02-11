namespace InventoryTracker.Application.DTO
{
    public class LowStockDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;

        public string WarehouseName { get; set; } = string.Empty;

        public int CurrentQuantity { get; set; }
        public int ReorderLevel { get; set; }
    }
}