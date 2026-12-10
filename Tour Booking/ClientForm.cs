using System.Net.Sockets;

namespace Tour_Booking
{
    public class ClientForm : Form
    {
        private readonly TextBox txtHost = new() { Text = "127.0.0.1", Width = 110 };
        private readonly TextBox txtPort = new() { Text = "5000", Width = 60 };
        private readonly Button btnConnect = new() { Text = "Connect", AutoSize = true };
        private readonly Button btnDisconnect = new() { Text = "Disconnect", AutoSize = true, Enabled = false };
        private readonly Label lblStatus = new() { Text = "Ready", AutoSize = true };
        private readonly ListBox lstLog = new() { Dock = DockStyle.Fill, HorizontalScrollbar = true };
        private readonly TextBox txtMessage = new() { Width = 480 };
        private readonly Button btnSend = new() { Text = "Send", AutoSize = true, Enabled = false };
        private TcpClient? client;
        private CancellationTokenSource? cts;

        public ClientForm(string message = "")
        {
            Text = "Contact Office (Client)";
            ClientSize = new Size(640, 380);
            txtMessage.Text = message;
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
            top.Controls.AddRange(new Control[] { txtHost, txtPort, btnConnect, btnDisconnect, lblStatus });
            var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true };
            bottom.Controls.AddRange(new Control[] { txtMessage, btnSend });
            Controls.Add(lstLog);
            Controls.Add(top);
            Controls.Add(bottom);

            btnConnect.Click += async (s, e) => await ConnectAsync();
            btnDisconnect.Click += (s, e) => cts?.Cancel();
            btnSend.Click += async (s, e) => await SendAsync();
            FormClosing += (s, e) => cts?.Cancel();
        }

        private async Task ConnectAsync()
        {
            string host = txtHost.Text.Trim();
            if (client != null) { MessageBox.Show("Already connected."); return; }
            if (host == "") { MessageBox.Show("Enter the server address."); return; }
            if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
            { MessageBox.Show("Port must be between 1 and 65535."); return; }

            using var tcp = new TcpClient();
            using var source = new CancellationTokenSource();
            client = tcp;
            cts = source;
            btnConnect.Enabled = false;
            btnDisconnect.Enabled = true;
            lblStatus.Text = "Connecting...";
            string end = "Disconnected";
            try
            {
                await tcp.ConnectAsync(host, port, source.Token);
                lblStatus.Text = "Connected";
                btnSend.Enabled = true;
                Log("Connected to server");
                // Continuous receive loop
                await NetMessages.ReceiveAsync(tcp.GetStream(), m => Log("Received: " + m), source.Token);
                Log("Server closed the connection");
            }
            catch (OperationCanceledException) { Log("You disconnected"); }
            catch (SocketException ex) { end = "Failed"; Log("Connection failed: " + ex.Message); }
            catch (IOException ex) { end = "Failed"; Log("Network error: " + ex.Message); }
            finally
            {
                client = null;
                cts = null;
                lblStatus.Text = end;
                btnConnect.Enabled = true;
                btnDisconnect.Enabled = btnSend.Enabled = false;
            }
        }

        private async Task SendAsync()
        {
            if (client is not { Connected: true } || cts is null) { MessageBox.Show("Connect first."); return; }
            string message = txtMessage.Text.Trim();
            if (message == "") { MessageBox.Show("Write a message."); return; }

            btnSend.Enabled = false;   // one write at a time
            try
            {
                await NetMessages.SendAsync(client.GetStream(), message, cts.Token);
                Log("Sent: " + message);
                txtMessage.Clear();
            }
            catch (Exception ex) { Log("Send failed: " + ex.Message); }
            finally { btnSend.Enabled = client != null; }
        }

        private void Log(string text)
        {
            if (!IsDisposed) lstLog.Items.Add($"{DateTime.Now:HH:mm:ss}  {text}");
        }
    }
}
