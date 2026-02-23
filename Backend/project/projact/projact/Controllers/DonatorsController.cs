using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using projact.BLL;
using projact.models.DTO;
using projact.models; // ���� ��� ���� ���� ���� Donator

[ApiController]
[Route("api/[controller]")]
public class DonatorsController : ControllerBase
{
    private readonly IDonatorService _service;
    private readonly ILogger<DonatorsController> _logger;

    public DonatorsController(IDonatorService service, ILogger<DonatorsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            _logger.LogInformation("Fetching all donators");
            var donators = await _service.GetAllDonatorAsync();
            _logger.LogInformation("Retrieved {DonatorCount} donators", donators.Count());
            return Ok(donators);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching all donators");
            throw;
        }
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] DonatorDto dto)
    {
        try
        {
            _logger.LogInformation("Adding new donator: {DonatorName}, Email: {Email}", dto.Name, dto.Email);
            await _service.AddDonatorAsync(dto);
            _logger.LogInformation("Donator added successfully: {DonatorName}", dto.Name);
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding donator: {DonatorName}", dto.Name);
            return StatusCode(500, ex.Message);
        }
    }

    // ���� 47 ������� ����� ��� - ������ ����� string email
    [AllowAnonymous]
    [HttpDelete("{email}")] // ��� ����� ������� ������� ��-URL ��� ����
    public async Task<IActionResult> Delete(string email) // ��� ��� string
    {
        try
        {
            _logger.LogInformation("Attempting to delete donator with email: {Email}", email);
            // ��� �-email ��� string, ���� �-Service ���� ���� string
            await _service.RemoveDonatorAsync(email);
            _logger.LogInformation("Donator deleted successfully: {Email}", email);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting donator with email: {Email}", email);
            return StatusCode(500, ex.Message);
        }
    }

    [AllowAnonymous]
    [HttpPut("{email}")]
    public async Task<IActionResult> Update(string email, [FromBody] DonatorDto dto)
    {
        try
        {
            _logger.LogInformation("Updating donator with email: {Email}, New Name: {NewName}", email, dto.Name);
            await _service.UpdateDonatorAsync(email, dto);
            _logger.LogInformation("Donator updated successfully: {Email}", email);
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating donator with email: {Email}", email);
            return StatusCode(500, ex.Message);
        }
    }
}