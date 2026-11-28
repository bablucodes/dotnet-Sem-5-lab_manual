using Microsoft.Data.SqlClient;
using practical_08.Models;
using System.Data;

namespace practical_08.Data;

public sealed class InventoryRepository(IConfiguration configuration)
{
    private readonly string _connectionString =
        configuration.GetConnectionString("InventoryDatabase")
        ?? throw new InvalidOperationException("Connection string 'InventoryDatabase' is not configured.");

    public async Task<IReadOnlyList<InventoryItem>> GetAllAsync()
    {
        const string sql = """
            SELECT Id, Name, Category, Price, Quantity
            FROM InventoryItems
            ORDER BY Name;
            """;

        var items = new List<InventoryItem>();
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            items.Add(ReadItem(reader));
        }

        return items;
    }

    public async Task<InventoryItem?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT Id, Name, Category, Price, Quantity
            FROM InventoryItems
            WHERE Id = @Id;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        return await reader.ReadAsync() ? ReadItem(reader) : null;
    }

    public async Task AddAsync(InventoryItem item)
    {
        const string sql = """
            INSERT INTO InventoryItems (Name, Category, Price, Quantity)
            VALUES (@Name, @Category, @Price, @Quantity);
            """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        AddItemParameters(command, item);
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> UpdateAsync(InventoryItem item)
    {
        const string sql = """
            UPDATE InventoryItems
            SET Name = @Name, Category = @Category, Price = @Price, Quantity = @Quantity
            WHERE Id = @Id;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        AddItemParameters(command, item);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = item.Id;
        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() == 1;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM InventoryItems WHERE Id = @Id;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() == 1;
    }

    private static InventoryItem ReadItem(SqlDataReader reader)
    {
        return new InventoryItem
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Category = reader.GetString(2),
            Price = reader.GetDecimal(3),
            Quantity = reader.GetInt32(4)
        };
    }

    private static void AddItemParameters(SqlCommand command, InventoryItem item)
    {
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = item.Name;
        command.Parameters.Add("@Category", SqlDbType.NVarChar, 60).Value = item.Category;
        command.Parameters.Add("@Price", SqlDbType.Decimal).Value = item.Price;
        command.Parameters["@Price"].Precision = 9;
        command.Parameters["@Price"].Scale = 2;
        command.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
    }
}
