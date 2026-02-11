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

        public async Task<List<Product>> GetMyProductsAsync(int vendorUserId)
        {
            return await _repository.GetByVendorAsync(vendorUserId);
        }
    }
}