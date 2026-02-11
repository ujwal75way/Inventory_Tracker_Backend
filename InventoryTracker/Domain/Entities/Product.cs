namespace InventoryTracker.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }

        public string SKU { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int ReorderLevel { get; set; }

        public int VendorUserId { get; set; }
        public User VendorUser { get; set; } = null!;

        public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    }
}