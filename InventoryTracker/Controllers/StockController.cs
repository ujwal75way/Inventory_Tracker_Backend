using InventoryTracker.Application.DTO;
using InventoryTracker.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "WarehouseManager")]
    public class StockController : ControllerBase
    {
        private readonly IStockService _service;

        public StockController(IStockService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> ProcessStock(StockRequestDto dto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("userId")!.Value);

                await _service.ProcessStockAsync(dto, userId);

                return Ok(new { message = "Stock updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        
        

    }
}