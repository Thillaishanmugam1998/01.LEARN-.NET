using Microsoft.Data.SqlClient;

namespace DAL;

/// <summary>
/// Handles SQL Server database connectivity checks.
/// </summary>
public class DatabaseRepository : IDatabaseRepository
{
    /// <inheritdoc />
    public bool TestConnection(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return false;
        }

        try
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT 1";
            command.ExecuteScalar();

            return true;
        }
        catch
        {
            return false;
        }
    }
}

