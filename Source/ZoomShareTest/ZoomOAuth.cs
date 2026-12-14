using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ZoomShareTest
{
    internal static class ZoomOAuth
    {
        private static readonly HttpClient Http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
        {
            Timeout = TimeSpan.FromSeconds(20),
            MaxResponseContentBufferSize = 65536
        };

        internal static async Task<Tokens> SignInAsync(string clientId, CancellationToken cancellation)
        {
            string verifier = RandomParameter();
            string state = RandomParameter();
            string code;
            Uri redirect;
            using (var receiver = new ZoomOAuthRedirect())
            {
                redirect = receiver.RedirectUri;
                var parameters = new Dictionary<string, string>
                {
                    ["response_type"] = "code",
                    ["client_id"] = clientId,
                    ["redirect_uri"] = redirect.AbsoluteUri,
                    ["code_challenge"] = Challenge(verifier),
                    ["code_challenge_method"] = "S256",
                    ["state"] = state
                };
                string query = string.Join("&", parameters.Select(pair => pair.Key + "=" + Uri.EscapeDataString(pair.Value)));
                cancellation.ThrowIfCancellationRequested();
                using (var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellation))
                {
                    deadline.CancelAfter(TimeSpan.FromMinutes(3));
                    using (Process.Start(new ProcessStartInfo("https://zoom.us/oauth/authorize?" + query) { UseShellExecute = true }))
                        code = await receiver.ReceiveAsync(state, deadline.Token).ConfigureAwait(false);
                }
            }

            return await RequestTokensAsync(new Dictionary<string, string>
            {
                ["grant_type"] = "authorization_code",
                ["client_id"] = clientId,
                ["redirect_uri"] = redirect.AbsoluteUri,
                ["code"] = code,
                ["code_verifier"] = verifier
            }, cancellation).ConfigureAwait(false);
        }

        internal static Task<Tokens> RefreshAsync(ZoomLogin login, CancellationToken cancellation) =>
            RequestTokensAsync(new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = login.ClientId,
                ["refresh_token"] = login.RefreshToken
            }, cancellation);

        private static async Task<Tokens> RequestTokensAsync(Dictionary<string, string> parameters, CancellationToken cancellation)
        {
            using (var form = new FormUrlEncodedContent(parameters))
            using (var response = await Http.PostAsync("https://zoom.us/oauth/token", form, cancellation).ConfigureAwait(false))
            {
                var bytes = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                Tokens result = null;
                try
                {
                    using (var data = new MemoryStream(bytes))
                        result = (Tokens)new DataContractJsonSerializer(typeof(Tokens)).ReadObject(data);
                }
                catch (SerializationException) when (!response.IsSuccessStatusCode)
                {
                }
                finally
                {
                    Array.Clear(bytes, 0, bytes.Length);
                }

                if (!response.IsSuccessStatusCode)
                {
                    bool requiresLogin = (response.StatusCode == HttpStatusCode.BadRequest ||
                        response.StatusCode == HttpStatusCode.Unauthorized) &&
                        (result?.Error == "invalid_grant" || result?.Error == "invalid_token" ||
                        result?.Error == "invalid_request" && result.Reason == "Invalid refresh token" ||
                        result?.Code == 4711 || result?.Code == 4737 || result?.Code == 4741);
                    throw new ZoomOAuthException($"Zoom afviste tokenkaldet (HTTP {(int)response.StatusCode}). Tjek appens Public Client ID og OAuth-indstillinger.", requiresLogin);
                }
                if (string.IsNullOrWhiteSpace(result?.AccessToken) || string.IsNullOrWhiteSpace(result.RefreshToken))
                    throw new ZoomOAuthException("Zoom returnerede ikke begge tokens. Godkend appen igen.");
                return result;
            }
        }

        private static string RandomParameter()
        {
            var bytes = new byte[32];
            using (var random = RandomNumberGenerator.Create())
                random.GetBytes(bytes);
            return Base64Url(bytes);
        }

        private static string Challenge(string verifier)
        {
            using (var sha = SHA256.Create())
                return Base64Url(sha.ComputeHash(Encoding.ASCII.GetBytes(verifier)));
        }

        private static string Base64Url(byte[] bytes) =>
            Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

        [DataContract]
        internal sealed class Tokens
        {
            [DataMember(Name = "access_token")]
            internal string AccessToken { get; set; }

            [DataMember(Name = "refresh_token")]
            internal string RefreshToken { get; set; }

            [DataMember(Name = "error")]
            internal string Error { get; set; }

            [DataMember(Name = "reason")]
            internal string Reason { get; set; }

            [DataMember(Name = "code")]
            internal int Code { get; set; }
        }
    }

    internal sealed class ZoomOAuthException : Exception
    {
        internal ZoomOAuthException(string message, bool requiresLogin = false) : base(message) =>
            RequiresLogin = requiresLogin;

        internal bool RequiresLogin { get; }
    }
}
