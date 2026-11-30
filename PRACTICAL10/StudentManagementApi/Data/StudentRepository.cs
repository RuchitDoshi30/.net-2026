using Microsoft.Data.Sqlite;
using StudentManagementApi.Models;

namespace StudentManagementApi.Data
{
    public class StudentRepository
    {
        private readonly string _connectionString;

        public StudentRepository(IWebHostEnvironment env)
        {
            var dbPath = Path.Combine(env.ContentRootPath, "App_Data", "students.db");
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
            _connectionString = $"Data Source={dbPath}";
        }

        public async Task InitializeAsync()
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            const string createSql = @"
                CREATE TABLE IF NOT EXISTS Students (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    StudentCode TEXT NOT NULL UNIQUE,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    Department TEXT NOT NULL,
                    Email TEXT NOT NULL,
                    DateOfBirth TEXT NOT NULL
                );";
            await using (var cmd = new SqliteCommand(createSql, conn))
            {
                await cmd.ExecuteNonQueryAsync();
            }

            await using var countCmd = new SqliteCommand("SELECT COUNT(*) FROM Students;", conn);
            if (Convert.ToInt32(await countCmd.ExecuteScalarAsync()) == 0)
            {
                var seed = new[]
                {
                    new Student { StudentCode = "92510103043", FirstName = "Ruchit", LastName = "Doshi", Department = "Computer Engineering", Email = "ruchit.doshi@marwadiuniversity.ac.in", DateOfBirth = "2005-06-15" },
                    new Student { StudentCode = "92510103018", FirstName = "Aarav", LastName = "Shah", Department = "Computer Science", Email = "aarav.shah@marwadiuniversity.ac.in", DateOfBirth = "2005-03-22" },
                    new Student { StudentCode = "92510103029", FirstName = "Diya", LastName = "Mehta", Department = "Information Technology", Email = "diya.mehta@marwadiuniversity.ac.in", DateOfBirth = "2005-09-10" }
                };

                foreach (var s in seed)
                {
                    await InsertAsync(conn, s);
                }
            }
        }

        public async Task<List<Student>> GetAllAsync(string? search = null)
        {
            var list = new List<Student>();
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            var sql = string.IsNullOrWhiteSpace(search)
                ? "SELECT Id, StudentCode, FirstName, LastName, Department, Email, DateOfBirth FROM Students ORDER BY Id DESC;"
                : @"SELECT Id, StudentCode, FirstName, LastName, Department, Email, DateOfBirth FROM Students
                    WHERE StudentCode LIKE @Term OR FirstName LIKE @Term OR LastName LIKE @Term OR Department LIKE @Term OR Email LIKE @Term
                    ORDER BY Id DESC;";

            await using var cmd = new SqliteCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(search))
            {
                cmd.Parameters.AddWithValue("@Term", $"%{search.Trim()}%");
            }

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(MapReader(reader));
            }
            return list;
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("SELECT Id, StudentCode, FirstName, LastName, Department, Email, DateOfBirth FROM Students WHERE Id = @Id;", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            await using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? MapReader(reader) : null;
        }

        public async Task<Student> CreateAsync(Student student)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            student.Id = await InsertAsync(conn, student);
            return student;
        }

        public async Task<bool> UpdateAsync(int id, Student student)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            const string sql = @"
                UPDATE Students
                SET StudentCode = @StudentCode,
                    FirstName = @FirstName,
                    LastName = @LastName,
                    Department = @Department,
                    Email = @Email,
                    DateOfBirth = @DateOfBirth
                WHERE Id = @Id;";
            await using var cmd = new SqliteCommand(sql, conn);
            Bind(cmd, student);
            cmd.Parameters.AddWithValue("@Id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("DELETE FROM Students WHERE Id = @Id;", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        private static async Task<int> InsertAsync(SqliteConnection conn, Student s)
        {
            const string sql = @"
                INSERT INTO Students (StudentCode, FirstName, LastName, Department, Email, DateOfBirth)
                VALUES (@StudentCode, @FirstName, @LastName, @Department, @Email, @DateOfBirth);
                SELECT last_insert_rowid();";
            await using var cmd = new SqliteCommand(sql, conn);
            Bind(cmd, s);
            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }

        private static void Bind(SqliteCommand cmd, Student s)
        {
            cmd.Parameters.AddWithValue("@StudentCode", s.StudentCode.Trim());
            cmd.Parameters.AddWithValue("@FirstName", s.FirstName.Trim());
            cmd.Parameters.AddWithValue("@LastName", s.LastName.Trim());
            cmd.Parameters.AddWithValue("@Department", s.Department.Trim());
            cmd.Parameters.AddWithValue("@Email", s.Email.Trim());
            cmd.Parameters.AddWithValue("@DateOfBirth", s.DateOfBirth.Trim());
        }

        private static Student MapReader(SqliteDataReader r) => new()
        {
            Id = r.GetInt32(0),
            StudentCode = r.GetString(1),
            FirstName = r.GetString(2),
            LastName = r.GetString(3),
            Department = r.GetString(4),
            Email = r.GetString(5),
            DateOfBirth = r.GetString(6)
        };
    }
}
