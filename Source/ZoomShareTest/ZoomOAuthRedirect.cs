using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace ZoomShareTest
{
    internal sealed class ZoomOAuthRedirect : IDisposable
    {
        private const string CallbackPath = "/zoom-share-test/callback";
        private const int CallbackPort = 48735;
        private readonly TcpListener listener = new TcpListener(IPAddress.Loopback, CallbackPort) { ExclusiveAddressUse = true };

        internal ZoomOAuthRedirect()
        {
            try
            {
                listener.Start();
            }
            catch (SocketException ex) when (ex.SocketErrorCode == SocketError.AddressAlreadyInUse ||
                ex.SocketErrorCode == SocketError.AccessDenied)
            {
                throw new ZoomOAuthException($"Appen kunne ikke åbne den lokale port {CallbackPort}. Luk andre kopier af testappen, og prøv igen.");
            }
        }

        internal Uri RedirectUri { get; } = new Uri($"http://127.0.0.1:{CallbackPort}{CallbackPath}");

        internal async Task<string> ReceiveAsync(string expectedState, CancellationToken cancellation)
        {
            using (cancellation.Register(listener.Stop))
            {
                try
                {
                    while (true)
                    {
                        cancellation.ThrowIfCancellationRequested();
                        using (var socket = await listener.AcceptTcpClientAsync().ConfigureAwait(false))
                        using (var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellation))
                        using (deadline.Token.Register(socket.Close))
                        {
                            deadline.CancelAfter(TimeSpan.FromSeconds(4));
                            string code = await ReadCallbackAsync(socket.GetStream(), expectedState).ConfigureAwait(false);
                            if (code != null)
                                return code;
                        }
                    }
                }
                catch (Exception ex) when (cancellation.IsCancellationRequested &&
                    (ex is SocketException || ex is ObjectDisposedException || ex is InvalidOperationException))
                {
                    throw new OperationCanceledException(cancellation);
                }
            }
        }

        private static async Task<string> ReadCallbackAsync(NetworkStream stream, string expectedState)
        {
            string code = null;
            bool denied = false;
            bool validState = false;
            try
            {
                string target = await ReadRequestTargetAsync(stream).ConfigureAwait(false);
                if (target != null && target.StartsWith(CallbackPath + "?", StringComparison.Ordinal))
                {
                    var query = HttpUtility.ParseQueryString(target.Substring(CallbackPath.Length + 1));
                    var receivedState = query.GetValues("state");
                    validState = receivedState?.Length == 1 && string.Equals(receivedState[0], expectedState, StringComparison.Ordinal);
                    if (validState)
                    {
                        var receivedCode = query.GetValues("code");
                        denied = query.GetValues("error") != null;
                        if (!denied && receivedCode?.Length == 1 && !string.IsNullOrWhiteSpace(receivedCode[0]))
                            code = receivedCode[0];
                    }
                }

                if (denied)
                    await ReplyAsync(stream, "200 OK", "Zoom-godkendelsen blev afbrudt. Gå tilbage til testappen.").ConfigureAwait(false);
                else if (code != null)
                    await ReplyAsync(stream, "200 OK", "Zoom har sendt dit svar. Gå tilbage til testappen.").ConfigureAwait(false);
                else
                    await ReplyAsync(stream, "400 Bad Request", "Ugyldigt login-svar. Gå tilbage til testappen.").ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException)
            {
                // A browser may close its connection before reading the reply.
            }

            if (denied || (validState && code == null))
                throw new ZoomOAuthException("Zoom-godkendelsen blev afbrudt eller afvist. Vælg Log ind med Zoom for at prøve igen.");
            return code;
        }

        private static async Task<string> ReadRequestTargetAsync(NetworkStream stream)
        {
            var header = new byte[8192];
            int offset = 0;
            while (offset < header.Length)
            {
                int count = await stream.ReadAsync(header, offset, header.Length - offset).ConfigureAwait(false);
                if (count == 0)
                    return null;

                // The four-byte header terminator may straddle two reads.
                for (int i = Math.Max(offset, 3); i < offset + count; i++)
                {
                    if (header[i - 3] != '\r' || header[i - 2] != '\n' || header[i - 1] != '\r' || header[i] != '\n')
                        continue;

                    string request = Encoding.ASCII.GetString(header, 0, i + 1);
                    var line = request.Substring(0, request.IndexOf("\r\n", StringComparison.Ordinal)).Split(' ');
                    return line.Length == 3 && line[0] == "GET" ? line[1] : null;
                }
                offset += count;
            }
            return null;
        }

        private static async Task ReplyAsync(NetworkStream stream, string status, string message)
        {
            byte[] body = Encoding.UTF8.GetBytes(message);
            byte[] header = Encoding.ASCII.GetBytes($"HTTP/1.1 {status}\r\nContent-Type: text/plain; charset=utf-8\r\n" +
                $"Content-Length: {body.Length}\r\nCache-Control: no-store\r\nConnection: close\r\n\r\n");
            await stream.WriteAsync(header, 0, header.Length).ConfigureAwait(false);
            await stream.WriteAsync(body, 0, body.Length).ConfigureAwait(false);
        }

        public void Dispose() => listener.Stop();
    }
}
