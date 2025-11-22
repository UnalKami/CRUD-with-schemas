using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

public class CasosServices<T> : ICasosService<T> where T:class, new()
{
    private readonly string _connectionString;
    private readonly string _tableName;

    public CasosServices(string connectionString)
    {
        _connectionString = connectionString;
        _tableName = GetTableName();
    }

    public async Task Add(T entity)
    {
        var properties = GetScaffoldableProperties();
        var columns = string.Join(", ", properties.Select(p => $"[{p.GetCustomAttribute<ColumnAttribute>()?.Name ?? p.Name}]"));
        var values = string.Join(", ", properties.Select(p => $"@{p.Name}"));
        var sql = $"INSERT INTO {_tableName} ({columns}) VALUES ({values})";

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            using (var command = new SqlCommand(sql, connection))
            {
                foreach (var prop in properties)
                {
                    command.Parameters.AddWithValue($"@{prop.Name}", prop.GetValue(entity) ?? DBNull.Value);
                }
                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task<IEnumerable<T>> GetAll()
    {
        var list = new List<T>();
        var sql = $"SELECT *  FROM {_tableName}";

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            using (var command = new SqlCommand(sql, connection))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    list.Add(MapToEntity(reader));
                }
            }
        }
        return list;
    }

    public async Task<int> DeleteById(int id)
    {
        var keyProperty = GetKeyProperty();
        var keyColumnName = keyProperty.GetCustomAttribute<ColumnAttribute>()?.Name ?? keyProperty.Name;
        var sql = $"DELETE FROM {_tableName} WHERE {keyColumnName} = {id}";

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }


    public async Task<int> UpdateById(int id, T entity)
    {
        var properties = GetScaffoldableProperties();
        var setClause = string.Join(", ", properties.Select(p => $"[{p.GetCustomAttribute<ColumnAttribute>()?.Name ?? p.Name}] = @{p.Name}"));

        var keyProperty = GetKeyProperty();
        var keyColumnName = keyProperty.GetCustomAttribute<ColumnAttribute>()?.Name ?? keyProperty.Name;

        var sql = $"UPDATE {_tableName} SET {setClause} WHERE [{keyColumnName}] = @Id";

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            using (var command = new SqlCommand(sql, connection))
            {
                foreach (var prop in properties)
                {
                    command.Parameters.AddWithValue($"@{prop.Name}", prop.GetValue(entity) ?? DBNull.Value);
                }
                command.Parameters.AddWithValue("@Id",id);
                
                return await command.ExecuteNonQueryAsync();
            }
        }

    }

    private string GetTableName()
    {
        var tableAttr = typeof(T).GetCustomAttribute<TableAttribute>();
        if (tableAttr != null)
        {
            if (!string.IsNullOrEmpty(tableAttr.Schema))
            {
                return $"[{tableAttr.Schema}].[{tableAttr.Name}]";
            }
            return $"[{tableAttr.Name}]";
        }
        return $"[{typeof(T).Name}s]";
    }

    private IEnumerable<PropertyInfo> GetScaffoldableProperties() => typeof(T).GetProperties().Where(p => p.GetCustomAttribute<DatabaseGeneratedAttribute>()?.DatabaseGeneratedOption != DatabaseGeneratedOption.Identity);

    private PropertyInfo GetKeyProperty() => typeof(T).GetProperties().Single(p => p.GetCustomAttribute<KeyAttribute>() != null);

    private T MapToEntity(SqlDataReader reader)
    {
        var entity = new T();
        var properties = typeof(T).GetProperties();

        foreach (var prop in properties)
        {
            var columnName = prop.GetCustomAttribute<ColumnAttribute>()?.Name ?? prop.Name;
            if (HasColumn(reader, columnName) && !reader.IsDBNull(reader.GetOrdinal(columnName)))
            {
                var value = reader[columnName];
                prop.SetValue(entity, value);
            }
        }
        return entity;
    }

    private bool HasColumn(SqlDataReader reader, string columnName)
    {
        for (int i=0; i < reader.FieldCount; i++)
        {
            if (reader.GetName(i).Equals(columnName, StringComparison.InvariantCultureIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }
}