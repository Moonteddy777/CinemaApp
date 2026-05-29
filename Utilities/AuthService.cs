using CinemaApp.Repositories;

namespace CinemaApp.Utilities
{
    public static class CurrentUser
    {
        public static int Id { get; set; }
        public static string Login { get; set; } = null!;
        public static string? FullName { get; set; }
        public static string RoleName { get; set; } = null!;
    }

    public class AuthService
    {
        private readonly UserRepository _userRepo;
        private readonly LoginAttemptsService _loginAttempts;
        private readonly string _connectionString;

        public AuthService(UserRepository userRepo, LoginAttemptsService loginAttempts, string connectionString)
        {
            _userRepo = userRepo;
            _loginAttempts = loginAttempts;
            _connectionString = connectionString;
        }

        public (bool success, string? error) Login(string login, string password, string? captchaInput, string? expectedCaptcha)
        {
            if (string.IsNullOrEmpty(login))
                return (false, "Введите логин.");
            if (string.IsNullOrEmpty(password))
                return (false, "Введите пароль.");

            var user = _userRepo.GetByLogin(login);
            if (user == null)
            {
                _loginAttempts.Record(login, false, "User not found");
                return (false, "Неверный логин или пароль.");
            }

            if (!user.IsActive)
            {
                _loginAttempts.Record(login, false, "Account disabled");
                return (false, "Учётная запись заблокирована.");
            }

            if (_loginAttempts.IsLockedOut(login))
            {
                var until = _loginAttempts.GetLockoutEnd(login);
                var msg = until.HasValue
                    ? $"Вход временно заблокирован до {until.Value.ToLocalTime():HH:mm}."
                    : "Вход временно заблокирован.";
                return (false, msg);
            }

            if (_loginAttempts.RequiresCaptcha(login))
            {
                if (string.IsNullOrEmpty(captchaInput) || captchaInput != expectedCaptcha)
                {
                    _loginAttempts.Record(login, false, "Invalid CAPTCHA");
                    return (false, "Неверный код CAPTCHA.");
                }
            }

            if (!PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt))
            {
                _loginAttempts.Record(login, false, "Invalid password");
                _loginAttempts.ApplyLockoutIfNeeded(login);
                return (false, "Неверный логин или пароль.");
            }

            _loginAttempts.Record(login, true, "Success");
            _loginAttempts.ClearLockout(login);

            string roleName = "user";
            using var conn = new Microsoft.Data.Sqlite.SqliteConnection(_connectionString);
            conn.Open();
            using var roleCmd = conn.CreateCommand();
            roleCmd.CommandText = "SELECT Name FROM Roles WHERE Id = @id;";
            roleCmd.Parameters.AddWithValue("@id", user.RoleId);
            var roleObj = roleCmd.ExecuteScalar();
            if (roleObj != null) roleName = roleObj.ToString()!;

            CurrentUser.Id = user.Id;
            CurrentUser.Login = user.Login;
            CurrentUser.FullName = user.FullName;
            CurrentUser.RoleName = roleName;

            return (true, null);
        }
    }
}
