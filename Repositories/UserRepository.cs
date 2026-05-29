using Microsoft.Data.Sqlite;

namespace CinemaApp.Repositories
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Login { get; set; } = null!;
        public string? FullName { get; set; }
        public string PasswordHash { get; set; } = null!;
        public string PasswordSalt { get; set; } = null!;
        public int RoleId { get; set; }
        public bool IsActive { get; set; }
        public string CreatedAt { get; set; } = null!;
        public string? LockoutUntil { get; set; }
    }

    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public UserDto? GetByLogin(string login)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Login, FullName, PasswordHash, PasswordSalt, RoleId, IsActive, CreatedAt, LockoutUntil FROM Users WHERE Login = @login LIMIT 1;";
            cmd.Parameters.AddWithValue("@login", login);
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;
            return new UserDto
            {
                Id = reader.GetInt32(0),
                Login = reader.GetString(1),
                FullName = reader.IsDBNull(2) ? null : reader.GetString(2),
                PasswordHash = reader.GetString(3),
                PasswordSalt = reader.GetString(4),
                RoleId = reader.GetInt32(5),
                IsActive = reader.GetBoolean(6),
                CreatedAt = reader.GetString(7),
                LockoutUntil = reader.IsDBNull(8) ? null : reader.GetString(8)
            };
        }
    }
}
