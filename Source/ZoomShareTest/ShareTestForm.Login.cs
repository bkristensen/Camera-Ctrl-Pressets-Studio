using System;
using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace ZoomShareTest
{
    partial class ShareTestForm
    {
        private CancellationTokenSource loginCancellation;
        private bool hasSavedLogin;
        private ZoomLoginStore loginStore;

        private async void LoginButton_Click(object sender, EventArgs e)
        {
            if (loginCancellation != null)
                loginCancellation.Cancel();
            else
                await SignInAsync(restoreOnly: false);
        }

        private async Task SignInAsync(bool restoreOnly)
        {
            loginStore = loginStore ?? new ZoomLoginStore(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Camera Control Studio", "ZoomShareTest"));
            string clientId = clientIdBox.Text.Trim();
            if (!restoreOnly && string.IsNullOrEmpty(clientId))
            {
                Log("Indsæt appens Public Client ID fra Zoom Marketplace.");
                clientIdBox.Focus();
                return;
            }

            var cancellation = new CancellationTokenSource();
            loginCancellation = cancellation;
            UpdateControls();
            try
            {
                // Reading an absent login on first launch requires no filesystem writes.
                ZoomLogin saved = ReadSavedLogin();
                if (restoreOnly)
                {
                    if (saved == null)
                        return;
                    clientId = saved.ClientId;
                    clientIdBox.Text = clientId;
                    if (string.IsNullOrWhiteSpace(saved.RefreshToken))
                        return;
                }

                ZoomOAuth.Tokens tokens = null;
                using (loginStore.OpenWriteLock())
                {
                    saved = ReadSavedLogin();
                    if (saved?.ClientId == clientId && !string.IsNullOrWhiteSpace(saved.RefreshToken))
                    {
                        Log("Fornyer det gemte Zoom-login.");
                        try
                        {
                            tokens = await ZoomOAuth.RefreshAsync(saved, cancellation.Token);
                        }
                        catch (ZoomOAuthException ex) when (ex.RequiresLogin)
                        {
                            SaveLogin(clientId, null);
                            if (!IsDisposed && !Disposing)
                                Log("Zoom accepterer ikke det gemte login længere. Vælg Log ind med Zoom for at godkende igen.");
                            return;
                        }
                    }
                    else if (!restoreOnly)
                    {
                        Log("Godkend testappen i din browser.");
                        tokens = await ZoomOAuth.SignInAsync(clientId, cancellation.Token);
                    }

                    if (tokens != null)
                        SaveLogin(clientId, tokens.RefreshToken);
                }

                if (tokens != null && !cancellation.IsCancellationRequested && !IsDisposed && !Disposing)
                    ConnectWithToken(tokens.AccessToken);
            }
            catch (Exception ex) when (ex is ZoomOAuthException || ex is OperationCanceledException ||
                ex is HttpRequestException || ex is Win32Exception || ex is SocketException ||
                ex is IOException || ex is UnauthorizedAccessException || ex is SerializationException)
            {
                if (!IsDisposed && !Disposing)
                    Log(LoginError(ex, cancellation.IsCancellationRequested));
            }
            finally
            {
                loginCancellation = null;
                cancellation.Dispose();
                if (!IsDisposed && !Disposing)
                    UpdateControls();
            }
        }

        private ZoomLogin ReadSavedLogin()
        {
            try
            {
                var login = loginStore.Read();
                hasSavedLogin = login != null;
                return login;
            }
            catch (Exception ex) when (ex is CryptographicException || ex is SerializationException)
            {
                hasSavedLogin = true;
                Log("Det gemte Zoom-login kan ikke læses. Godkend appen igen med dit Public Client ID.");
                return null;
            }
        }

        private void SaveLogin(string clientId, string refreshToken)
        {
            try
            {
                loginStore.Save(new ZoomLogin { ClientId = clientId, RefreshToken = refreshToken });
                hasSavedLogin = true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                ex is CryptographicException || ex is SerializationException)
            {
                if (!IsDisposed && !Disposing)
                    Log("Zoom-login kunne ikke gemmes på denne pc. Du kan blive bedt om at godkende igen næste gang.");
            }
        }

        private void ForgetLoginButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (loginStore.OpenWriteLock())
                    loginStore.Forget();
                hasSavedLogin = false;
                CloseSession();
                Log("Det gemte Zoom-login er fjernet fra denne Windows-bruger.");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Log("Kunne ikke fjerne det gemte login. Luk eventuelle andre kopier af testappen, og prøv igen.");
            }
        }

        private static string LoginError(Exception error, bool cancelled)
        {
            if (error is ZoomOAuthException)
                return error.Message;
            if (error is OperationCanceledException)
                return cancelled ? "Zoom-login blev annulleret." : "Zoom-login svarede ikke i tide. Prøv igen.";
            if (error is HttpRequestException)
                return "Kunne ikke kontakte Zoom. Tjek internetforbindelsen, og prøv igen.";
            if (error is Win32Exception || error is SocketException)
                return "Kunne ikke åbne browseren eller modtage svar på denne pc. Prøv igen.";
            if (error is SerializationException)
                return "Zoom sendte et token-svar, som appen ikke kunne læse. Prøv igen.";
            return "Kunne ikke læse Zoom-login. Luk eventuelle andre kopier af testappen, og prøv igen.";
        }
    }
}
