using System.Data;
using InsuranceService.Models;
using Microsoft.Data.SqlClient;

namespace InsuranceService.Data;

/// <summary>Reads policies from InsuranceDB using ADO.NET.</summary>
public class InsuranceRepository : IInsuranceRepository
{
    private readonly string _connectionString;

    public InsuranceRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("InsuranceDB")
            ?? throw new InvalidOperationException("Connection string 'InsuranceDB' is missing from appsettings.json.");
    }

    public async Task<PolicyRecord?> GetLatestPolicyAsync(string? plate, string? chassis)
    {
        // Spaces are removed from the stored plate so "1234AB" matches "1234 AB".
        // A NULL parameter means "don't filter on this one".
        // ORDER BY ExpiryDate DESC + TOP 1 = the vehicle's most recent policy.
        const string sql = @"
            SELECT TOP 1 v.PlateNumber, v.ChassisNumber, p.PolicyNumber,
                         i.InsurerName, p.StartDate, p.ExpiryDate
            FROM dbo.Vehicles v
            JOIN dbo.Policies p ON p.VehicleId = v.VehicleId
            JOIN dbo.Insurers i ON i.InsurerId = p.InsurerId
            WHERE (@Plate   IS NULL OR REPLACE(v.PlateNumber, ' ', '') = @Plate)
              AND (@Chassis IS NULL OR v.ChassisNumber = @Chassis)
            ORDER BY p.ExpiryDate DESC;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);

        // Parameters (never string concatenation) protect against SQL injection
        command.Parameters.Add("@Plate", SqlDbType.VarChar, 10).Value = (object?)plate ?? DBNull.Value;
        command.Parameters.Add("@Chassis", SqlDbType.VarChar, 17).Value = (object?)chassis ?? DBNull.Value;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;   // no vehicle / no policy found

        return new PolicyRecord(
            PlateNumber:   reader.GetString(0),
            ChassisNumber: reader.GetString(1),
            PolicyNumber:  reader.GetString(2),
            InsurerName:   reader.GetString(3),
            StartDate:     DateOnly.FromDateTime(reader.GetDateTime(4)),
            ExpiryDate:    DateOnly.FromDateTime(reader.GetDateTime(5)));
    }
}
