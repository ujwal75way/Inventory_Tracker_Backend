using InventoryTracker.Application.DTO;
using InventoryTracker.Domain.Entities;

namespace InventoryTracker.Application.Interfaces
{
    public interface IProductService
    {
        Task CreateAsync(ProductDto dto, int vendorUserId);
        Task<List<ProductResponseDto>> GetMyProductsAsync(int vendorUserId);
        Task<List<ProductResponseDto>> GetAllAsync();
        Task UpdatePriceAsync(int productId, decimal newPrice, int vendorUserId);
    }
}