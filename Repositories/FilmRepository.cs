using Microsoft.Data.Sqlite;

namespace CinemaApp.Repositories
{
    public class FilmDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Genre { get; set; }
        public int? DurationMinutes { get; set; }
        public double? Rating { get; set; }
        public bool IsActive { get; set; }
    }

    public class FilmRepository
    {
        private readonly string _connectionString;

        public FilmRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<FilmDto> GetAll()
        {
            var result = new List<FilmDto>();
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Title, Genre, DurationMinutes, Rating, IsActive FROM Films ORDER BY Id;";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new FilmDto
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Genre = reader.IsDBNull(2) ? null : reader.GetString(2),
                    DurationMinutes = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                    Rating = reader.IsDBNull(4) ? null : reader.GetDouble(4),
                    IsActive = reader.GetBoolean(5)
                });
            }
            return result;
        }

        public FilmDto? GetById(int id)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Title, Genre, DurationMinutes, Rating, IsActive FROM Films WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;
            return new FilmDto
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Genre = reader.IsDBNull(2) ? null : reader.GetString(2),
                DurationMinutes = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                Rating = reader.IsDBNull(4) ? null : reader.GetDouble(4),
                IsActive = reader.GetBoolean(5)
            };
        }

        public void Add(FilmDto film)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Films (Title, Genre, DurationMinutes, Rating, IsActive) VALUES (@title, @genre, @duration, @rating, 1);";
            cmd.Parameters.AddWithValue("@title", film.Title);
            cmd.Parameters.AddWithValue("@genre", (object?)film.Genre ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@duration", (object?)film.DurationMinutes ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@rating", (object?)film.Rating ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public void Update(FilmDto film)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"UPDATE Films SET Title = @title, Genre = @genre, DurationMinutes = @duration, Rating = @rating WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@title", film.Title);
            cmd.Parameters.AddWithValue("@genre", (object?)film.Genre ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@duration", (object?)film.DurationMinutes ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@rating", (object?)film.Rating ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id", film.Id);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Films SET IsActive = 0 WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public List<FilmDto> Search(string? title, double? minRating)
        {
            var result = new List<FilmDto>();
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            var sql = "SELECT Id, Title, Genre, DurationMinutes, Rating, IsActive FROM Films WHERE IsActive = 1";
            if (!string.IsNullOrEmpty(title))
            {
                sql += " AND Title LIKE @title";
                cmd.Parameters.AddWithValue("@title", $"%{title}%");
            }
            if (minRating.HasValue)
            {
                sql += " AND Rating >= @rating";
                cmd.Parameters.AddWithValue("@rating", minRating.Value);
            }
            sql += " ORDER BY Id;";
            cmd.CommandText = sql;
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new FilmDto
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Genre = reader.IsDBNull(2) ? null : reader.GetString(2),
                    DurationMinutes = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                    Rating = reader.IsDBNull(4) ? null : reader.GetDouble(4),
                    IsActive = reader.GetBoolean(5)
                });
            }
            return result;
        }
    }
}
