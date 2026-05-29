using CinemaApp.Repositories;

namespace CinemaApp.UI
{
    public class MainForm : Form
    {
        private Panel topBar = null!;
        private Panel avatarPanel = null!;
        private Label lblUserName = null!;
        private Label lblUserRole = null!;
        private Button btnLogout = null!;

        private Panel sidebar = null!;

        private Panel outer = null!;
        private Panel statsRow = null!;
        private Panel bottomRow = null!;
        private Panel cardsPanel = null!;
        private Panel sessionsPanel = null!;
        private Panel quickPanel = null!;
        private Panel miniHallPanel = null!;

        private Panel statusBar = null!;
        private Label lblStatus = null!;
        private Label lblClock = null!;
        private System.Windows.Forms.Timer clockTimer = null!;

        private Label quickTitle = null!;
        private Button btnMyTicketsQuick = null!;
        private Button btnBuyTickets = null!;
        private FlowLayoutPanel sessionsFlow = null!;

        private readonly string _connStr;

        public MainForm()
        {
            _connStr = $"Data Source={Program.DatabasePath}";
            Width = 1280;
            Height = 800;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 600);
            BackColor = Color.FromArgb(245, 247, 251);

            CreateTopBar();
            CreateSidebar();
            CreateContentArea();
            CreateStatusBar();

            clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            clockTimer.Tick += (_, _) => lblClock.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            clockTimer.Start();
            lblClock.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

            Resize += (_, _) => LayoutForm();
            Shown += (_, _) => LayoutForm();
            FormClosed += (_, _) => Application.Exit();
        }

        private void LayoutForm()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            topBar.Size = new Size(w, 64);
            topBar.Location = new Point(0, 0);

            sidebar.Size = new Size(220, h - 108);
            sidebar.Location = new Point(0, 64);

            statusBar.Size = new Size(w, 44);
            statusBar.Location = new Point(0, h - 44);

            outer.Size = new Size(w - 220, h - 108);
            outer.Location = new Point(220, 64);

            statsRow.Size = new Size(outer.Width - 24, 90);
            statsRow.Location = new Point(12, 6);

            LayoutCards();

            int bh = outer.Height - 102;
            if (bh < 50) bh = 50;
            bottomRow.Size = new Size(outer.Width - 24, bh);
            bottomRow.Location = new Point(12, 102);

            int sw = bottomRow.Width - 312;
            if (sw < 200) sw = 200;
            sessionsPanel.Size = new Size(sw, bh);
            sessionsPanel.Location = new Point(0, 0);

            quickPanel.Size = new Size(300, bh);
            quickPanel.Location = new Point(sw + 12, 0);

            LayoutSessionsPanel();
            LayoutQuickPanel();

            lblClock.Location = new Point(statusBar.Width - 180, 12);
            lblStatus.Location = new Point(20, 12);

