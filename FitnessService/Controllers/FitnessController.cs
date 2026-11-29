using System.Globalization;
using FitnessService.Data;
using FitnessService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace FitnessService.Controllers;

/// <summary>
/// Web service the TAJ registration site calls before allowing a renewal.
///   GET /api/fitness/status?chassis=JTDBR32E720045671
/// </summary>
[ApiController]
[Route("api/fitness")]
public class FitnessController : ControllerBase
{
    private readonly IFitnessRepository _repository;
    private readonly ILogger<FitnessController> _logger;

    public FitnessController(IFitnessRepository repository, ILogger<FitnessController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    [HttpGet("status")]
    public async Task<ActionResult<FitnessStatusResponse>> GetStatus([FromQuery] string? chassis)
    {
        // Clean the input: " jtdbr32e... " -> "JTDBR32E..."
        string? cleanChassis = string.IsNullOrWhiteSpace(chassis) ? null : chassis.Trim().ToUpperInvariant();

        // 400 - the caller must send a chassis number
        if (cleanChassis is null)
        {
            return BadRequest(new FitnessStatusResponse
            {
                Found = false,
                Message = "Provide a chassis number."
            });
        }

        CertificateRecord? certificate;
        try
        {
            certificate = await _repository.GetLatestCertificateAsync(cleanChassis);
        }
        catch (SqlException ex)
        {
            // 503 - database is down or not set up; the TAJ site should block the renewal
            _logger.LogError(ex, "Fitness database error");
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new FitnessStatusResponse
            {
                Found = false,
                Message = "The fitness service could not reach its database. Please try again later."
            });
        }

        // 404 - no fitness record for this vehicle
        if (certificate is null)
        {
            return NotFound(new FitnessStatusResponse
            {
                Found = false,
                ChassisNumber = cleanChassis,
                Message = "No fitness record was found for this vehicle."
            });
        }

        // 200 - found. Assumption: fitness is "up to date" if it expires today or later.
        var today = DateOnly.FromDateTime(DateTime.Today);
        bool isValid = certificate.ExpiryDate >= today;
        string expiryText = certificate.ExpiryDate.ToString("d MMM yyyy", CultureInfo.InvariantCulture);   // e.g. 15 Apr 2027

        return Ok(new FitnessStatusResponse
        {
            Found = true,
            ChassisNumber = certificate.ChassisNumber,
            CertificateNumber = certificate.CertificateNumber,
            InspectionStation = certificate.StationName,
            ExpiryDate = certificate.ExpiryDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            IsValid = isValid,
            Message = isValid
                ? $"Fitness is valid until {expiryText}."
                : $"Fitness expired on {expiryText}."
        });
    }
}
