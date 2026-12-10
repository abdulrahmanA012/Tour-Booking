using System.Net;
using System.Net.Sockets;
using Tour_Booking;

namespace TourServer
{
    public class ServerForm : Form
    {
        private sealed record Connection(TcpClient Tcp, string Name)
        {
            public SemaphoreSlim WriteLock { get; } = new(1, 1);   // no mixed-up writes
        }

        private readonly TextBox txtPort = new() { Text = "5000", Width = 60 };
        private readonly Button btnStart = new() { Text = "Start", AutoSize = true };
        private readonly Button btnStop = new() { Text = "Stop", AutoSize = true, Enabled = false };
        private readonly Label lblStatus = new() { Text = "Server Stopped", AutoSize = true };
        private readonly ListBox lstClients = new() { Dock = DockStyle.Left, Width = 130 };
        private readonly ListBox lstLog = new() { Dock = DockStyle.Fill, HorizontalScrollbar = true };
        private readonly TextBox txtMessage = new() { Width = 480 };
        private readonly Button btnBroadcast = new() { Text = "Broadcast", AutoSize = true, Enabled = false };

        private readonly List<Connection> clients = new();   // shared: always use lock
        private TcpListener? listener;
        private CancellationTokenSource? cts;
        private int lastId;

        public ServerForm()
        {
            Text = "Tour Office (Server)";
            ClientSize = new Size(700, 400);
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
            top.Controls.AddRange(new Control[] { txtPort, btnStart, btnStop, lblStatus });
            var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true };
            bottom.Controls.AddRange(new Control[] { txtMessage, btnBroadcast });
            Controls.Add(lstLog);
            Controls.Add(lstClients);
            Controls.Add(top);
            Controls.Add(bottom);

            btnStart.Click += (s, e) => StartServer();
            btnStop.Click += (s, e) => StopServer();
            btnBroadcast.Click += async (s, e) => await BroadcastAsync();
            FormClosing += (s, e) => StopServer();
        }

        private void StartServer()
        {
            if (listener != null) { MessageBox.Show("Server is already running."); return; }
            if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
            { MessageBox.Show("Port must be between 1 and 65535."); return; }
            try
            {
                listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
            }
            catch (SocketException ex)
            {
                listener = null;
                Log("Network error: " + ex.Message);
                return;
            }
            cts = new CancellationTokenSource();
            SetRunning(true);
            Log("Server Started, listening on port " + port);
            _ = AcceptAsync(listener, cts.Token);
        }

        private async Task AcceptAsync(TcpListener server, CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    TcpClient tcp = await server.AcceptTcpClientAsync(token);
                    _ = Task.Run(() => HandleAsync(tcp, token));   // each client on its own task
                }
            }
            catch (OperationCanceledException) { Log("Stopped accepting clients"); }
            catch (Exception ex) { Log("Network error: " + ex.Message); }
        }

        private async Task HandleAsync(TcpClient tcp, CancellationToken token)
        {
            var client = new Connection(tcp, "Client " + Interlocked.Increment(ref lastId));
            lock (clients) clients.Add(client);
            ShowClients();
            Log(client.Name + " Connected");
            try
            {
                await NetMessages.ReceiveAsync(tcp.GetStream(), m =>
                {
                    Log($"Received from {client.Name}: {m}");
                    _ = SendAsync(client, "Office confirms it received: " + m, token);
                }, token);
            }
            catch (OperationCanceledException) { Log(client.Name + " closed by server stop"); }
            catch (Exception ex) { Log($"{client.Name} network error: {ex.Message}"); }
            finally
            {
                lock (clients) clients.Remove(client);
                tcp.Dispose();
                ShowClients();
                Log(client.Name + " Disconnected");
            }
        }

        private async Task SendAsync(Connection client, string message, CancellationToken token)
        {
            try
            {
                await client.WriteLock.WaitAsync(token);
                try { await NetMessages.SendAsync(client.Tcp.GetStream(), message, token); }
                finally { client.WriteLock.Release(); }
                Log("Sent to " + client.Name);
            }
            catch (Exception ex) { Log($"Send to {client.Name} failed: {ex.Message}"); }
        }

        private async Task BroadcastAsync()
        {
            string message = txtMessage.Text.Trim();
            if (message == "" || cts is null) { MessageBox.Show("Write a message first."); return; }
            Connection[] copy;
            lock (clients) copy = clients.ToArray();
            CancellationToken token = cts.Token;
            await Task.WhenAll(copy.Select(c => SendAsync(c, "Notice: " + message, token)));
        }

        private void StopServer()
        {
            if (listener == null) return;
            cts?.Cancel();
            listener.Stop();
            listener = null;
            Connection[] copy;
            lock (clients) copy = clients.ToArray();
            foreach (var c in copy) c.Tcp.Close();
            SetRunning(false);
            Log("Server Stopped");
        }

        private void SetRunning(bool running)
        {
            btnStart.Enabled = !running;
            btnStop.Enabled = btnBroadcast.Enabled = running;
            lblStatus.Text = running ? "Server Listening" : "Server Stopped";
        }

        private void ShowClients() => OnUi(() =>
        {
            lstClients.Items.Clear();
            lock (clients) foreach (var c in clients) lstClients.Items.Add(c.Name);
        });

        private void Log(string text) => OnUi(() => lstLog.Items.Add($"{DateTime.Now:HH:mm:ss}  {text}"));

        // Thread-safe GUI update
        private void OnUi(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired) BeginInvoke(action);
            else action();
        }
    }
}
