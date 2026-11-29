using System.Net;
using System.Text.Json;
using TajRegistration.Models;

namespace TajRegistration.Services;

/// <summary>The JSON both services send back (only the fields the TAJ site needs).</summary>
public class ServiceStatusDto
{
    public bool Found { get; set; }
    public bool? IsValid { get; set; }
    public string? ExpiryDate { get; set; }
    public string? Message { get; set; }
}

/// <summary>
/// Shared code for calling a status web service. Turns every possible outcome
/// (valid, expired, not found, service down) into a ServiceCheckResult with a
/// message that can be shown to the user. It never throws.
/// </summary>
public abstract class StatusServiceClient
{
    private readonly HttpClient _http;
    private readonly ILogger _logger;
    private readonly string _serviceName;

    protected StatusServiceClient(HttpClient http, ILogger logger, string serviceName)
    {
        _http = http;
        _logger = logger;
        _serviceName = serviceName;
    }

    protected async Task<ServiceCheckResult> GetStatusAsync(string relativeUrl)
    {
        var unavailable = new ServiceCheckResult
        {
            ServiceName = _serviceName,
            Reachable = false,
            Message = $"The {_serviceName} system is unavailable right now, so the renewal can't be checked. Please try again later."
        };

        try
        {
            using var response = await _http.GetAsync(relativeUrl);

            // 500 / 503: the service is running but its database isn't
            if (response.StatusCode is HttpStatusCode.ServiceUnavailable or HttpStatusCode.InternalServerError)
                return unavailable;

            var dto = await response.Content.ReadFromJsonAsync<ServiceStatusDto>();
            if (dto is null) return unavailable;

            return new ServiceCheckResult
            {
                ServiceName = _serviceName,
                Reachable = true,
                Found = dto.Found,
                IsValid = response.IsSuccessStatusCode && dto.IsValid == true,
                Message = dto.Message ?? (dto.Found ? "" : $"No {_serviceName.ToLowerInvariant()} record was found for this vehicle.")
            };
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or NotSupportedException)
        {
            // Service not running, timed out, or sent something that isn't our JSON
            _logger.LogWarning(ex, "{Service} service call failed", _serviceName);
            return unavailable;
        }
    }
}

/// <summary>Calls the Insurance web service (GET api/insurance/status?plate=...).</summary>
public class InsuranceClient : StatusServiceClient
{
    public InsuranceClient(HttpClient http, ILogger<InsuranceClient> logger) : base(http, logger, "Insurance") { }

    public Task<ServiceCheckResult> CheckByPlateAsync(string plateNumber) =>
        GetStatusAsync($"api/insurance/status?plate={Uri.EscapeDataString(plateNumber)}");
}

/// <summary>Calls the Fitness web service (GET api/fitness/status?chassis=...).</summary>
public class FitnessClient : StatusServiceClient
{
    public FitnessClient(HttpClient http, ILogger<FitnessClient> logger) : base(http, logger, "Fitness") { }

    public Task<ServiceCheckResult> CheckByChassisAsync(string chassisNumber) =>
        GetStatusAsync($"api/fitness/status?chassis={Uri.EscapeDataString(chassisNumber)}");
}
