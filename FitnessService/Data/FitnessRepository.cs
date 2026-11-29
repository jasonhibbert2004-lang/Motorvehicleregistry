using System.Data;
using FitnessService.Models;
using Microsoft.Data.SqlClient;

namespace FitnessService.Data;

/// <summary>Reads fitness certificates from FitnessDB using ADO.NET.</summary>
public class FitnessRepository : IFitnessRepository
{
    private readonly string _connectionString;

    public FitnessRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("FitnessDB")
            ?? throw new InvalidOperationException("Connection string 'FitnessDB' is missing from appsettings.json.");
    }

    public async Task<CertificateRecord?> GetLatestCertificateAsync(string chassis)
    {
        // ORDER BY ExpiryDate DESC + TOP 1 = the vehicle's most recent certificate
        const string sql = @"
            SELECT TOP 1 v.ChassisNumber, c.CertificateNumber, s.StationName,
                         c.IssueDate, c.ExpiryDate
            FROM dbo.Vehicles v
            JOIN dbo.Certificates c ON c.VehicleId = v.VehicleId
            JOIN dbo.InspectionStations s ON s.StationId = c.StationId
            WHERE v.ChassisNumber = @Chassis
            ORDER BY c.ExpiryDate DESC;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);

        // protects against SQL injection
        command.Parameters.Add("@Chassis", SqlDbType.VarChar, 17).Value = chassis;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;   // no vehicle / no certificate found

        return new CertificateRecord(
            ChassisNumber:     reader.GetString(0),
            CertificateNumber: reader.GetString(1),
            StationName:       reader.GetString(2),
            IssueDate:         DateOnly.FromDateTime(reader.GetDateTime(3)),
            ExpiryDate:        DateOnly.FromDateTime(reader.GetDateTime(4)));
    }
}
