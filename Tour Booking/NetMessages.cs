using System.Net.Sockets;
using System.Text;

namespace Tour_Booking
{
    // Shared by client and server. One message = one UTF-8 line ending with '\n'
    internal static class NetMessages
    {
        public static async Task SendAsync(NetworkStream stream, string message, CancellationToken token)
        {
            byte[] data = Encoding.UTF8.GetBytes(message.ReplaceLineEndings(" ") + "\n");
            await stream.WriteAsync(data, token);
        }

        // Runs until the other side disconnects
        public static async Task ReceiveAsync(NetworkStream stream, Action<string> onMessage, CancellationToken token)
        {
            var buffer = new byte[1024];
            var pending = new List<byte>();
            int count;
            while ((count = await stream.ReadAsync(buffer, token)) > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    if (buffer[i] != '\n') { pending.Add(buffer[i]); continue; }
                    onMessage(Encoding.UTF8.GetString(pending.ToArray()));
                    pending.Clear();
                }
                if (pending.Count > 64000) throw new IOException("Message is too long.");
            }
        }
    }
}
