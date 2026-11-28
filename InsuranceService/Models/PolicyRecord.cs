namespace InsuranceService.Models;

/// <summary>One row read from the database: a vehicle and its latest policy.</summary>
public record PolicyRecord(
    string PlateNumber,
    string ChassisNumber,
    string PolicyNumber,
    string InsurerName,
    DateOnly StartDate,
    DateOnly ExpiryDate);
