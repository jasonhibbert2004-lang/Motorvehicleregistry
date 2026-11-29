using System.Globalization;

namespace TajRegistration.Models;

/// <summary>A row from the Users table.</summary>
public class UserAccount
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}

/// <summary>A registration joined with its vehicle (Registrations + Vehicles tables).</summary>
public class RegistrationInfo
{
    public int RegistrationId { get; set; }
    public string RegistrationNumber { get; set; } = "";
    public string PlateNumber { get; set; } = "";
    public string ChassisNumber { get; set; } = "";
    public string Make { get; set; } = "";
    public string Model { get; set; } = "";
    public int ModelYear { get; set; }
    public string Colour { get; set; } = "";
    public DateOnly ExpiryDate { get; set; }
    public int? UserId { get; set; }

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    /// <summary>Expired / Expires soon (within 30 days) / Active</summary>
    public string StatusText =>
        ExpiryDate < Today ? "Expired" :
        ExpiryDate <= Today.AddDays(30) ? "Expires soon" : "Active";

    /// <summary>Bootstrap badge colour for the status.</summary>
    public string StatusCss =>
        ExpiryDate < Today ? "text-bg-danger" :
        ExpiryDate <= Today.AddDays(30) ? "text-bg-warning" : "text-bg-success";

    /// <summary>Short status key used by the stylesheet (status-expired / status-soon / status-active).</summary>
    public string StatusKey =>
        ExpiryDate < Today ? "expired" :
        ExpiryDate <= Today.AddDays(30) ? "soon" : "active";
}

/// <summary>A row from the Renewals table (renewal history).</summary>
public class RenewalRecord
{
    public int PeriodMonths { get; set; }
    public DateOnly PreviousExpiry { get; set; }
    public DateOnly NewExpiry { get; set; }
    public DateTime RenewedOn { get; set; }
}

/// <summary>Formats dates the same way on every computer, e.g. "30 Jun 2027".</summary>
public static class DateDisplay
{
    public static string ToDisplay(this DateOnly date) =>
        date.ToString("d MMM yyyy", CultureInfo.InvariantCulture);

    public static string ToDisplay(this DateTime date) =>
        date.ToString("d MMM yyyy h:mm tt", CultureInfo.InvariantCulture);
}
