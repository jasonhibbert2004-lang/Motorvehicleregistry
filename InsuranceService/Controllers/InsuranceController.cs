using InsuranceService.Data;
using InsuranceService.Models;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace InsuranceService.Controllers;

/// <summary>
/// Web service the TAJ registration site calls before allowing a renewal.
///   GET /api/insurance/status?plate=1234AB
///   GET /api/insurance/status?chassis=JTDBR32E720045671
/// </summary>
[ApiController]
[Route("api/insurance")]
public class InsuranceController : ControllerBase
{
    private readonly IInsuranceRepository _repository;
    private readonly ILogger<InsuranceController> _logger;

    public InsuranceController(IInsuranceRepository repository, ILogger<InsuranceController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    [HttpGet("status")]
    public async Task<ActionResult<InsuranceStatusResponse>> GetStatus([FromQuery] string? plate, [FromQuery] string? chassis)
    {
        // Clean the input: "1234 ab" -> "1234AB", " jtdbr32e... " -> "JTDBR32E..."
        string? cleanPlate = Clean(plate, removeSpaces: true);
        string? cleanChassis = Clean(chassis, removeSpaces: false);

        // 400 - the caller must send at least one of the two
        if (cleanPlate is null && cleanChassis is null)
        {
            return BadRequest(new InsuranceStatusResponse
            {
                Found = false,
                Message = "Provide a licence plate number or a chassis number."
            });
        }

        PolicyRecord? policy;
        try
        {
            policy = await _repository.GetLatestPolicyAsync(cleanPlate, cleanChassis);
        }
        catch (SqlException ex)
        {
            // 503 - database is down or not set up; the TAJ site should block the renewal
            _logger.LogError(ex, "Insurance database error");
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new InsuranceStatusResponse
            {
                Found = false,
                Message = "The insurance service could not reach its database. Please try again later."
            });
        }

        // 404 - no insurance record for this vehicle
        if (policy is null)
        {
            return NotFound(new InsuranceStatusResponse
            {
                Found = false,
                PlateNumber = plate?.Trim(),
                ChassisNumber = chassis?.Trim(),
                Message = "No insurance record was found for this vehicle."
            });
        }

        // 200 - found. Assumption: insurance is "up to date" if it expires today or later.
        var today = DateOnly.FromDateTime(DateTime.Today);
        bool isValid = policy.ExpiryDate >= today;
        string expiryText = policy.ExpiryDate.ToString("d MMM yyyy", CultureInfo.InvariantCulture);   // e.g. 30 Jun 2027

        return Ok(new InsuranceStatusResponse
        {
            Found = true,
            PlateNumber = policy.PlateNumber,
            ChassisNumber = policy.ChassisNumber,
            PolicyNumber = policy.PolicyNumber,
            Insurer = policy.InsurerName,
            ExpiryDate = policy.ExpiryDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            IsValid = isValid,
            Message = isValid
                ? $"Insurance is valid until {expiryText}."
                : $"Insurance expired on {expiryText}."
        });
    }

    /// <summary>Trims, upper-cases and (for plates) removes spaces and dashes. Empty -> null.</summary>
    private static string? Clean(string? value, bool removeSpaces)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var result = value.Trim().ToUpperInvariant();
        if (removeSpaces) result = result.Replace(" ", "").Replace("-", "");
        return result;
    }
}
