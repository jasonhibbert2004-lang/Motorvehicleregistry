namespace InsuranceService.Models;

/// <summary>
/// The JSON the service sends back. This is the format agreed with the group:
/// { found, plateNumber, chassisNumber, policyNumber, insurer, expiryDate, isValid, message }
/// Dates are written as yyyy-MM-dd (e.g. "2027-06-30").
/// </summary>
public class InsuranceStatusResponse
{
    public bool Found { get; set; }
    public string? PlateNumber { get; set; }
    public string? ChassisNumber { get; set; }
    public string? PolicyNumber { get; set; }
    public string? Insurer { get; set; }
    public string? ExpiryDate { get; set; }
    public bool? IsValid { get; set; }

    /// <summary>A ready-to-display sentence, e.g. "Insurance expired on 1 Aug 2025."</summary>
    public string Message { get; set; } = "";
}
