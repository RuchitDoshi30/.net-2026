using Microsoft.Data.Sqlite;
using PlacementDashboard.Models;

namespace PlacementDashboard.Data
{
    public class PlacementRepository
    {
        private readonly string _connectionString;

        public PlacementRepository(IWebHostEnvironment env)
        {
            var dbPath = Path.Combine(env.ContentRootPath, "App_Data", "placements.db");
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
            _connectionString = $"Data Source={dbPath}";
        }

        public async Task InitializeAsync()
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            const string createSql = @"
                CREATE TABLE IF NOT EXISTS PlacementRecords (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    StudentId TEXT NOT NULL UNIQUE,
                    StudentName TEXT NOT NULL,
                    Department TEXT NOT NULL,
                    Company TEXT NOT NULL,
                    Role TEXT NOT NULL,
                    PackageLpa REAL NOT NULL,
                    Status TEXT NOT NULL,
                    UpdatedOn TEXT NOT NULL
                );";

            await using (var cmd = new SqliteCommand(createSql, conn))
            {
                await cmd.ExecuteNonQueryAsync();
            }

            await using (var countCmd = new SqliteCommand("SELECT COUNT(*) FROM PlacementRecords;", conn))
            {
                if (Convert.ToInt32(await countCmd.ExecuteScalarAsync()) == 0)
                {
                    var seed = new[]
                    {
                        new PlacementRecord { StudentId = "STU-2401", StudentName = "Aarav Shah", Department = "Computer Science", Company = "Microsoft", Role = "Software Engineer", PackageLpa = 18.5m, Status = "Placed", UpdatedOn = "18 Nov 2026" },
                        new PlacementRecord { StudentId = "STU-2402", StudentName = "Ananya Patel", Department = "Information Technology", Company = "Deloitte", Role = "Technology Analyst", PackageLpa = 9.2m, Status = "Placed", UpdatedOn = "17 Nov 2026" },
                        new PlacementRecord { StudentId = "STU-2403", StudentName = "Dev Mehta", Department = "Computer Science", Company = "Atlassian", Role = "Associate Developer", PackageLpa = 21.0m, Status = "Placed", UpdatedOn = "16 Nov 2026" },
                        new PlacementRecord { StudentId = "STU-2404", StudentName = "Isha Desai", Department = "Electronics", Company = "Qualcomm", Role = "Graduate Engineer", PackageLpa = 13.8m, Status = "Placed", UpdatedOn = "15 Nov 2026" },
                        new PlacementRecord { StudentId = "STU-2405", StudentName = "Kabir Joshi", Department = "Computer Science", Company = "Google", Role = "Associate Software Engineer", PackageLpa = 24.0m, Status = "Placed", UpdatedOn = "14 Nov 2026" },
                        new PlacementRecord { StudentId = "STU-2406", StudentName = "Mira Trivedi", Department = "Information Technology", Company = "TCS", Role = "Systems Engineer", PackageLpa = 7.5m, Status = "Placed", UpdatedOn = "12 Nov 2026" },
                        new PlacementRecord { StudentId = "STU-2407", StudentName = "Rohan Shah", Department = "Mechanical", Company = "Tata Motors", Role = "Design Engineer", PackageLpa = 8.4m, Status = "Placed", UpdatedOn = "11 Nov 2026" },
                        new PlacementRecord { StudentId = "STU-2408", StudentName = "Sara Khan", Department = "Computer Science", Company = "Adobe", Role = "Product Engineer", PackageLpa = 16.0m, Status = "Offer Received", UpdatedOn = "19 Nov 2026" },
                        new PlacementRecord { StudentId = "STU-2409", StudentName = "Vikram Patel", Department = "Electronics", Company = "Bosch", Role = "Embedded Engineer", PackageLpa = 8.8m, Status = "Offer Received", UpdatedOn = "19 Nov 2026" },
                        new PlacementRecord { StudentId = "STU-2410", StudentName = "Arjun Rawal", Department = "Information Technology", Company = "Infosys", Role = "Digital Specialist", PackageLpa = 6.5m, Status = "Interviewing", UpdatedOn = "20 Nov 2026" },
                        new PlacementRecord { StudentId = "STU-2411", StudentName = "Zara Parikh", Department = "Computer Science", Company = "Amazon", Role = "SDE Intern", PackageLpa = 12.0m, Status = "Interviewing", UpdatedOn = "20 Nov 2026" },
                        new PlacementRecord { StudentId = "STU-2412", StudentName = "Neel Verma", Department = "Mechanical", Company = "L&T", Role = "Graduate Trainee", PackageLpa = 6.8m, Status = "Applied", UpdatedOn = "21 Nov 2026" }
                    };

                    foreach (var r in seed)
                    {
                        const string insertSql = @"
                            INSERT INTO PlacementRecords (StudentId, StudentName, Department, Company, Role, PackageLpa, Status, UpdatedOn)
                            VALUES (@StudentId, @StudentName, @Department, @Company, @Role, @PackageLpa, @Status, @UpdatedOn);";
                        await using var cmd = new SqliteCommand(insertSql, conn);
                        cmd.Parameters.AddWithValue("@StudentId", r.StudentId);
                        cmd.Parameters.AddWithValue("@StudentName", r.StudentName);
                        cmd.Parameters.AddWithValue("@Department", r.Department);
                        cmd.Parameters.AddWithValue("@Company", r.Company);
                        cmd.Parameters.AddWithValue("@Role", r.Role);
                        cmd.Parameters.AddWithValue("@PackageLpa", Convert.ToDouble(r.PackageLpa));
                        cmd.Parameters.AddWithValue("@Status", r.Status);
                        cmd.Parameters.AddWithValue("@UpdatedOn", r.UpdatedOn);
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
        }

        public async Task<List<PlacementRecord>> GetAllAsync(string? search = null, string? department = null, string? status = null)
        {
            var records = new List<PlacementRecord>();
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            var conditions = new List<string>();
            await using var cmd = new SqliteCommand { Connection = conn };

            if (!string.IsNullOrWhiteSpace(search))
            {
                conditions.Add("(StudentName LIKE @Search OR StudentId LIKE @Search OR Company LIKE @Search OR Role LIKE @Search)");
                cmd.Parameters.AddWithValue("@Search", $"%{search.Trim()}%");
            }
            if (!string.IsNullOrWhiteSpace(department) && !department.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                conditions.Add("Department = @Department");
                cmd.Parameters.AddWithValue("@Department", department);
            }
            if (!string.IsNullOrWhiteSpace(status) && !status.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                conditions.Add("Status = @Status");
                cmd.Parameters.AddWithValue("@Status", status);
            }

            var whereClause = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : "";
            cmd.CommandText = $"SELECT Id, StudentId, StudentName, Department, Company, Role, PackageLpa, Status, UpdatedOn FROM PlacementRecords {whereClause} ORDER BY Id ASC;";

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                records.Add(new PlacementRecord
                {
                    Id = reader.GetInt32(0),
                    StudentId = reader.GetString(1),
                    StudentName = reader.GetString(2),
                    Department = reader.GetString(3),
                    Company = reader.GetString(4),
                    Role = reader.GetString(5),
                    PackageLpa = Convert.ToDecimal(reader.GetDouble(6)),
                    Status = reader.GetString(7),
                    UpdatedOn = reader.GetString(8)
                });
            }

            return records;
        }
    }
}
