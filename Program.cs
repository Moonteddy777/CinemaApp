using System.IO;

namespace CinemaApp
{
    internal static class Program
    {
        public static string AppDirectory => AppDomain.CurrentDomain.BaseDirectory;
        public static string DatabasePath => Path.Combine(AppDirectory, "cinema.db");

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                DatabaseInitializer.Initialize(DatabasePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка инициализации базы данных:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new UI.LoginForm());
        }
    }
}