            UpdateTopBar();
            UpdateSidebarVersion();
        }

        private void CreateTopBar()
        {
            topBar = new Panel { BackColor = Color.White };

            var logo = new Panel { Size = new Size(40, 40), Location = new Point(20, 12), BackColor = Color.FromArgb(37, 99, 235) };
            logo.Paint += (s, e) =>
            {
                using var b = new SolidBrush(Color.White);
                using var f = new Font("Arial", 14, FontStyle.Bold);
                e.Graphics.DrawString("C", f, b, 7, 7);
            };

            topBar.Controls.Add(new Label
            {
                Text = "Cinema Manager", Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 64, 175), Location = new Point(70, 10), AutoSize = true
            });
            topBar.Controls.Add(new Label
            {
                Text = "Кинотеатр — просмотр", Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(107, 114, 128), Location = new Point(70, 30), AutoSize = true
            });

            avatarPanel = new Panel { Size = new Size(36, 36), BackColor = Color.FromArgb(230, 238, 252) };
            avatarPanel.Paint += (s, e) =>
            {
                var name = Utilities.CurrentUser.FullName ?? Utilities.CurrentUser.Login;
                var initials = name.Length >= 2 ? name[..2].ToUpper() : name.ToUpper();
                using var b = new SolidBrush(Color.FromArgb(37, 99, 235));
                using var f = new Font("Segoe UI", 10, FontStyle.Bold);
                e.Graphics.DrawString(initials, f, b, 5, 6);
            };

            lblUserName = new Label { Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), AutoSize = true };
            lblUserRole = new Label { Font = new Font("Segoe UI", 8), ForeColor = Color.FromArgb(107, 114, 128), AutoSize = true };
            lblUserName.Text = Utilities.CurrentUser.FullName ?? Utilities.CurrentUser.Login;
            lblUserRole.Text = Utilities.CurrentUser.RoleName ?? "";

            btnLogout = new Button
            {
                Text = "Выход", FlatStyle = FlatStyle.Flat, BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(107, 114, 128), Font = new Font("Segoe UI", 9),
                Size = new Size(70, 32), Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 1;
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(220, 220, 225);
            btnLogout.Click += (_, _) => { clockTimer.Stop(); new LoginForm().Show(); Close(); };

            topBar.Controls.AddRange(new Control[] { logo, avatarPanel, lblUserName, lblUserRole, btnLogout });
            Controls.Add(topBar);
        }

        private void UpdateTopBar()
        {
            avatarPanel.Location = new Point(topBar.Width - 180, 14);
            lblUserName.Location = new Point(avatarPanel.Left - 150, 8);
            lblUserRole.Location = new Point(avatarPanel.Left - 150, 24);
            btnLogout.Location = new Point(avatarPanel.Left + 50, 16);
        }

        private void CreateSidebar()
        {
            sidebar = new Panel { BackColor = Color.White };

            string[][] items = {
                new[] { "Dashboard", "D" }, new[] { "Сеансы", "С" },
                new[] { "Мои билеты", "МБ" }, new[] { "Профиль", "П" },
                new[] { "Фильмы", "Ф" }
            };
            EventHandler[] actions = {
                (_, _) => { }, (_, _) => { },
                (_, _) => MessageBox.Show("Мои билеты"), (_, _) => { },
                (_, _) => new FilmListForm().ShowDialog()
            };

            for (int i = 0; i < items.Length; i++)
            {
                var btn = new Button
                {
                    Text = $"  {items[i][1]}  {items[i][0]}",
                    FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 },
                    BackColor = Color.Transparent, ForeColor = Color.FromArgb(15, 23, 42),
                    Font = new Font("Segoe UI", 10), TextAlign = ContentAlignment.MiddleLeft,
                    Width = 220, Height = 44, Top = 8 + i * 44,
                    Cursor = Cursors.Hand, Padding = new Padding(12, 0, 0, 0)
                };
                btn.Click += actions[i];
                sidebar.Controls.Add(btn);
            }

            sidebar.Controls.Add(new Label
            {
                Text = "v1.0 • demo", ForeColor = Color.FromArgb(107, 114, 128),
                Font = new Font("Segoe UI", 8), Height = 20,
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0)
            });

            Controls.Add(sidebar);
        }

        private void UpdateSidebarVersion()
        {
            foreach (Control c in sidebar.Controls)
                if (c is Label lbl && lbl.Text.StartsWith("v1.0"))
                    lbl.Location = new Point(0, sidebar.Height - 20);
        }

        private void CreateContentArea()
        {
            outer = new Panel { BackColor = Color.Transparent };

            statsRow = new Panel { BackColor = Color.Transparent };
            outer.Controls.Add(statsRow);

            CreateStatsCards();

            bottomRow = new Panel { BackColor = Color.Transparent };
            outer.Controls.Add(bottomRow);

            CreateSessionsPanel();
            CreateQuickPanel();

            Controls.Add(outer);
        }

        private void CreateStatsCards()
        {
            cardsPanel = new Panel { BackColor = Color.Transparent };

            string[] titles = { "Сегодняшние сеансы", "Ваши активные билеты", "Ближайший сеанс" };
            string[] values = { "8", "2", "Сегодня, 18:00" };
            Color[] accents = { Color.FromArgb(37, 99, 235), Color.FromArgb(16, 185, 129), Color.FromArgb(245, 158, 11) };

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                var card = new Panel { Height = 80, BackColor = Color.FromArgb(248, 250, 252) };
                card.Controls.Add(new Panel { Width = 4, Height = 80, BackColor = accents[idx], Location = new Point(0, 0) });
                card.Controls.Add(new Label { Text = titles[idx], Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(107, 114, 128), Location = new Point(16, 12), AutoSize = true });
                card.Controls.Add(new Label { Text = values[idx], Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(16, 36), AutoSize = true });
                cardsPanel.Controls.Add(card);
            }

            statsRow.Controls.Add(cardsPanel);
        }

        private void LayoutCards()
        {
            int count = cardsPanel.Controls.Count;
            if (count == 0) return;
            int w = (statsRow.Width - (count - 1) * 10) / count;
            if (w < 100) w = 100;
            for (int i = 0; i < count; i++)
            {
                cardsPanel.Controls[i].Width = w;
                cardsPanel.Controls[i].Left = i * (w + 10);
            }
        }

        private void CreateSessionsPanel()
        {
            sessionsPanel = new Panel { BackColor = Color.White };

            var hdr = new Panel { BackColor = Color.White };
            hdr.Controls.Add(new Label
            {
                Text = "Сеансы", Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(16, 12), AutoSize = true
            });
            sessionsPanel.Controls.Add(hdr);

            sessionsFlow = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.White
            };

            var data = new[] {
                ("Чудеса на красной улице", "Зал 1", "26.05.2026 12:00", "8.00 ₽", "24"),
                ("Ночной сеанс: Тени", "Зал 2", "26.05.2026 14:30", "10.50 ₽", "12"),
                ("Комедия выходного дня", "Зал 1", "26.05.2026 16:00", "7.00 ₽", "32"),
                ("Анимация для детей", "Зал 3", "26.05.2026 18:00", "6.50 ₽", "40"),
                ("Фильм-детектив", "VIP зал", "26.05.2026 20:30", "12.00 ₽", "5")
            };

            sessionsFlow.Resize += (_, _) =>
            {
                int cw = sessionsFlow.Width - 16;
                foreach (Control c in sessionsFlow.Controls)
                    if (c is Panel p)
                    {
                        p.Width = cw;
                        foreach (Control cc in p.Controls)
                            if (cc is Button b) b.Left = p.Width - 100;
                    }
            };

            foreach (var s in data)
            {
                var card = new Panel { Height = 80, BackColor = Color.FromArgb(249, 250, 251) };

                var buyBtn = new Button
                {
                    Text = "Купить", FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Size = new Size(80, 36), Cursor = Cursors.Hand
                };
                buyBtn.FlatAppearance.BorderSize = 0;
                buyBtn.Click += (_, _) => MessageBox.Show($"Покупка: {s.Item1}", "Билеты");

                card.Controls.Add(new Label
                {
                    Text = s.Item1, Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.FromArgb(15, 23, 42),
                    Location = new Point(16, 12), AutoSize = true
                });
                card.Controls.Add(new Label
                {
                    Text = $"{s.Item2}  •  {s.Item3}  •  {s.Item4}  •  {s.Item5} мест",
                    Font = new Font("Segoe UI", 9),
                    ForeColor = Color.FromArgb(107, 114, 128),
                    Location = new Point(16, 36), AutoSize = true
                });
                card.Controls.Add(buyBtn);

                sessionsFlow.Controls.Add(card);
            }

            sessionsPanel.Controls.Add(sessionsFlow);
            bottomRow.Controls.Add(sessionsPanel);
        }

        private void LayoutSessionsPanel()
        {
            foreach (Control c in sessionsPanel.Controls)
                if (c is Panel p && p.Controls.Count > 0 && p.Controls[0] is Label lbl && lbl.Text == "Сеансы")
                {
                    p.Size = new Size(sessionsPanel.Width, 48);
                    p.Location = new Point(0, 0);
                }

            sessionsFlow.Size = new Size(sessionsPanel.Width, sessionsPanel.Height - 48);
            sessionsFlow.Location = new Point(0, 48);
        }

        private void CreateQuickPanel()
        {
            quickPanel = new Panel { BackColor = Color.White, Padding = new Padding(16) };

            quickTitle = new Label { Text = "Быстрый доступ", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(107, 114, 128), AutoSize = true };

            btnMyTicketsQuick = new Button
            {
                Text = "Мои билеты", FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Height = 40, Cursor = Cursors.Hand
            };
            btnMyTicketsQuick.Click += (_, _) => MessageBox.Show("Мои билеты");

            btnBuyTickets = new Button
            {
                Text = "Купить билеты", FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Height = 40, Cursor = Cursors.Hand,
                Enabled = Utilities.CurrentUser.RoleName is "admin" or "operator"
            };
            btnBuyTickets.Click += (_, _) => MessageBox.Show("Покупка билетов");

            miniHallPanel = new Panel { Height = 130, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            miniHallPanel.Paint += MiniHallPanel_Paint;

            quickPanel.Controls.Add(quickTitle);
            quickPanel.Controls.Add(btnMyTicketsQuick);
            quickPanel.Controls.Add(btnBuyTickets);
            quickPanel.Controls.Add(miniHallPanel);

            bottomRow.Controls.Add(quickPanel);
        }

        private void LayoutQuickPanel()
        {
            int w = Math.Max(0, quickPanel.Width - 32);
            quickTitle.Location = new Point(16, 16);
            btnMyTicketsQuick.Location = new Point(16, quickTitle.Bottom + 16);
            btnMyTicketsQuick.Width = w;
            btnBuyTickets.Location = new Point(16, btnMyTicketsQuick.Bottom + 10);
            btnBuyTickets.Width = w;
            miniHallPanel.Location = new Point(16, btnBuyTickets.Bottom + 26);
            miniHallPanel.Width = w;
        }

        private void MiniHallPanel_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            int cols = 8, rows = 5, size = 14, gap = 4;
            int tw = cols * (size + gap) - gap, th = rows * (size + gap) - gap;
            int sx = (miniHallPanel.Width - tw) / 2, sy = (miniHallPanel.Height - th) / 2;

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    int idx = r * cols + c;
                    Color color = idx is 2 or 7 or 13 ? Color.FromArgb(30, 41, 59)
                        : idx == 10 ? Color.FromArgb(245, 158, 11)
                        : Color.FromArgb(230, 240, 255);
                    using var b = new SolidBrush(color);
                    g.FillRectangle(b, sx + c * (size + gap), sy + r * (size + gap), size, size);
                }
        }

        private void CreateStatusBar()
        {
            statusBar = new Panel { BackColor = Color.White };
            lblStatus = new Label { Text = "Готово", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(107, 114, 128), AutoSize = true };
            lblClock = new Label { Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(107, 114, 128), AutoSize = true };
            statusBar.Controls.AddRange(new Control[] { lblStatus, lblClock });
            Controls.Add(statusBar);
        }
    }
}