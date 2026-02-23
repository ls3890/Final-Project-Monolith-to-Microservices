using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using projact.models.DTO;
using projact.Services;
using System.Security.Claims;
using System.Threading.Tasks;

namespace projact.Controllers
{
    [ApiController]
    [Route("api/purchases")]
    [Authorize]
    public class PurchasesController : ControllerBase
    {
        private readonly IPurchasesService _service;
        private readonly ILogger<PurchasesController> _logger;

        public PurchasesController(IPurchasesService service, ILogger<PurchasesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Add(PurchasesDto dto)
        {
            try
            {
                int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                _logger.LogInformation("User {UserId} adding item to cart. Gift ID: {GiftId}, Quantity: {Quantity}", 
                    userId, dto.GiftId, dto.Quantity);
                
                await _service.AddToCartAsync(dto, userId);
                
                _logger.LogInformation("Item added to cart successfully for User {UserId}, Gift ID: {GiftId}", 
                    userId, dto.GiftId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding item to cart for User {UserId}", 
                    int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value));
                throw;
            }
        }

        [HttpGet("cart")]
        public async Task<IActionResult> GetCart()
        {
            try
            {
                int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                _logger.LogInformation("User {UserId} retrieving cart", userId);
                
                var cart = await _service.GetMyCartAsync(userId);
                
                _logger.LogInformation("Cart retrieved successfully for User {UserId}. Items count: {ItemCount}", 
                    userId, cart.Count());
                return Ok(cart);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving cart for User {UserId}", 
                    int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value));
                throw;
            }
        }

        [HttpPost("confirm")]
        public async Task<IActionResult> Confirm()
        {
            try
            {
                int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                _logger.LogInformation("User {UserId} confirming order", userId);
                
                await _service.ConfirmOrderAsync(userId);
                
                _logger.LogInformation("Order confirmed successfully for User {UserId}", userId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error confirming order for User {UserId}", 
                    int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value));
                throw;
            }
        }
    }
}
