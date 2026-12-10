using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Text.Json;

namespace Tour_Booking
{
    internal sealed record Weather(string City, string Country, double TempC, string Condition, string IconUrl);

    // ---------- The API call ----------
    internal static class WeatherService
    {
        private const string Url =
            "https://api.weatherapi.com/v1/current.json?key=c2808e08d48c4a6088b223527260912&q=cairo";

        private static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(10) };

        public static async Task<Weather> GetCurrentAsync() => Parse(await Client.GetStringAsync(Url));

        // The icon address comes back inside the response, without "https:"
        public static Task<byte[]> GetIconAsync(string iconUrl) => Client.GetByteArrayAsync(iconUrl);

        public static Weather Parse(string json)
        {
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement location = doc.RootElement.GetProperty("location");
            JsonElement current = doc.RootElement.GetProperty("current");
            JsonElement condition = current.GetProperty("condition");

            return new Weather(
                location.GetProperty("name").GetString() ?? "",
                location.GetProperty("country").GetString() ?? "",
                current.GetProperty("temp_c").GetDouble(),
                condition.GetProperty("text").GetString() ?? "",
                "https:" + condition.GetProperty("icon").GetString());
        }
    }

    // ---------- The card on the screen ----------
    internal sealed class WeatherCard : Control
    {
        private Weather? _weather;
        private Image? _icon;
        private string _message = "Loading weather...";

        private WeatherCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        // Puts the card in the top-right corner of a panel and loads the weather
        public static void AddTo(Control parent)
        {
            float scale = parent.DeviceDpi / 96f;
            var card = new WeatherCard
            {
                Size = new Size((int)(220 * scale), (int)(116 * scale)),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            card.Location = new Point(parent.ClientSize.Width - card.Width - (int)(16 * scale), (int)(16 * scale));
            parent.Controls.Add(card);
            _ = card.LoadAsync();
        }

        private async Task LoadAsync()
        {
            try
            {
                _weather = await WeatherService.GetCurrentAsync();
                Invalidate();

                byte[] bytes = await WeatherService.GetIconAsync(_weather.IconUrl);
                using var stream = new MemoryStream(bytes);
                using var image = Image.FromStream(stream);
                _icon = new Bitmap(image);
            }
            catch (Exception)
            {
                // No internet or a bad response must never stop the app
                _message = "Weather unavailable";
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.ScaleTransform(DeviceDpi / 96f, DeviceDpi / 96f);

            using GraphicsPath shape = RoundedRectangle(new Rectangle(0, 0, 219, 115), 16);
            using var background = new SolidBrush(Color.FromArgb(210, 40, 40, 40));
            g.FillPath(background, shape);

            using var cityFont = new Font("Segoe UI Semibold", 14, GraphicsUnit.Pixel);
            using var tempFont = new Font("Segoe UI Semibold", 38, GraphicsUnit.Pixel);
            using var textFont = new Font("Segoe UI", 13, GraphicsUnit.Pixel);
            using var sunset = new SolidBrush(Color.FromArgb(255, 190, 92));

            if (_weather is null)
            {
                g.DrawString(_message, cityFont, Brushes.White, 16, 48);
                return;
            }

            string temperature = _weather.TempC.ToString("0", CultureInfo.InvariantCulture) + "°C";
            g.DrawString($"{_weather.City}, {_weather.Country}", cityFont, Brushes.White, 14, 10);
            g.DrawString(temperature, tempFont, sunset, 10, 28);
            g.DrawString(_weather.Condition, textFont, Brushes.Gainsboro, new RectangleF(14, 78, 196, 36));

            if (_icon is not null)
                g.DrawImage(_icon, new Rectangle(140, 20, 64, 64));
        }

        private static GraphicsPath RoundedRectangle(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _icon?.Dispose();
            base.Dispose(disposing);
        }
    }
}
