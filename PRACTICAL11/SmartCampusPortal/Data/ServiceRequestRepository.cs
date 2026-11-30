using Microsoft.Data.Sqlite;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Data
{
    public class ServiceRequestRepository
    {
        private readonly string _connectionString;

        public ServiceRequestRepository(IWebHostEnvironment env)
        {
            var dbPath = Path.Combine(env.ContentRootPath, "App_Data", "campus_portal.db");
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
            _connectionString = $"Data Source={dbPath}";
        }

        public async Task InitializeAsync()
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = @"
                CREATE TABLE IF NOT EXISTS ServiceRequests (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Description TEXT NOT NULL,
                    Category TEXT NOT NULL,
                    Priority TEXT NOT NULL,
                    Location TEXT NOT NULL,
                    RequesterName TEXT NOT NULL,
                    RequesterEmail TEXT NOT NULL,
                    Status TEXT NOT NULL,
                    CreatedAt TEXT NOT NULL
                );";
            await using (var cmd = new SqliteCommand(sql, conn))
            {
                await cmd.ExecuteNonQueryAsync();
            }

            await using var countCmd = new SqliteCommand("SELECT COUNT(*) FROM ServiceRequests;", conn);
            if (Convert.ToInt32(await countCmd.ExecuteScalarAsync()) == 0)
            {
                var seed = new[]
                {
                    new ServiceRequest
                    {
                        Title = "Projector calibration needed in Lab 304",
                        Description = "Display output is slightly blurry on the main lecture screen during presentations.",
                        Category = "IT & AV",
                        Priority = "Medium",
                        Location = "Main Building - Lab 304",
                        RequesterName = "Aarav Shah",
                        RequesterEmail = "aarav.shah@marwadiuniversity.ac.in",
                        Status = "In Progress",
                        CreatedAt = "Nov 28, 2026"
                    },
                    new ServiceRequest
                    {
                        Title = "Wi-Fi access point drop near Library",
                        Description = "Intermittent packet loss on 5GHz band on the second floor reading area.",
                        Category = "Network",
                        Priority = "High",
                        Location = "Central Library - 2nd Floor",
                        RequesterName = "Diya Mehta",
                        RequesterEmail = "diya.mehta@marwadiuniversity.ac.in",
                        Status = "Resolved",
                        CreatedAt = "Nov 26, 2026"
                    }
                };

                foreach (var r in seed)
                {
                    await InsertAsync(conn, r);
                }
            }
        }

        public async Task<List<ServiceRequest>> GetAllAsync(string? search = null, string? status = null)
        {
            var list = new List<ServiceRequest>();
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            var conditions = new List<string>();
            await using var cmd = new SqliteCommand { Connection = conn };

            if (!string.IsNullOrWhiteSpace(search))
            {
                conditions.Add("(Title LIKE @Search OR Location LIKE @Search OR RequesterName LIKE @Search OR Category LIKE @Search)");
                cmd.Parameters.AddWithValue("@Search", $"%{search.Trim()}%");
            }
            if (!string.IsNullOrWhiteSpace(status) && !status.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                conditions.Add("Status = @Status");
                cmd.Parameters.AddWithValue("@Status", status);
            }

            var where = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : "";
            cmd.CommandText = $"SELECT Id, Title, Description, Category, Priority, Location, RequesterName, RequesterEmail, Status, CreatedAt FROM ServiceRequests {where} ORDER BY Id DESC;";

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(MapReader(reader));
            }
            return list;
        }

        public async Task<ServiceRequest?> GetByIdAsync(int id)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("SELECT Id, Title, Description, Category, Priority, Location, RequesterName, RequesterEmail, Status, CreatedAt FROM ServiceRequests WHERE Id = @Id;", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            await using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? MapReader(reader) : null;
        }

        public async Task<int> CreateAsync(ServiceRequest req)
        {
            req.Status = string.IsNullOrWhiteSpace(req.Status) ? "Submitted" : req.Status;
            req.CreatedAt = string.IsNullOrWhiteSpace(req.CreatedAt) ? DateTime.Now.ToString("MMM dd, yyyy") : req.CreatedAt;
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            return await InsertAsync(conn, req);
        }

        public async Task<bool> UpdateStatusAsync(int id, string status)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("UPDATE ServiceRequests SET Status = @Status WHERE Id = @Id;", conn);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@Id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("DELETE FROM ServiceRequests WHERE Id = @Id;", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        private static async Task<int> InsertAsync(SqliteConnection conn, ServiceRequest r)
        {
            const string sql = @"
                INSERT INTO ServiceRequests (Title, Description, Category, Priority, Location, RequesterName, RequesterEmail, Status, CreatedAt)
                VALUES (@Title, @Description, @Category, @Priority, @Location, @RequesterName, @RequesterEmail, @Status, @CreatedAt);
                SELECT last_insert_rowid();";
            await using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Title", r.Title.Trim());
            cmd.Parameters.AddWithValue("@Description", r.Description.Trim());
            cmd.Parameters.AddWithValue("@Category", r.Category.Trim());
            cmd.Parameters.AddWithValue("@Priority", r.Priority.Trim());
            cmd.Parameters.AddWithValue("@Location", r.Location.Trim());
            cmd.Parameters.AddWithValue("@RequesterName", r.RequesterName.Trim());
            cmd.Parameters.AddWithValue("@RequesterEmail", r.RequesterEmail.Trim());
            cmd.Parameters.AddWithValue("@Status", r.Status.Trim());
            cmd.Parameters.AddWithValue("@CreatedAt", r.CreatedAt);
            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }

        private static ServiceRequest MapReader(SqliteDataReader r) => new()
        {
            Id = r.GetInt32(0),
            Title = r.GetString(1),
            Description = r.GetString(2),
            Category = r.GetString(3),
            Priority = r.GetString(4),
            Location = r.GetString(5),
            RequesterName = r.GetString(6),
            RequesterEmail = r.GetString(7),
            Status = r.GetString(8),
            CreatedAt = r.GetString(9)
        };
    }
}
