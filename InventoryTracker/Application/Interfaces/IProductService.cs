using InventoryTracker.Application.DTO;
using InventoryTracker.Domain.Entities;

namespace InventoryTracker.Application.Interfaces
{
    public interface IProductService
    {
        Task CreateAsync(ProductDto dto, int vendorUserId);
        Task<List<Product>> GetMyProductsAsync(int vendorUserId);
    }
}