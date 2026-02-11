using InventoryTracker.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "WarehouseManager")]
    public class BulkUploadController : ControllerBase
    {
        private readonly IBulkUploadService _service;

        public BulkUploadController(IBulkUploadService service)
        {
            _service = service;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("userId")!.Value);

                var result = await _service.ProcessExcelAsync(file, userId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("sample")]
        public IActionResult GetSample()
        {
            try
            {
                var fileBytes = _service.GenerateSampleFile();
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Inventory_Sample.xlsx");
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}