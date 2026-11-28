using InsuranceService.Models;

namespace InsuranceService.Data;

/// <summary>Data access for insurance policies (kept separate from the controller).</summary>
public interface IInsuranceRepository
{
    /// <summary>
    /// Finds the vehicle by plate and/or chassis and returns its latest policy,
    /// or null if the vehicle has no insurance record.
    /// </summary>
    Task<PolicyRecord?> GetLatestPolicyAsync(string? plate, string? chassis);
}
