using InventoryTracker.Api.Infrastructure.Data;
using InventoryTracker.Domain.Entities;
using InventoryTracker.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using InventoryTracker.Infrastructure.Services;

namespace InventoryTracker.Infrastructure.Data
{
    public static class DataSeeder
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new AppDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<AppDbContext>>()))
            {
                // Look for any users.
                if (context.Users.Any())
                {
                    return;   // DB has been seeded
                }

                // 1. Seed Users
                var manager = new User
                {
                    Name = "Warehouse Manager",
                    Email = "manager@inventory.com",
                    Role = Role.WarehouseManager,
                    PasswordHash = PasswordHasher.Hash("Manager123!")
                };

                var vendor = new User
                {
                    Name = "Tech Supplier Inc.",
                    Email = "vendor@tech.com",
                    Role = Role.Vendor,
                    PasswordHash = PasswordHasher.Hash("Vendor123!")
                };

                context.Users.AddRange(manager, vendor);
                context.SaveChanges();

                // 2. Seed Warehouses
                var mainWarehouse = new Warehouse { Name = "Main Warehouse", Location = "New York, NY" };
                var westWarehouse = new Warehouse { Name = "West Coast Hub", Location = "Los Angeles, CA" };
                
                context.Warehouses.AddRange(mainWarehouse, westWarehouse);
                context.SaveChanges();

                // 3. Seed Products (Linked to Vendor)
                var products = new List<Product>
                {
                    new Product { Name = "Laptop Pro X", SKU = "LAP-001", Price = 1200.00m, ReorderLevel = 10, Category = "Electronics", VendorUserId = vendor.Id },
                    new Product { Name = "Wireless Mouse", SKU = "ACC-002", Price = 25.50m, ReorderLevel = 20, Category = "Accessories", VendorUserId = vendor.Id },
                    new Product { Name = "4K Monitor", SKU = "MON-003", Price = 450.00m, ReorderLevel = 5, Category = "Electronics", VendorUserId = vendor.Id },
                    new Product { Name = "Mechanical Keyboard", SKU = "ACC-004", Price = 85.00m, ReorderLevel = 15, Category = "Accessories", VendorUserId = vendor.Id }
                };

                context.Products.AddRange(products);
                context.SaveChanges();

                var timestamp = DateTime.UtcNow.AddDays(-5);

                foreach (var product in products)
                {
                    // Add stock to Main Warehouse
                    context.Inventories.Add(new Inventory 
                    { 
                        ProductId = product.Id, 
                        WarehouseId = mainWarehouse.Id, 
                        Quantity = 50 
                    });

                    // Record Movement for Main Warehouse
                    context.StockMovements.Add(new StockMovement
                    {
                        ProductId = product.Id,
                        ToWarehouseId = mainWarehouse.Id,
                        Quantity = 50,
                        MovementType = StockMovementType.StockIn,
                        CreatedByUserId = manager.Id,
                        CreatedAt = timestamp
                    });

                    // Add stock to West Warehouse (only for some items)
                    if (product.Price > 100) 
                    {
                        context.Inventories.Add(new Inventory 
                        { 
                            ProductId = product.Id, 
                            WarehouseId = westWarehouse.Id, 
                            Quantity = 20 
                        });

                        // Record Movement for West Warehouse
                        context.StockMovements.Add(new StockMovement
                        {
                            ProductId = product.Id,
                            ToWarehouseId = westWarehouse.Id,
                            Quantity = 20,
                            MovementType = StockMovementType.StockIn,
                            CreatedByUserId = manager.Id,
                            CreatedAt = timestamp
                        });
                    }
                }
                
                context.SaveChanges();
            }
        }
    }
}
