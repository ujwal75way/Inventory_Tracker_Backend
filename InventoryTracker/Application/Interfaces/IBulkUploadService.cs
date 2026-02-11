using InventoryTracker.Application.DTO;
using InventoryTracker.Application.DTOs;

namespace InventoryTracker.Application.Interfaces
{
    public interface IBulkUploadService
    {
        Task<BulkUploadResultDto> ProcessExcelAsync(IFormFile file, int userId);
        byte[] GenerateSampleFile();
    }
}