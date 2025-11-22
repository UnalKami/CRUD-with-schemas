using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

public class TestConnectionService : ITestConnectionService
{   
    private readonly string _connectionString;

    public TestConnectionService (string connectionString)
    {
        _connectionString = connectionString;
    }

    [HttpGet]
    public async Task<bool> TestConnection()
    {
        try
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                return true;
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error al intentar conectar con SQL: {ex}");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error inesperado: {ex}");
            return false;
        }
    }
}