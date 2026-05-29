using System.Drawing;

namespace CinemaApp.Utilities
{
    public static class CaptchaGenerator
    {
        private static readonly Random Rng = new();

        public static string GenerateCode(int length = 5)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var code = new char[length];
            for (int i = 0; i < length; i++)
                code[i] = chars[Rng.Next(chars.Length)];
            return new string(code);
        }

        public static Bitmap RenderImage(string code, int width = 180, int height = 60)
        {
            var bmp = new Bitmap(width, height);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.FromArgb(240, 240, 240));

            using var font = new Font("Arial", 24, FontStyle.Bold | FontStyle.Italic);
            using var brush = new SolidBrush(Color.FromArgb(50, 50, 50));
            using var pen = new Pen(Color.FromArgb(180, 180, 180));

            for (int i = 0; i < 6; i++)
            {
                int x1 = Rng.Next(width), y1 = Rng.Next(height);
                int x2 = Rng.Next(width), y2 = Rng.Next(height);
                g.DrawLine(pen, x1, y1, x2, y2);
            }

            for (int i = 0; i < 30; i++)
            {
                int x = Rng.Next(width), y = Rng.Next(height);
                bmp.SetPixel(x, y, Color.FromArgb(Rng.Next(100, 200), Rng.Next(100, 200), Rng.Next(100, 200)));
            }

            for (int i = 0; i < code.Length; i++)
            {
                float x = 10 + i * 30 + Rng.Next(-5, 5);
                float y = 10 + Rng.Next(-5, 5);
                float angle = Rng.Next(-20, 20);
                var state = g.Save();
                g.TranslateTransform(x, y);
                g.RotateTransform(angle);
                g.DrawString(code[i].ToString(), font, brush, 0, 0);
                g.Restore(state);
            }

            return bmp;
        }
    }
}
