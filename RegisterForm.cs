using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using CinemaApp.Utilities;
using Microsoft.Data.Sqlite;

namespace CinemaApp.UI
{
    public class RegisterForm : Form
    {
        private TextBox txtFullName = null!;
        private TextBox txtLogin = null!;
        private TextBox txtPassword = null!;
        private TextBox txtConfirm = null!;
        private Button btnRegister = null!;
        private Label lblMessage = null!;

        public RegisterForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Text = "Регистрация";
            Width = 400;
            Height = 300;
            StartPosition = FormStartPosition.CenterParent;

            var lblFull = new Label { Text = "ФИО:", Left = 20, Top = 20, Width = 80 };
            txtFullName = new TextBox { Left = 120, Top = 20, Width = 220 };

            var lblLogin = new Label { Text = "Логин:", Left = 20, Top = 60, Width = 80 };
            txtLogin = new TextBox { Left = 120, Top = 60, Width = 220 };

            var lblPass = new Label { Text = "Пароль:", Left = 20, Top = 100, Width = 80 };
            txtPassword = new TextBox { Left = 120, Top = 100, Width = 220, UseSystemPasswordChar = true };

            var lblConfirm = new Label { Text = "Подтвердите:", Left = 20, Top = 140, Width = 80 };
            txtConfirm = new TextBox { Left = 120, Top = 140, Width = 220, UseSystemPasswordChar = true };

            btnRegister = new Button { Text = "Зарегистрироваться", Left = 120, Top = 180, Width = 160 };
            btnRegister.Click += BtnRegister_Click;

            lblMessage = new Label { Left = 20, Top = 220, Width = 340, ForeColor = System.Drawing.Color.Red };

            Controls.AddRange(new Control[] { lblFull, txtFullName, lblLogin, txtLogin, lblPass, txtPassword, lblConfirm, txtConfirm, btnRegister, lblMessage });
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;

            var fullName = txtFullName.Text.Trim();
            var login = txtLogin.Text.Trim();
            var password = txtPassword.Text;
            var confirm = txtConfirm.Text;

            // 1. Проверка обязательных полей
            if (string.IsNullOrEmpty(fullName))
            {
                lblMessage.Text = "ФИО обязательно.";
                txtFullName.Focus();
                return;
            }
            if (string.IsNullOrEmpty(login))
            {
                lblMessage.Text = "Логин обязателен.";
                txtLogin.Focus();
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Пароль обязателен.";
                txtPassword.Focus();
                return;
            }
            // 2. Минимальная длина пароля
            if (password.Length < 8)
            {
                lblMessage.Text = "Пароль должен быть не менее 8 символов.";
                txtPassword.Focus();
                return;
            }
            // 3. Совпадение паролей
            if (password != confirm)
            {
                lblMessage.Text = "Пароли не совпадают.";
                txtConfirm.Focus();
                return;
            }

            try
            {
                using var conn = new SqliteConnection($"Data Source={Program.DatabasePath}");
                conn.Open();

                // 4. Уникальность логина
                using (var checkCmd = conn.CreateCommand())
                {
                    checkCmd.CommandText = "SELECT COUNT(1) FROM Users WHERE Login = @login;";
                    checkCmd.Parameters.AddWithValue("@login", login);
                    var cnt = Convert.ToInt32(checkCmd.ExecuteScalar() ?? 0);
                    if (cnt > 0)
                    {
                        lblMessage.Text = "Логин уже занят.";
                        txtLogin.Focus();
                        return;
                    }
                }

                // 5. Хэширование пароля
                var (hash, salt) = Utilities.PasswordHasher.CreateHash(password);

                // 6. Получить roleId для 'user'
                int roleId = 3;
                using (var roleCmd = conn.CreateCommand())
                {
                    roleCmd.CommandText = "SELECT Id FROM Roles WHERE Name = 'user' LIMIT 1;";
                    var roleObj = roleCmd.ExecuteScalar();
                    if (roleObj != null) roleId = Convert.ToInt32(roleObj);
                }

                // 7. Вставка пользователя
                using (var insertCmd = conn.CreateCommand())
                {
                    insertCmd.CommandText = @"
INSERT INTO Users (Login, FullName, PasswordHash, PasswordSalt, RoleId, IsActive, CreatedAt)
VALUES (@login, @fullName, @hash, @salt, @roleId, 1, @createdAt);
";
                    insertCmd.Parameters.AddWithValue("@login", login);
                    insertCmd.Parameters.AddWithValue("@fullName", fullName);
                    insertCmd.Parameters.AddWithValue("@hash", hash);
                    insertCmd.Parameters.AddWithValue("@salt", salt);
                    insertCmd.Parameters.AddWithValue("@roleId", roleId);
                    insertCmd.Parameters.AddWithValue("@createdAt", DateTime.UtcNow.ToString("o"));
                    insertCmd.ExecuteNonQuery();
                }

                MessageBox.Show("Регистрация прошла успешно.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                File.AppendAllText("error.log", $"[{DateTime.UtcNow:o}] RegisterForm: {ex}{Environment.NewLine}");
                lblMessage.Text = "Ошибка при регистрации: " + ex.Message;
            }
        }
    }
}