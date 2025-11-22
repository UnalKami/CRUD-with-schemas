using Microsoft.Data.SqlClient;

public class PersuasivosServices : IPersuasivosServices
{
    private readonly string _connectionString;
    
    public PersuasivosServices(string connection){
        _connectionString = connection;
    }

    public async Task<IEnumerable<Persuasivos>> GetAll()
    {
        var list = new List<Persuasivos>();
        var sql = "SELECT * FROM persuasivos_table";

        using (var connector = new SqlConnection(_connectionString))
        {
            await connector.OpenAsync();
            using (var command = new SqlCommand(sql, connector))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var persuasivo = new Persuasivos
                    {
                        IdentifyKey = reader.GetInt32(reader.GetOrdinal("identify_key")),
                        CasoKey = reader.GetInt32(reader.GetOrdinal("caso_key")),
                        SchemaOrigen = reader.GetString(reader.GetOrdinal("schema_origen")),
                        NombrePersuasivo = reader.GetString(reader.GetOrdinal("nombre_persuasivo")),
                        KeyContacto = reader.GetInt32(reader.GetOrdinal("key_contacto")),
                        ResponsableKey = reader.GetGuid(reader.GetOrdinal("responsable_key")),
                        EstadoKey = reader.GetInt32(reader.GetOrdinal("estado_key")),
                        FechaCreación = reader.GetDateTime(reader.GetOrdinal("fecha_creación"))
                    };
                    list.Add(persuasivo);
                }
            }
        }
        return list;
    }
}