using System.Data.SqlClient;
using System;
using Microsoft.Data.SqlClient;

namespace adonet.Data
{
    public class TestDb
    {
        private readonly string _connectionString;

        public TestDb (string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool TestConnection()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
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
}