using System.ComponentModel.DataAnnotations;

namespace TajRegistration.Models;

/// <summary>Login form.</summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "Enter your email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [Display(Name = "Email address")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Enter your password.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}

/// <summary>"Link a Registration" form: the user proves it's theirs with plate + chassis.</summary>
public class LinkViewModel
{
    [Required(ErrorMessage = "Enter the licence plate number.")]
    [StringLength(10, ErrorMessage = "A licence plate number is at most 10 characters.")]
    [Display(Name = "Licence plate number")]
    public string PlateNumber { get; set; } = "";

    [Required(ErrorMessage = "Enter the chassis number.")]
    [StringLength(17, MinimumLength = 17, ErrorMessage = "A chassis number is exactly 17 characters.")]
    [Display(Name = "Chassis number")]
    public string ChassisNumber { get; set; } = "";
}

/// <summary>The result of asking the Insurance or Fitness service about a vehicle.</summary>
public class ServiceCheckResult
{
    public string ServiceName { get; set; } = "";
    public bool Reachable { get; set; }
    public bool Found { get; set; }
    public bool IsValid { get; set; }
    public string Message { get; set; } = "";

    /// <summary>Renewal can only go ahead if this is true for BOTH services.</summary>
    public bool Passed => Reachable && Found && IsValid;
}

/// <summary>Everything the Renew page needs.</summary>
public class RenewViewModel
{
    public RegistrationInfo Registration { get; set; } = new();
    public int Months { get; set; } = 12;
    public List<ServiceCheckResult> Checks { get; set; } = new();
    public List<RenewalRecord> History { get; set; } = new();
    public string? ErrorMessage { get; set; }
}

/// <summary>Friendly error page.</summary>
public class ErrorViewModel
{
    public string Title { get; set; } = "Something went wrong";
    public string Message { get; set; } = "Please try again. If the problem continues, contact TAJ customer service.";
    public string? RequestId { get; set; }
}
