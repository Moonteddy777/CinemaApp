using CinemaApp.Utilities;
using CinemaApp.Repositories;
using Microsoft.Data.Sqlite;

namespace CinemaApp.UI
{
    public class LoginForm : Form
    {
        private TextBox txtLogin = null!;
        private TextBox txtPassword = null!;
        private TextBox txtCaptcha = null!;
        private PictureBox pbCaptcha = null!;
        private Button btnLogin = null!;
        private LinkLabel lnkRegister = null!;
        private Label lblMessage = null!;

        private readonly AuthService _auth;
        private readonly LoginAttemptsService _attempts;
        private string _currentCaptcha = "";

        public LoginForm()
        {
            var connStr = $"Data Source={Program.DatabasePath}";
            _attempts = new LoginAttemptsService(connStr);
            _auth = new AuthService(new UserRepository(connStr), _attempts, connStr);
            InitializeComponents();
            GenerateCaptcha();
        }

        private void InitializeComponents()
        {
            Text = "Авторизация";
            Width = 360;
            Height = 320;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lblLogin = new Label { Text = "Логин:", Left = 30, Top = 20, Width = 80 };
            txtLogin = new TextBox { Left = 120, Top = 18, Width = 190 };

            var lblPass = new Label { Text = "Пароль:", Left = 30, Top = 55, Width = 80 };
            txtPassword = new TextBox { Left = 120, Top = 53, Width = 190, UseSystemPasswordChar = true };

            pbCaptcha = new PictureBox { Left = 120, Top = 88, Width = 190, Height = 50, BorderStyle = BorderStyle.FixedSingle };
            pbCaptcha.Click += (_, _) => GenerateCaptcha();

            var lblCaptcha = new Label { Text = "Код:", Left = 30, Top = 150, Width = 80 };
            txtCaptcha = new TextBox { Left = 120, Top = 148, Width = 120 };
            var btnRefresh = new Button { Text = "⟳", Left = 248, Top = 147, Width = 32, Height = 25 };
            btnRefresh.Click += (_, _) => GenerateCaptcha();

            btnLogin = new Button { Text = "Войти", Left = 120, Top = 185, Width = 100 };
            btnLogin.Click += BtnLogin_Click;

            lnkRegister = new LinkLabel { Text = "Регистрация", Left = 230, Top = 188, Width = 80 };
            lnkRegister.LinkClicked += (_, _) =>
            {
                using var reg = new RegisterForm();
                reg.ShowDialog();
            };

            lblMessage = new Label { Left = 30, Top = 225, Width = 280, Height = 40, ForeColor = Color.Red };

            Controls.AddRange(new Control[] {
                lblLogin, txtLogin, lblPass, txtPassword,
                pbCaptcha, lblCaptcha, txtCaptcha, btnRefresh,
                btnLogin, lnkRegister, lblMessage
            });
        }

        private void GenerateCaptcha()
        {
            _currentCaptcha = CaptchaGenerator.GenerateCode(5);
            using var bmp = CaptchaGenerator.RenderImage(_currentCaptcha);
            pbCaptcha.Image?.Dispose();
            pbCaptcha.Image = new Bitmap(bmp);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            lblMessage.Text = "";
            var login = txtLogin.Text.Trim();
            var password = txtPassword.Text;
            var captchaInput = txtCaptcha.Text.Trim();

            if (_attempts.RequiresCaptcha(login) && string.IsNullOrEmpty(captchaInput))
            {
                lblMessage.Text = "Введите код CAPTCHA.";
                txtCaptcha.Focus();
                return;
            }

            var (success, error) = _auth.Login(login, password, captchaInput, _currentCaptcha);
            if (success)
            {
                var main = new MainForm();
                main.Show();
                Hide();
            }
            else
            {
                lblMessage.Text = error;
                GenerateCaptcha();
                txtCaptcha.Clear();
            }
        }
    }
}
