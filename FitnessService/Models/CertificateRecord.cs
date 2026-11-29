namespace FitnessService.Models;

/// <summary>One row read from the database: a vehicle and its latest fitness certificate.</summary>
public record CertificateRecord(
    string ChassisNumber,
    string CertificateNumber,
    string StationName,
    DateOnly IssueDate,
    DateOnly ExpiryDate);
