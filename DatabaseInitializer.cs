using System;
using System.Data;
using System.IO;
using Microsoft.Data.Sqlite;

namespace CinemaApp
{
    public static class DatabaseInitializer
    {
        public static void Initialize(string dbPath)
        {
            bool isNew = !File.Exists(dbPath);
            // Ensure directory exists
            var dir = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

            using var conn = new SqliteConnection($"Data Source={dbPath}");
            conn.Open();

            using var tran = conn.BeginTransaction();
            try
            {
                CreateTables(conn);
                SeedRoles(conn);
                SeedTestUsers(conn);
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        private static void CreateTables(SqliteConnection conn)
        {
            // Roles
            ExecuteNonQuery(conn, @"
CREATE TABLE IF NOT EXISTS Roles (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE
);");

            // Users
            ExecuteNonQuery(conn, @"
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Login TEXT NOT NULL UNIQUE,
    FullName TEXT,
    PasswordHash TEXT NOT NULL,
    PasswordSalt TEXT NOT NULL,
    RoleId INTEGER NOT NULL,
    IsActive INTEGER NOT NULL DEFAULT 1,
    CreatedAt TEXT NOT NULL,
    LockoutUntil TEXT,
    FOREIGN KEY(RoleId) REFERENCES Roles(Id)
);");

            // LoginAttempts
            ExecuteNonQuery(conn, @"
CREATE TABLE IF NOT EXISTS LoginAttempts (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Login TEXT,
    AttemptAt TEXT NOT NULL,
    Success INTEGER NOT NULL,
    Reason TEXT,
    IP TEXT
);");

            // Films
            ExecuteNonQuery(conn, @"
CREATE TABLE IF NOT EXISTS Films (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Title TEXT NOT NULL,
    Genre TEXT,
    DurationMinutes INTEGER,
    Rating REAL,
    IsActive INTEGER NOT NULL DEFAULT 1
);");

            // Sessions (showings)
            ExecuteNonQuery(conn, @"
CREATE TABLE IF NOT EXISTS Sessions (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FilmId INTEGER NOT NULL,
    HallId INTEGER,
    StartAt TEXT NOT NULL,
    Price REAL,
    FOREIGN KEY(FilmId) REFERENCES Films(Id)
);");

            // Halls
            ExecuteNonQuery(conn, @"
CREATE TABLE IF NOT EXISTS Halls (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    SeatsCount INTEGER NOT NULL
);");

            // Tickets
            ExecuteNonQuery(conn, @"
CREATE TABLE IF NOT EXISTS Tickets (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    SessionId INTEGER NOT NULL,
    SeatNumber TEXT NOT NULL,
    Status TEXT NOT NULL DEFAULT 'Available',
    HoldUntil TEXT,
    Price REAL,
    FOREIGN KEY(SessionId) REFERENCES Sessions(Id)
);");
        }

        private static void SeedRoles(SqliteConnection conn)
        {
            // Insert roles if not exist
            ExecuteNonQuery(conn, @"
INSERT INTO Roles (Name)
SELECT 'admin' WHERE NOT EXISTS(SELECT 1 FROM Roles WHERE Name='admin');
");
            ExecuteNonQuery(conn, @"
INSERT INTO Roles (Name)
SELECT 'operator' WHERE NOT EXISTS(SELECT 1 FROM Roles WHERE Name='operator');
");
            ExecuteNonQuery(conn, @"
INSERT INTO Roles (Name)
SELECT 'user' WHERE NOT EXISTS(SELECT 1 FROM Roles WHERE Name='user');
");
        }

        private static void SeedTestUsers(SqliteConnection conn)
        {
            // Helper: insert user if login not exists
            InsertUserIfNotExists(conn, "admin", "Администратор", "Admin@123", "admin");
            InsertUserIfNotExists(conn, "operator", "Оператор", "Oper@123", "operator");
            InsertUserIfNotExists(conn, "user", "Обычный пользователь", "User@123", "user");
        }

        private static void InsertUserIfNotExists(SqliteConnection conn, string login, string fullName, string password, string roleName)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id FROM Users WHERE Login = @login LIMIT 1;";
            cmd.Parameters.AddWithValue("@login", login);
            var exists = cmd.ExecuteScalar();
            if (exists != null) return;

            // Get role id
            using var roleCmd = conn.CreateCommand();
            roleCmd.CommandText = "SELECT Id FROM Roles WHERE Name = @name LIMIT 1;";
            roleCmd.Parameters.AddWithValue("@name", roleName);
            var roleIdObj = roleCmd.ExecuteScalar();
            var roleId = roleIdObj != null ? Convert.ToInt32(roleIdObj) : 3; // fallback to user

            // Create hash & salt using your PasswordHasher
            var (hash, salt) = Utilities.PasswordHasher.CreateHash(password);

            using var insert = conn.CreateCommand();
            insert.CommandText = @"
INSERT INTO Users (Login, FullName, PasswordHash, PasswordSalt, RoleId, IsActive, CreatedAt)
VALUES (@login, @fullName, @hash, @salt, @roleId, 1, @createdAt);
";
            insert.Parameters.AddWithValue("@login", login);
            insert.Parameters.AddWithValue("@fullName", fullName);
            insert.Parameters.AddWithValue("@hash", hash);
            insert.Parameters.AddWithValue("@salt", salt);
            insert.Parameters.AddWithValue("@roleId", roleId);
            insert.Parameters.AddWithValue("@createdAt", DateTime.UtcNow.ToString("o"));
            insert.ExecuteNonQuery();
        }

        private static void ExecuteNonQuery(SqliteConnection conn, string sql)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
    }
}
