using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using projact.BLL;
using projact.models;
using projact.models.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class GiftsController : ControllerBase
{
    // Defining the services that the controller uses (dependency injection)
    private readonly IGiftService _giftService;
    private readonly IRaffleService _raffleService;
    private readonly IEmailService _emailService;
    private readonly ILogger<GiftsController> _logger;

    public GiftsController(
        IGiftService giftService,
        IRaffleService raffleService,
        IEmailService emailService,
        ILogger<GiftsController> logger)
    {
        _giftService = giftService;
        _raffleService = raffleService;
        _emailService = emailService;
       
        _logger = logger;
    }

    // Add gift - only manager can
    [Authorize(Roles = "manager")]
    [HttpPost]
    public async Task<IActionResult> Create(GiftDto giftDto)
    {
        try
        {
           
            _logger.LogInformation("Manager is creating new gift: {GiftName}", giftDto.Name);
            await _giftService.Add(giftDto);
            return CreatedAtAction(nameof(GetAll), new { id = giftDto.Name }, giftDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating gift: {GiftName}", giftDto.Name);
            throw;
        }
    }

    // Get all gifts - for any authenticated user
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            _logger.LogInformation("Retrieving all gifts from the system");
            var gifts = await _giftService.GetAllGifts();
            return Ok(gifts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all gifts");
            throw;
        }
    }

    // Search gift by name
    [Authorize]
    [HttpGet("by-name/{name}")]
    public async Task<IActionResult> GetByName(string name)
    {
        try
        {
            _logger.LogInformation("Searching for gifts by name: {GiftName}", name);
            var gifts = await _giftService.GetByName(name);
            if (gifts == null || !gifts.Any()) return NotFound();
            return Ok(gifts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching for gift by name");
            throw;
        }
    }

    // Delete gift - only manager can
    [Authorize(Roles = "manager")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            _logger.LogInformation("Manager attempting to delete gift with ID: {GiftId}", id);

            var allGifts = await _giftService.GetAllGifts();
            var giftDto = allGifts.FirstOrDefault(g => g.Id == id);

            if (giftDto == null) return NotFound();

            // Check if the gift has already been purchased before deleting
            if (giftDto.NumOfCostermes > 0)
            {
                _logger.LogWarning("Attempt to delete a gift that has already been purchased by customers!");
            }

            var giftEntity = new Gift { Id = giftDto.Id, Name = giftDto.Name };
            await _giftService.Remove(giftEntity);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting gift");
            throw;
        }
    }

    // Update gift details - only manager
    [Authorize(Roles = "manager")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, GiftDto dto)
    {
        try
        {
            var giftToUpdate = new Gift
            {
                Id = id,
                Name = dto.Name,
                Price = dto.Price,
                NumOfCostermes = dto.NumOfCostermes,
                DonatorId = dto.DonatorId,
                Category = dto.Category
            };

            await _giftService.updete(giftToUpdate);
            return Ok(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating gift");
            throw;
        }
    }

    // Perform raffle for specific gift
    [Authorize(Roles = "manager")]
    [HttpPost("draw/{id}")]
    public async Task<IActionResult> DrawWinner(int id)
    {
        try
        {
            _logger.LogInformation("Manager started raffle for gift ID: {GiftId}", id);

            // Call service layer to perform raffle
            var result = await _raffleService.RunRaffleAsync(id);

            if (result == null)
            {
                _logger.LogWarning("The raffle failed - no participants or gift not found");
                return BadRequest(new { Message = "Cannot perform raffle: Gift not found or it has no purchasers." });
            }

            // Prepare email for winner
            string subject = "Congratulations! You won a prize in the Chinese sale";
            string message = $@"
        <html>
            <body>
                <h1>Congratulations {result.WinnerName}!</h1>
                <p>We are happy to inform you that you won the raffle for prize: {result.GiftName} (ID: {result.GiftId})!</p>
                <p>A representative will contact you soon to claim your prize.</p>
                <br>
                <p>Sincerely,<br>The Chinese Sale Team</p>
            </body>
        </html>";

            // Try to send email notification
            try
            {
                await _emailService.SendEmailAsync(result.WinnerEmail, subject, message);
                _logger.LogInformation("Winner notification email sent successfully to {WinnerEmail}", result.WinnerEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to winner");
            }

            // Return result with DTO
            return Ok(new
            {
                GiftId = result.GiftId,
                GiftName = result.GiftName,
                WinnerId = result.WinnerId,
                WinnerName = result.WinnerName,
                WinnerEmail = result.WinnerEmail,
                Message = "The raffle completed successfully and a notification was sent to the winner!"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in raffle process");
            throw;
        }
    }
}