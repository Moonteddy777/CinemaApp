using CinemaApp.Repositories;

namespace CinemaApp.UI
{
    public class FilmEditForm : Form
    {
        private TextBox txtTitle = null!;
        private TextBox txtGenre = null!;
        private NumericUpDown nudDuration = null!;
        private NumericUpDown nudRating = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;
        private Label lblMessage = null!;

        private readonly FilmRepository _repo;
        private readonly FilmDto? _existing;

        public FilmEditForm(FilmRepository repo, FilmDto? existing = null)
        {
            _repo = repo;
            _existing = existing;
            InitializeComponents();
            if (existing != null) LoadData(existing);
        }

        private void InitializeComponents()
        {
            Text = _existing == null ? "Добавление фильма" : "Редактирование фильма";
            Width = 440;
            Height = 320;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            var titleLabel = new Label
            {
                Text = _existing == null ? "Новый фильм" : "Редактировать фильм",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(24, 16), AutoSize = true
            };
            Controls.Add(titleLabel);

            var line = new Panel
            {
                Width = 380, Height = 1,
                BackColor = Color.FromArgb(230, 232, 236),
                Location = new Point(24, 48)
            };
            Controls.Add(line);

            int labelX = 24, fieldX = 140, fieldW = 220, rowH = 32, startY = 64;

            Controls.Add(new Label
            {
                Text = "Название:", Font = new Font("Segoe UI", 9),
                Location = new Point(labelX, startY + 0 * rowH + 4), AutoSize = true
            });
            txtTitle = new TextBox
            {
                Font = new Font("Segoe UI", 9), BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(fieldX, startY + 0 * rowH), Width = fieldW
            };

            Controls.Add(new Label
            {
                Text = "Жанр:", Font = new Font("Segoe UI", 9),
                Location = new Point(labelX, startY + 1 * rowH + 4), AutoSize = true
            });
            txtGenre = new TextBox
            {
                Font = new Font("Segoe UI", 9), BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(fieldX, startY + 1 * rowH), Width = fieldW
            };

            Controls.Add(new Label
            {
                Text = "Длит. (мин):", Font = new Font("Segoe UI", 9),
                Location = new Point(labelX, startY + 2 * rowH + 4), AutoSize = true
            });
            nudDuration = new NumericUpDown
            {
                Font = new Font("Segoe UI", 9),
                Location = new Point(fieldX, startY + 2 * rowH), Width = 100,
                Minimum = 1, Maximum = 600
            };

            Controls.Add(new Label
            {
                Text = "Рейтинг:", Font = new Font("Segoe UI", 9),
                Location = new Point(labelX, startY + 3 * rowH + 4), AutoSize = true
            });
            nudRating = new NumericUpDown
            {
                Font = new Font("Segoe UI", 9),
                Location = new Point(fieldX, startY + 3 * rowH), Width = 100,
                Minimum = 0, Maximum = 10, DecimalPlaces = 1
            };

            btnSave = new Button
            {
                Text = "Сохранить", FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(100, 34), Cursor = Cursors.Hand,
                Location = new Point(fieldX, startY + 4 * rowH + 8)
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Отмена", FlatStyle = FlatStyle.Flat,
                BackColor = Color.White, ForeColor = Color.FromArgb(107, 114, 128),
                Font = new Font("Segoe UI", 9),
                Size = new Size(100, 34), Cursor = Cursors.Hand,
                Location = new Point(fieldX + 110, startY + 4 * rowH + 8)
            };
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 210);
            btnCancel.Click += (_, _) => Close();

            lblMessage = new Label
            {
                Font = new Font("Segoe UI", 8), ForeColor = Color.FromArgb(220, 38, 38),
                Location = new Point(24, startY + 5 * rowH + 12),
                Width = 380, Height = 20
            };

            Controls.AddRange(new Control[] {
                txtTitle, txtGenre, nudDuration, nudRating,
                btnSave, btnCancel, lblMessage
            });
        }

        private void LoadData(FilmDto film)
        {
            txtTitle.Text = film.Title;
            txtGenre.Text = film.Genre ?? "";
            if (film.DurationMinutes.HasValue) nudDuration.Value = film.DurationMinutes.Value;
            if (film.Rating.HasValue) nudRating.Value = (decimal)film.Rating.Value;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            lblMessage.Text = "";
            var title = txtTitle.Text.Trim();
            if (string.IsNullOrEmpty(title))
            {
                lblMessage.Text = "Название обязательно.";
                txtTitle.Focus();
                return;
            }
            if (title.Length > 200)
            {
                lblMessage.Text = "Название не должно превышать 200 символов.";
                txtTitle.Focus();
                return;
            }

            var film = new FilmDto
            {
                Id = _existing?.Id ?? 0,
                Title = title,
                Genre = string.IsNullOrWhiteSpace(txtGenre.Text) ? null : txtGenre.Text.Trim(),
                DurationMinutes = (int)nudDuration.Value,
                Rating = (double)nudRating.Value
            };

            try
            {
                if (_existing == null)
                    _repo.Add(film);
                else
                    _repo.Update(film);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Ошибка: " + ex.Message;
            }
        }
    }
}