namespace InventoryTracker.Application.DTO
{
    public class InventoryCategorySummaryDto
    {
        public string Category { get; set; } = string.Empty;
        public int TotalProducts { get; set; }
        public int TotalQuantity { get; set; }
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }
    }
}