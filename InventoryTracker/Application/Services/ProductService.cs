using InventoryTracker.Application.DTO;
using InventoryTracker.Application.Interfaces;
using InventoryTracker.Domain.Entities;

namespace InventoryTracker.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task CreateAsync(ProductDto dto, int vendorUserId)
        {
            var product = new Product
            {
                SKU = dto.SKU,
                Name = dto.Name,
                Category = dto.Category,
                Price = dto.Price,
                ReorderLevel = dto.ReorderLevel,
                VendorUserId = vendorUserId
            };

            await _repository.AddAsync(product);
            await _repository.SaveChangesAsync();
        }

        public async Task<List<ProductResponseDto>> GetMyProductsAsync(int vendorUserId)
        {
            var products = await _repository.GetByVendorAsync(vendorUserId);
            return MapToResponseDtos(products);
        }

        public async Task<List<ProductResponseDto>> GetAllAsync()
        {
            var products = await _repository.GetAllAsync();
            return MapToResponseDtos(products);
        }

        private List<ProductResponseDto> MapToResponseDtos(List<Product> products)
        {
            return products.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                SKU = p.SKU,
                Name = p.Name,
                Category = p.Category,
                Price = p.Price,
                ReorderLevel = p.ReorderLevel,
                VendorUserId = p.VendorUserId,
                Inventories = p.Inventories.Select(i => new InventoryStockDto
                {
                    WarehouseId = i.WarehouseId,
                    WarehouseName = i.Warehouse.Name,
                    Quantity = i.Quantity,
                    IsOutOfStock = i.Quantity == 0,
                    IsLowStock = i.Quantity > 0 && i.Quantity <= p.ReorderLevel
                }).ToList()
            }).ToList();
        }

        public async Task UpdatePriceAsync(int productId, decimal newPrice, int vendorUserId)
        {
            var product = await _repository.GetByIdAsync(productId);
            
            if (product == null)
                throw new Exception("Product not found");

            if (product.VendorUserId != vendorUserId)
                throw new Exception("Unauthorized to update this product");

            product.Price = newPrice;
            await _repository.UpdateAsync(product);
            await _repository.SaveChangesAsync();
        }
    }
}