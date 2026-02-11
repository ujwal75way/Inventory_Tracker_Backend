namespace InventoryTracker.Application.DTOs
{
    public class InventoryVendorSummaryDto
    {
        public int VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;

        public int TotalProducts { get; set; }
        public int TotalQuantity { get; set; }

        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }
    }
}