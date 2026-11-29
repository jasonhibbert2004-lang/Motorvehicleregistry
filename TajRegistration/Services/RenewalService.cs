using TajRegistration.Data;
using TajRegistration.Models;

namespace TajRegistration.Services;

/// <summary>Result of a renewal attempt.</summary>
public class RenewalOutcome
{
    public bool Succeeded { get; init; }
    public DateOnly? NewExpiry { get; init; }
    public List<ServiceCheckResult> Checks { get; init; } = new();
    public string? ErrorMessage { get; init; }
}

/// <summary>
/// The renewal business rules:
///   1. Only 6 or 12 months.
///   2. Insurance (checked by plate) AND fitness (checked by chassis) must both be up to date.
///   3. New expiry = CURRENT EXPIRY DATE + 6 or 12 months (not today + months).
/// </summary>
public class RenewalService
{
    public static readonly int[] AllowedPeriods = { 6, 12 };

    private readonly InsuranceClient _insurance;
    private readonly FitnessClient _fitness;
    private readonly ITajRepository _repository;

    public RenewalService(InsuranceClient insurance, FitnessClient fitness, ITajRepository repository)
    {
        _insurance = insurance;
        _fitness = fitness;
        _repository = repository;
    }

    /// <summary>The renewal period is added to the expiry date, as the brief requires.</summary>
    public static DateOnly CalculateNewExpiry(DateOnly currentExpiry, int months) => currentExpiry.AddMonths(months);

    public async Task<RenewalOutcome> TryRenewAsync(RegistrationInfo registration, int months)
    {
        if (!AllowedPeriods.Contains(months))
            return new RenewalOutcome { ErrorMessage = "Choose a renewal period of 6 months or 1 year." };

        // Ask both services at the same time
        var insuranceTask = _insurance.CheckByPlateAsync(registration.PlateNumber);
        var fitnessTask = _fitness.CheckByChassisAsync(registration.ChassisNumber);
        await Task.WhenAll(insuranceTask, fitnessTask);

        var checks = new List<ServiceCheckResult> { insuranceTask.Result, fitnessTask.Result };

        // Rule 2: block the renewal if either check fails
        if (checks.Any(c => !c.Passed))
            return new RenewalOutcome { Checks = checks };

        var newExpiry = CalculateNewExpiry(registration.ExpiryDate, months);
        bool saved = await _repository.RenewAsync(registration.RegistrationId, months, registration.ExpiryDate, newExpiry);

        if (!saved)
        {
            return new RenewalOutcome
            {
                Checks = checks,
                ErrorMessage = "This registration was just updated (it may already have been renewed). Please check its expiry date and try again."
            };
        }

        return new RenewalOutcome { Succeeded = true, NewExpiry = newExpiry, Checks = checks };
    }
}
