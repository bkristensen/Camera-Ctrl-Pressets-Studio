using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;

namespace CameraControlStudio
{
    public partial class SupportContactForm : AppForm
    {
        const int MaxZipBytes = 8 * 1024 * 1024;
        static readonly string[] Topics = { "general", "issue", "feature" };
        static readonly Uri SupportSite = ConfiguredSite();
        Uri contact;
        Uri[] allowedPages;
        byte[] archive;

        public SupportContactForm()
        {
            InitializeComponent();
            if (InDesigner)
                return;
            Text = UiText.T("Contact support", "Kontakt support");
            Shown += LoadContactPage;
        }

        internal static bool IsConfigured => SupportSite != null;

        static Uri ConfiguredSite()
        {
            var address = typeof(SupportContactForm).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                .FirstOrDefault(attribute => attribute.Key == "SupportSite")?.Value;
            return Uri.TryCreate(address, UriKind.Absolute, out var uri)
                && uri.Scheme == Uri.UriSchemeHttps && uri.UserInfo.Length == 0
                && uri.AbsolutePath.EndsWith("/index.php", StringComparison.Ordinal)
                && uri.Query.Length == 0 && uri.Fragment.Length == 0 ? uri : null;
        }

        internal static void Open(Form owner, string topic, string archivePath)
        {
            if (!IsConfigured || !Topics.Contains(topic))
                return;
            // The caller supplies only an archive selected and reviewed by the user.
            byte[] attachment = null;
            if (archivePath != null)
            {
                using (var stream = File.Open(archivePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    if (stream.Length < 4 || stream.Length > MaxZipBytes)
                        throw new IOException("Support ZIP is outside the size limit.");
                    using (var reader = new BinaryReader(stream))
                    {
                        attachment = reader.ReadBytes((int)stream.Length);
                        if (attachment.Length < 4 || attachment[0] != 80 || attachment[1] != 75
                            || attachment[2] != 3 || attachment[3] != 4)
                            throw new IOException("Support ZIP is invalid.");
                    }
                }
            }
            string lang = UiText.Language == "da" ? "da" : "en";
            using (var form = new SupportContactForm())
            {
                form.contact = ContactUri(lang, topic);
                form.allowedPages = Topics.Select(value => ContactUri(lang, value)).ToArray();
                form.archive = attachment;
                form.ShowDialog(owner);
            }
        }

        static Uri ContactUri(string language, string topic) => new UriBuilder(SupportSite)
        {
            Query = $"page=contact&lang={language}&topic={topic}&desktop=1"
        }.Uri;

        bool IsAllowed(string source) => allowedPages.Any(uri => string.Equals(uri.AbsoluteUri, source, StringComparison.Ordinal));

        async void LoadContactPage(object sender, EventArgs args)
        {
            if (contact == null)
                return;
            try
            {
                var userData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "CameraControlStudio", "SupportBrowser");
                var environment = await CoreWebView2Environment.CreateAsync(userDataFolder: userData);
                if (IsDisposed)
                    return;
                await page.EnsureCoreWebView2Async(environment);
                if (IsDisposed)
                    return;
                var web = page.CoreWebView2;
                web.Settings.AreHostObjectsAllowed = false;
                web.Settings.AreDevToolsEnabled = false;
                web.Settings.AreDefaultContextMenusEnabled = false;
                web.Settings.AreBrowserAcceleratorKeysEnabled = false;
                web.Settings.IsGeneralAutofillEnabled = false;
                web.Settings.IsPasswordAutosaveEnabled = false;
                web.NavigationStarting += (o, e) => e.Cancel = !IsAllowed(e.Uri);
                web.FrameNavigationStarting += (o, e) => e.Cancel = true;
                web.NewWindowRequested += (o, e) => e.Handled = true;
                web.DownloadStarting += (o, e) => { e.Cancel = true; e.Handled = true; };
                web.PermissionRequested += (o, e) => e.State = CoreWebView2PermissionState.Deny;
                web.ServerCertificateErrorDetected += (o, e) => e.Action = CoreWebView2ServerCertificateErrorAction.Cancel;
                web.NavigationCompleted += (o, e) =>
                {
                    if (!e.IsSuccess && e.WebErrorStatus != CoreWebView2WebErrorStatus.OperationCanceled)
                        ShowLoadError();
                };
                web.WebMessageReceived += AttachOnTrustedPage;
                web.Navigate(contact.AbsoluteUri);
            }
            catch (Exception ex)
            {
                DiagnosticLog.Current.Write("WARNING", "Open support contact form", ex);
                if (!IsDisposed && Visible)
                {
                    ShowLoadError();
                    Close();
                }
            }
        }

        void AttachOnTrustedPage(object sender, CoreWebView2WebMessageReceivedEventArgs args)
        {
            var web = page.CoreWebView2;
            if (archive == null || !IsAllowed(args.Source) || !string.Equals(args.Source, web.Source, StringComparison.Ordinal)
                || args.WebMessageAsJson != "\"support-form-ready\"")
                return;
            web.PostWebMessageAsJson("{\"archive\":\"" + Convert.ToBase64String(archive) + "\"}");
            archive = null;
        }

        void ShowLoadError()
        {
            MessageBox.Show(this, UiText.T("Could not load the contact form.", "Kontaktformularen kunne ikke indlæses."),
                Text, MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageDirection);
        }
    }
}
