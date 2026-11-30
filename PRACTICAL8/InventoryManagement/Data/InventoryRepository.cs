using InventoryManagement.Models;
using Microsoft.Data.Sqlite;

namespace InventoryManagement.Data
{
    public class InventoryRepository
    {
        private readonly string _connectionString;

        public InventoryRepository(IWebHostEnvironment env)
        {
            var dbPath = Path.Combine(env.ContentRootPath, "App_Data", "inventory.db");
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
            _connectionString = $"Data Source={dbPath}";
        }

        public async Task InitializeAsync()
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            var createSql = @"
                CREATE TABLE IF NOT EXISTS InventoryItems (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductName TEXT NOT NULL,
                    Sku TEXT NOT NULL UNIQUE,
                    Category TEXT NOT NULL,
                    Supplier TEXT NOT NULL,
                    Quantity INTEGER NOT NULL,
                    ReorderLevel INTEGER NOT NULL,
                    UnitPrice REAL NOT NULL
                );";
            await using (var cmd = new SqliteCommand(createSql, conn))
            {
                await cmd.ExecuteNonQueryAsync();
            }

            await using (var countCmd = new SqliteCommand("SELECT COUNT(*) FROM InventoryItems;", conn))
            {
                var count = Convert.ToInt32(await countCmd.ExecuteScalarAsync());
                if (count == 0)
                {
                    var seedItems = new[]
                    {
                        new InventoryItem { ProductName = "Wireless Mouse", Sku = "EL-1001", Category = "Electronics", Supplier = "Northstar Supply", Quantity = 42, ReorderLevel = 15, UnitPrice = 24.99m },
                        new InventoryItem { ProductName = "USB-C Hub", Sku = "EL-1002", Category = "Electronics", Supplier = "Northstar Supply", Quantity = 8, ReorderLevel = 12, UnitPrice = 39.50m },
                        new InventoryItem { ProductName = "Laptop Stand", Sku = "AC-3001", Category = "Accessories", Supplier = "Forma Goods", Quantity = 17, ReorderLevel = 8, UnitPrice = 54.00m },
                        new InventoryItem { ProductName = "Desk Organizer", Sku = "OF-2001", Category = "Office", Supplier = "Paper & Co.", Quantity = 26, ReorderLevel = 10, UnitPrice = 18.75m },
                        new InventoryItem { ProductName = "Notebook Set", Sku = "OF-2002", Category = "Office", Supplier = "Paper & Co.", Quantity = 5, ReorderLevel = 10, UnitPrice = 12.00m }
                    };

                    foreach (var item in seedItems)
                    {
                        await InsertItemAsync(conn, item);
                    }
                }
            }
        }

        public async Task<List<InventoryItem>> GetAllAsync(string? search = null)
        {
            var items = new List<InventoryItem>();
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            var sql = string.IsNullOrWhiteSpace(search)
                ? "SELECT Id, ProductName, Sku, Category, Supplier, Quantity, ReorderLevel, UnitPrice FROM InventoryItems ORDER BY Id DESC;"
                : @"SELECT Id, ProductName, Sku, Category, Supplier, Quantity, ReorderLevel, UnitPrice
                    FROM InventoryItems
                    WHERE ProductName LIKE @Term OR Sku LIKE @Term OR Category LIKE @Term OR Supplier LIKE @Term
                    ORDER BY Id DESC;";

            await using var cmd = new SqliteCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(search))
            {
                cmd.Parameters.AddWithValue("@Term", $"%{search.Trim()}%");
            }

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                items.Add(MapReader(reader));
            }
            return items;
        }

        public async Task<InventoryItem?> GetByIdAsync(int id)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = "SELECT Id, ProductName, Sku, Category, Supplier, Quantity, ReorderLevel, UnitPrice FROM InventoryItems WHERE Id = @Id;";
            await using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            await using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? MapReader(reader) : null;
        }

        public async Task<int> CreateAsync(InventoryItem item)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            return await InsertItemAsync(conn, item);
        }

        public async Task UpdateAsync(InventoryItem item)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = @"
                UPDATE InventoryItems
                SET ProductName = @ProductName,
                    Sku = @Sku,
                    Category = @Category,
                    Supplier = @Supplier,
                    Quantity = @Quantity,
                    ReorderLevel = @ReorderLevel,
                    UnitPrice = @UnitPrice
                WHERE Id = @Id;";

            await using var cmd = new SqliteCommand(sql, conn);
            BindParameters(cmd, item);
            cmd.Parameters.AddWithValue("@Id", item.Id);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = "DELETE FROM InventoryItems WHERE Id = @Id;";
            await using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            await cmd.ExecuteNonQueryAsync();
        }

        private static async Task<int> InsertItemAsync(SqliteConnection conn, InventoryItem item)
        {
            const string sql = @"
                INSERT INTO InventoryItems (ProductName, Sku, Category, Supplier, Quantity, ReorderLevel, UnitPrice)
                VALUES (@ProductName, @Sku, @Category, @Supplier, @Quantity, @ReorderLevel, @UnitPrice);
                SELECT last_insert_rowid();";

            await using var cmd = new SqliteCommand(sql, conn);
            BindParameters(cmd, item);
            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }

        private static void BindParameters(SqliteCommand cmd, InventoryItem item)
        {
            cmd.Parameters.AddWithValue("@ProductName", item.ProductName.Trim());
            cmd.Parameters.AddWithValue("@Sku", item.Sku.Trim());
            cmd.Parameters.AddWithValue("@Category", item.Category.Trim());
            cmd.Parameters.AddWithValue("@Supplier", item.Supplier.Trim());
            cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
            cmd.Parameters.AddWithValue("@ReorderLevel", item.ReorderLevel);
            cmd.Parameters.AddWithValue("@UnitPrice", Convert.ToDouble(item.UnitPrice));
        }

        private static InventoryItem MapReader(SqliteDataReader reader) => new()
        {
            Id = reader.GetInt32(0),
            ProductName = reader.GetString(1),
            Sku = reader.GetString(2),
            Category = reader.GetString(3),
            Supplier = reader.GetString(4),
            Quantity = reader.GetInt32(5),
            ReorderLevel = reader.GetInt32(6),
            UnitPrice = Convert.ToDecimal(reader.GetDouble(7))
        };
    }
}
