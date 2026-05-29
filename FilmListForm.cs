using CinemaApp.Repositories;

namespace CinemaApp.UI
{
    public class FilmListForm : Form
    {
        private DataGridView dgv = null!;
        private Button btnAdd = null!;
        private Button btnEdit = null!;
        private Button btnDelete = null!;
        private TextBox txtSearch = null!;
        private NumericUpDown nudMinRating = null!;
        private Button btnSearch = null!;
        private readonly FilmRepository _repo;

        public FilmListForm()
        {
            _repo = new FilmRepository($"Data Source={Program.DatabasePath}");
            InitializeComponents();
            LoadFilms();
        }

        private void InitializeComponents()
        {
            Text = "Управление фильмами";
            Width = 900;
            Height = 600;
            MinimumSize = new Size(700, 400);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(245, 247, 251);

            var topBar = new Panel { Height = 56, Dock = DockStyle.Top, BackColor = Color.White };
            topBar.Controls.Add(new Label
            {
                Text = "Фильмы", Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(16, 14), AutoSize = true
            });
            Controls.Add(topBar);

            var toolBar = new Panel { Height = 48, Dock = DockStyle.Top, BackColor = Color.FromArgb(249, 250, 251) };

            txtSearch = new TextBox
            {
                PlaceholderText = "Название фильма...",
                Width = 200, Height = 30,
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(16, 10)
            };

            nudMinRating = new NumericUpDown
            {
                Width = 70, Height = 30,
                Font = new Font("Segoe UI", 9),
                Minimum = 0, Maximum = 10, DecimalPlaces = 1,
                Location = new Point(txtSearch.Right + 8, 10)
            };

            btnSearch = new Button
            {
                Text = "Поиск", FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(238, 242, 255),
                ForeColor = Color.FromArgb(30, 64, 175),
                Font = new Font("Segoe UI", 9),
                Size = new Size(70, 30), Cursor = Cursors.Hand,
                Location = new Point(nudMinRating.Right + 8, 10)
            };
            btnSearch.FlatAppearance.BorderSize = 1;
            btnSearch.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 210);
            btnSearch.Click += BtnSearch_Click;

            var btnClear = new Button
            {
                Text = "Сброс", FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(107, 114, 128),
                Font = new Font("Segoe UI", 9),
                Size = new Size(70, 30), Cursor = Cursors.Hand,
                Location = new Point(btnSearch.Right + 4, 10)
            };
            btnClear.FlatAppearance.BorderSize = 1;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 210);
            btnClear.Click += (_, _) => { txtSearch.Clear(); nudMinRating.Value = 0; LoadFilms(); };

            btnAdd = new Button
            {
                Text = "+ Добавить", FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(110, 32), Cursor = Cursors.Hand
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Button
            {
                Text = "✏ Изменить", FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(15, 23, 42),
                Font = new Font("Segoe UI", 9),
                Size = new Size(100, 32), Cursor = Cursors.Hand,
                Enabled = false
            };
            btnEdit.FlatAppearance.BorderSize = 1;
            btnEdit.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 210);
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Button
            {
                Text = "✕ Удалить", FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(220, 38, 38),
                Font = new Font("Segoe UI", 9),
                Size = new Size(100, 32), Cursor = Cursors.Hand,
                Enabled = false
            };
            btnDelete.FlatAppearance.BorderSize = 1;
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(220, 38, 38);
            btnDelete.Click += BtnDelete_Click;

            toolBar.Resize += (_, _) =>
            {
                btnAdd.Location = new Point(toolBar.Width - 340, 8);
                btnEdit.Location = new Point(toolBar.Width - 232, 8);
                btnDelete.Location = new Point(toolBar.Width - 124, 8);
            };
            toolBar.Controls.AddRange(new Control[] { txtSearch, nudMinRating, btnSearch, btnClear, btnAdd, btnEdit, btnDelete });
            Controls.Add(toolBar);

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, Font = new Font("Segoe UI", 9),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                MultiSelect = false
            };
            dgv.CellPainting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.CellStyle is null) return;
                if (e.RowIndex % 2 == 1) e.CellStyle.BackColor = Color.FromArgb(248, 250, 252);
            };
            dgv.SelectionChanged += (_, _) =>
            {
                bool hasSelection = dgv.CurrentRow != null;
                btnEdit.Enabled = hasSelection;
                btnDelete.Enabled = hasSelection;
            };
            dgv.CellDoubleClick += (_, _) => BtnEdit_Click(null!, EventArgs.Empty);

            Controls.Add(dgv);

            var statusBar = new Panel { Height = 32, Dock = DockStyle.Bottom, BackColor = Color.FromArgb(249, 250, 251) };
            var lblStatus = new Label
            {
                Text = "Дважды кликните по строке для редактирования",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(156, 163, 175),
                Location = new Point(16, 8), AutoSize = true
            };
            statusBar.Controls.Add(lblStatus);
            Controls.Add(statusBar);
        }

        private void LoadFilms()
        {
            dgv.DataSource = null;
            dgv.DataSource = _repo.GetAll();
            if (dgv.Columns.Contains("IsActive"))
                dgv.Columns["IsActive"]!.Visible = false;
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var form = new FilmEditForm(_repo);
            if (form.ShowDialog() == DialogResult.OK)
                LoadFilms();
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is FilmDto film)
            {
                using var form = new FilmEditForm(_repo, film);
                if (form.ShowDialog() == DialogResult.OK)
                    LoadFilms();
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is FilmDto film)
            {
                var confirm = MessageBox.Show(
                    $"Удалить фильм \"{film.Title}\"?\nЭто действие можно отменить через администрирование.",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    _repo.Delete(film.Id);
                    LoadFilms();
                }
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            var title = txtSearch.Text.Trim();
            double? minRating = nudMinRating.Value > 0 ? (double)nudMinRating.Value : null;
            dgv.DataSource = string.IsNullOrEmpty(title) && minRating == null
                ? _repo.GetAll()
                : _repo.Search(string.IsNullOrEmpty(title) ? null : title, minRating);
        }
    }
}