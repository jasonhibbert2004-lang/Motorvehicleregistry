using System.Data;
using Microsoft.Data.SqlClient;
using TajRegistration.Models;

namespace TajRegistration.Data;

/// <summary>Reads and writes TajDB using ADO.NET. Every query uses parameters (no SQL injection).</summary>
public class TajRepository : ITajRepository
{
    private readonly string _connectionString;

    public TajRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("TajDB")
            ?? throw new InvalidOperationException("Connection string 'TajDB' is missing from appsettings.json.");
    }

    // Columns shared by every registration query (registration joined to its vehicle)
    private const string RegistrationSelect = @"
        SELECT r.RegistrationId, r.RegistrationNumber, v.PlateNumber, v.ChassisNumber,
               v.Make, v.Model, v.ModelYear, v.Colour, r.ExpiryDate, r.UserId
        FROM dbo.Registrations r
        JOIN dbo.Vehicles v ON v.VehicleId = r.VehicleId";

    public async Task<UserAccount?> GetUserByEmailAsync(string email)
    {
        const string sql = "SELECT UserId, FullName, Email, PasswordHash FROM dbo.Users WHERE Email = @Email;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = email;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new UserAccount
        {
            UserId = reader.GetInt32(0),
            FullName = reader.GetString(1),
            Email = reader.GetString(2),
            PasswordHash = reader.GetString(3)
        };
    }

    public async Task<List<RegistrationInfo>> GetRegistrationsForUserAsync(int userId)
    {
        string sql = RegistrationSelect + " WHERE r.UserId = @UserId ORDER BY r.ExpiryDate;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        var list = new List<RegistrationInfo>();
        while (await reader.ReadAsync()) list.Add(ReadRegistration(reader));
        return list;
    }

    public async Task<RegistrationInfo?> GetRegistrationForUserAsync(int registrationId, int userId)
    {
        // Checking UserId here stops a user from opening someone else's registration by changing the URL
        string sql = RegistrationSelect + " WHERE r.RegistrationId = @Id AND r.UserId = @UserId;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = registrationId;
        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadRegistration(reader) : null;
    }

    public async Task<RegistrationInfo?> FindRegistrationAsync(string plateNoSpaces, string chassis)
    {
        // Spaces are removed from the stored plate so "1234AB" matches "1234 AB"
        string sql = RegistrationSelect +
            " WHERE REPLACE(v.PlateNumber, ' ', '') = @Plate AND v.ChassisNumber = @Chassis;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Plate", SqlDbType.VarChar, 10).Value = plateNoSpaces;
        command.Parameters.Add("@Chassis", SqlDbType.VarChar, 17).Value = chassis;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadRegistration(reader) : null;
    }

    public async Task<bool> LinkRegistrationAsync(int registrationId, int userId)
    {
        // "AND UserId IS NULL" means a registration can only ever be linked to one profile
        const string sql = "UPDATE dbo.Registrations SET UserId = @UserId WHERE RegistrationId = @Id AND UserId IS NULL;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = registrationId;
        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() == 1;
    }

    public async Task<bool> RenewAsync(int registrationId, int months, DateOnly previousExpiry, DateOnly newExpiry)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        // Transaction: the expiry update and the history row are saved together, or not at all
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
        try
        {
            // "AND ExpiryDate = @Previous" stops a double-click from renewing twice
            const string update = @"UPDATE dbo.Registrations SET ExpiryDate = @New
                                    WHERE RegistrationId = @Id AND ExpiryDate = @Previous;";
            await using (var command = new SqlCommand(update, connection, transaction))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = registrationId;
                command.Parameters.Add("@New", SqlDbType.Date).Value = newExpiry.ToDateTime(TimeOnly.MinValue);
                command.Parameters.Add("@Previous", SqlDbType.Date).Value = previousExpiry.ToDateTime(TimeOnly.MinValue);

                if (await command.ExecuteNonQueryAsync() != 1)
                {
                    await transaction.RollbackAsync();
                    return false;
                }
            }

            const string insert = @"INSERT INTO dbo.Renewals (RegistrationId, PeriodMonths, PreviousExpiry, NewExpiry)
                                    VALUES (@Id, @Months, @Previous, @New);";
            await using (var command = new SqlCommand(insert, connection, transaction))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = registrationId;
                command.Parameters.Add("@Months", SqlDbType.Int).Value = months;
                command.Parameters.Add("@Previous", SqlDbType.Date).Value = previousExpiry.ToDateTime(TimeOnly.MinValue);
                command.Parameters.Add("@New", SqlDbType.Date).Value = newExpiry.ToDateTime(TimeOnly.MinValue);
                await command.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;   // the global error page shows a friendly message
        }
    }

    public async Task<List<RenewalRecord>> GetRenewalHistoryAsync(int registrationId)
    {
        const string sql = @"SELECT PeriodMonths, PreviousExpiry, NewExpiry, RenewedOn
                             FROM dbo.Renewals WHERE RegistrationId = @Id ORDER BY RenewedOn DESC;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = registrationId;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        var list = new List<RenewalRecord>();
        while (await reader.ReadAsync())
        {
            list.Add(new RenewalRecord
            {
                PeriodMonths = reader.GetInt32(0),
                PreviousExpiry = DateOnly.FromDateTime(reader.GetDateTime(1)),
                NewExpiry = DateOnly.FromDateTime(reader.GetDateTime(2)),
                RenewedOn = reader.GetDateTime(3)
            });
        }
        return list;
    }

    private static RegistrationInfo ReadRegistration(SqlDataReader reader) => new()
    {
        RegistrationId = reader.GetInt32(0),
        RegistrationNumber = reader.GetString(1),
        PlateNumber = reader.GetString(2),
        ChassisNumber = reader.GetString(3),
        Make = reader.GetString(4),
        Model = reader.GetString(5),
        ModelYear = reader.GetInt32(6),
        Colour = reader.GetString(7),
        ExpiryDate = DateOnly.FromDateTime(reader.GetDateTime(8)),
        UserId = reader.IsDBNull(9) ? null : reader.GetInt32(9)
    };
}
