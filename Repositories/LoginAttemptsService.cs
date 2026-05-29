using Microsoft.Data.Sqlite;

namespace CinemaApp.Repositories
{
    public class LoginAttemptsService
    {
        private readonly string _connectionString;

        private const int CaptchaThreshold = 2;
        private const int LockoutThreshold = 3;
        private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(5);

        public LoginAttemptsService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Record(string login, bool success, string? reason)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO LoginAttempts (Login, AttemptAt, Success, Reason) VALUES (@login, @at, @success, @reason);";
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@at", DateTime.UtcNow.ToString("o"));
            cmd.Parameters.AddWithValue("@success", success ? 1 : 0);
            cmd.Parameters.AddWithValue("@reason", (object?)reason ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public int GetRecentFailures(string login, TimeSpan window)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT COUNT(1) FROM LoginAttempts WHERE Login = @login AND Success = 0 AND AttemptAt >= @since;";
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@since", DateTime.UtcNow.Subtract(window).ToString("o"));
            return Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
        }

        public bool RequiresCaptcha(string login)
        {
            return GetRecentFailures(login, TimeSpan.FromMinutes(30)) >= CaptchaThreshold;
        }

        public bool IsLockedOut(string login)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT LockoutUntil FROM Users WHERE Login = @login;";
            cmd.Parameters.AddWithValue("@login", login);
            var val = cmd.ExecuteScalar() as string;
            if (val == null) return false;
            if (DateTime.TryParse(val, out var until))
                return until > DateTime.UtcNow;
            return false;
        }

        public DateTime? GetLockoutEnd(string login)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT LockoutUntil FROM Users WHERE Login = @login;";
            cmd.Parameters.AddWithValue("@login", login);
            var val = cmd.ExecuteScalar() as string;
            if (val == null) return null;
            if (DateTime.TryParse(val, out var until))
                return until;
            return null;
        }

        public void ApplyLockoutIfNeeded(string login)
        {
            var failures = GetRecentFailures(login, TimeSpan.FromMinutes(30));
            if (failures >= LockoutThreshold)
            {
                using var conn = new SqliteConnection(_connectionString);
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "UPDATE Users SET LockoutUntil = @until WHERE Login = @login;";
                cmd.Parameters.AddWithValue("@until", DateTime.UtcNow.Add(LockoutDuration).ToString("o"));
                cmd.Parameters.AddWithValue("@login", login);
                cmd.ExecuteNonQuery();
            }
        }

        public void ClearLockout(string login)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Users SET LockoutUntil = NULL WHERE Login = @login;";
            cmd.Parameters.AddWithValue("@login", login);
            cmd.ExecuteNonQuery();
        }
    }
}
