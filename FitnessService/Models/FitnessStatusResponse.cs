namespace FitnessService.Models;

/// <summary>
/// The JSON the service sends back:
/// { found, chassisNumber, certificateNumber, inspectionStation, expiryDate, isValid, message }
/// Dates are written as yyyy-MM-dd (e.g. "2027-04-15").
/// </summary>
public class FitnessStatusResponse
{
    public bool Found { get; set; }
    public string? ChassisNumber { get; set; }
    public string? CertificateNumber { get; set; }
    public string? InspectionStation { get; set; }
    public string? ExpiryDate { get; set; }
    public bool? IsValid { get; set; }

    /// <summary>A ready-to-display sentence, e.g. "Fitness expired on 10 May 2025."</summary>
    public string Message { get; set; } = "";
}
