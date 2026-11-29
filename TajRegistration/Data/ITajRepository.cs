using TajRegistration.Models;

namespace TajRegistration.Data;

/// <summary>All database access for the TAJ site (kept out of the controllers).</summary>
public interface ITajRepository
{
    Task<UserAccount?> GetUserByEmailAsync(string email);

    /// <summary>Registrations linked to this user's profile.</summary>
    Task<List<RegistrationInfo>> GetRegistrationsForUserAsync(int userId);

    /// <summary>One registration, but only if it belongs to this user (null otherwise).</summary>
    Task<RegistrationInfo?> GetRegistrationForUserAsync(int registrationId, int userId);

    /// <summary>Finds a registration whose vehicle matches BOTH plate and chassis.</summary>
    Task<RegistrationInfo?> FindRegistrationAsync(string plateNoSpaces, string chassis);

    /// <summary>Links an unlinked registration to the user. False if someone else got it first.</summary>
    Task<bool> LinkRegistrationAsync(int registrationId, int userId);

    /// <summary>Updates the expiry date and records the renewal, in one transaction.</summary>
    Task<bool> RenewAsync(int registrationId, int months, DateOnly previousExpiry, DateOnly newExpiry);

    Task<List<RenewalRecord>> GetRenewalHistoryAsync(int registrationId);
}
