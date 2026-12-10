using Microsoft.Data.SqlClient;

namespace Tour_Booking
{
    public class ReportForm : Form
    {
        private readonly Button btnStart = new() { Text = "Generate", AutoSize = true };
        private readonly Button btnCancel = new() { Text = "Cancel", AutoSize = true, Enabled = false };
        private readonly Button btnSend = new() { Text = "Send to office", AutoSize = true, Enabled = false };
        private readonly ProgressBar bar = new() { Width = 180 };
        private readonly Label lblStatus = new() { Text = "Ready", Dock = DockStyle.Bottom, Height = 30 };
        private readonly TextBox txtReport = new() { Multiline = true, ReadOnly = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical };
        private CancellationTokenSource? cts;
        private string summary = "";

        public ReportForm()
        {
            Text = "Tour Report";
            ClientSize = new Size(640, 400);
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
            top.Controls.AddRange(new Control[] { btnStart, btnCancel, btnSend, bar });
            Controls.Add(txtReport);
            Controls.Add(top);
            Controls.Add(lblStatus);

            btnStart.Click += async (s, e) => await GenerateAsync();
            btnCancel.Click += (s, e) => cts?.Cancel();
            btnSend.Click += (s, e) => new ClientForm(summary).Show();
            FormClosing += (s, e) => cts?.Cancel();
        }

        private async Task GenerateAsync()
        {
            var source = cts = new CancellationTokenSource();
            btnStart.Enabled = btnSend.Enabled = false;
            btnCancel.Enabled = true;
            bar.Value = 0;
            txtReport.Clear();
            lblStatus.Text = "Processing...";
            // Progress<T> runs this on the UI thread
            var progress = new Progress<int>(p => { bar.Value = p; lblStatus.Text = $"In progress... {p}%"; });
            try
            {
                // Step 2: the weather API call
                string weather;
                try
                {
                    Weather w = await WeatherService.GetCurrentAsync();
                    weather = $"{w.City} {w.TempC:0}°C, {w.Condition}";
                }
                catch (Exception ex) { weather = "weather unavailable: " + ex.Message; }

                // Step 1: heavy work on a worker thread, so the window never freezes
                var (text, count) = await Task.Run(() => BuildReport(progress, source.Token), source.Token);

                txtReport.Text = "Weather: " + weather + Environment.NewLine + text;
                summary = $"Tour report: {count} programs. Weather: {weather}";
                btnSend.Enabled = true;
                SaveOnNewThread(txtReport.Text);
            }
            catch (OperationCanceledException) { lblStatus.Text = "Cancelled"; }
            catch (Exception ex) { lblStatus.Text = "Failed: " + ex.Message; }
            finally
            {
                btnStart.Enabled = true;
                btnCancel.Enabled = false;
                source.Dispose();
                cts = null;
            }
        }

        private static (string, int) BuildReport(IProgress<int> progress, CancellationToken token)
        {
            var rows = new List<(string Name, decimal Price)>();
            using (var con = new SqlConnection(DbHelper.ConnectionString))
            using (var cmd = new SqlCommand("SELECT ProgramName, ISNULL(Price, 0) FROM Programs", con))
            {
                con.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) rows.Add((reader.GetString(0), Convert.ToDecimal(reader.GetValue(1))));
            }

            var lines = new List<string>();   // shared by the threads below
            decimal total = 0;                // shared by the threads below
            object gate = new();
            var options = new ParallelOptions { MaxDegreeOfParallelism = 2, CancellationToken = token };

            Parallel.ForEach(rows, options, row =>
            {
                token.WaitHandle.WaitOne(600);   // demo pause, so progress and Cancel are visible
                token.ThrowIfCancellationRequested();
                lock (gate)                      // prevents a race condition
                {
                    lines.Add($"{row.Name}: {row.Price:0.00}");
                    total += row.Price;
                    progress.Report(lines.Count * 100 / rows.Count);
                }
            });

            lines.Add($"Programs: {rows.Count}, total of prices: {total:0.00}");
            return (string.Join(Environment.NewLine, lines), rows.Count);
        }

        private void SaveOnNewThread(string text)
        {
            var worker = new Thread(() =>
            {
                string result;
                try
                {
                    string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "TourReport.txt");
                    File.WriteAllText(path, text);
                    result = "Completed. Saved to " + path;
                }
                catch (Exception ex) { result = "Completed, but not saved: " + ex.Message; }

                if (IsHandleCreated && !IsDisposed) BeginInvoke(() => lblStatus.Text = result);
            }) { IsBackground = true };
            worker.Start();
        }
    }
}
