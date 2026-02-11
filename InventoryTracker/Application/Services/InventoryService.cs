using InventoryTracker.Application.DTO;
using InventoryTracker.Application.DTOs;
using InventoryTracker.Application.Interfaces;

namespace InventoryTracker.Application.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _repository;

        public InventoryService(IInventoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<InventoryViewDto>> GetAllAsync(
            string? search = null,
            bool? lowStock = null,
            bool? outOfStock = null,
            int page = 1,
            int pageSize = 10)
        {
            var inventories = await _repository.GetAllWithDetailsAsync();

            var result = inventories.Select(data => new InventoryViewDto
            {
                ProductId = data.ProductId,
                ProductName = data.Product.Name,
                SKU = data.Product.SKU,
                Category = data.Product.Category,
                WarehouseId = data.WarehouseId,
                WarehouseName = data.Warehouse.Name,
                Quantity = data.Quantity,
                ReorderLevel = data.Product.ReorderLevel,
                IsOutOfStock = data.Quantity == 0,
                IsLowStock = data.Quantity > 0 && data.Quantity <= data.Product.ReorderLevel
            }).ToList();


            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLower();
                result = result.Where(data => data.SKU.ToLower().Contains(search) || data.Category.ToLower().Contains(search) 
                    || data.ProductName.ToLower().Contains((search))).ToList();
                
            }


            if (lowStock == true)
            {
                result = result.Where(data => data.IsLowStock).ToList();
                
            }


            if (outOfStock == true)
            {
                
                result = result.Where(data => data.IsOutOfStock).ToList();
            }


            result = result
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            
            return result;
        }


        public async Task<List<InventoryCategorySummaryDto>> GetCategorySummaryAsync()
        {
            var inventories = await _repository.GetAllWithDetailsAsync();

            var result = inventories
                .GroupBy(val => val.Product.Category)
                .Select(group => new InventoryCategorySummaryDto
                {
                    Category = group.Key,
                    TotalProducts = group.Select(val => val.ProductId).Distinct().Count(),
                    TotalQuantity = group.Sum(val => val.Quantity),
                    LowStockCount = group.Count(val => val.Quantity > 0 && val.Quantity <= val.Product.ReorderLevel),
                    OutOfStockCount = group.Count(val => val.Quantity == 0)
                })
                .ToList();

            return result;
        }
        
        
        public async Task<List<InventoryVendorSummaryDto>> GetVendorSummaryAsync()
        {
            var inventories = await _repository.GetAllWithDetailsAsync();

            var result = inventories
                .GroupBy(i => new
                {
                    i.Product.VendorUserId,
                    VendorName = i.Product.VendorUser.Name
                })
                .Select(group => new InventoryVendorSummaryDto
                {
                    VendorId = group.Key.VendorUserId,
                    VendorName = group.Key.VendorName,
                    TotalProducts = group.Select(x => x.ProductId).Distinct().Count(),
                    TotalQuantity = group.Sum(x => x.Quantity),
                    LowStockCount = group.Count(x =>
                        x.Quantity > 0 &&
                        x.Quantity <= x.Product.ReorderLevel),
                    OutOfStockCount = group.Count(x => x.Quantity == 0)
                })
                .ToList();

            return result;
        }
        
        
        public async Task<List<LowStockDto>> GetLowStockAsync()
        {
            var inventories = await _repository.GetAllWithDetailsAsync();

            var result = inventories
                .Where(i => i.Quantity > 0 && i.Quantity <= i.Product.ReorderLevel)
                .Select(i => new LowStockDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    SKU = i.Product.SKU,
                    WarehouseName = i.Warehouse.Name,
                    CurrentQuantity = i.Quantity,
                    ReorderLevel = i.Product.ReorderLevel
                })
                .ToList();

            return result;
        }

        public async Task<List<StockBalanceDto>> GetStockBalanceAsync()
        {
            var inventories = await _repository.GetAllWithDetailsAsync();

            var result = inventories.Select(i => new StockBalanceDto
            {
                ProductId = i.ProductId,
                ProductName = i.Product.Name,
                SKU = i.Product.SKU,
                WarehouseId = i.WarehouseId,
                WarehouseName = i.Warehouse.Name,
                AvailableQuantity = i.Quantity
            }).ToList();

            return result;
        }


    }
}