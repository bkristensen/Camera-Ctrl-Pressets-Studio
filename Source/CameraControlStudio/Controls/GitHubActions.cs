using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CameraControlStudio {
    public partial class GitHubActions : UserControl {
        internal const string RepositoryUrl = "https://github.com/" + GitHubReleases.Repository;
        internal const string ReleasesUrl = RepositoryUrl + "/releases";

        public GitHubActions() {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;
            contactSupport.Visible = SupportContactForm.IsConfigured;
            contactSupport.Text = UiText.T("Contact support", "Kontakt support");
            contactSupport.LinkClicked += (sender, args) => OpenSupport();
            repository.LinkClicked += (sender, args) =>
                ErrorDialog.Open(FindForm(), ProductWebsite.ForLanguage(UiText.Language));
            storeLink.LinkClicked += (sender, args) => ErrorDialog.OpenRelease(FindForm(), AppUpdates.StorePage);
            discussions.LinkClicked += (sender, args) => ErrorDialog.Open(FindForm(), RepositoryUrl + "/discussions");
            reportIssue.Click += (sender, args) => ReportIssue?.Invoke(this, args);
            requestFeature.Click += (sender, args) => RequestFeature?.Invoke(this, args);
            savePackage.Click += (sender, args) => SavePackage?.Invoke(this, args);
            reportIssueLink.LinkClicked += (sender, args) => ReportIssue?.Invoke(this, args);
            requestFeatureLink.LinkClicked += (sender, args) => RequestFeature?.Invoke(this, args);
            savePackageLink.LinkClicked += (sender, args) => SavePackage?.Invoke(this, args);
        }

        [DefaultValue(false)]
        public bool UseTextLinks
        {
            get => useTextLinks;
            set
            {
                useTextLinks = value;
                actions.SuspendLayout();
                reportIssue.Visible = requestFeature.Visible = savePackage.Visible = !value;
                reportIssueLink.Visible = requestFeatureLink.Visible = savePackageLink.Visible = value;
                FitReviewNote();
                actions.ResumeLayout();
            }
        }

        private bool useTextLinks;

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (useTextLinks)
                FitReviewNote();
        }

        private void FitReviewNote()
        {
            var available = useTextLinks
                ? new Size(Math.Max(0, ClientSize.Width - reviewNote.Margin.Horizontal), 0)
                : Size.Empty;
            if (reviewNote.MaximumSize != available)
                reviewNote.MaximumSize = available;
        }

        internal event EventHandler ReportIssue;
        internal event EventHandler RequestFeature;
        internal event EventHandler SavePackage;

        internal string ReportTitle => reportIssue.Text;
        internal string FeatureTitle => requestFeature.Text;
        internal string PackageTitle => savePackage.Text;

        internal void SetBusy(bool busy) {
            reportIssue.Enabled = requestFeature.Enabled = savePackage.Enabled = !busy;
            reportIssueLink.Enabled = requestFeatureLink.Enabled = savePackageLink.Enabled = !busy;
            contactSupport.Enabled = !busy;
        }

        internal string ChoosePackagePath(Form owner) =>
            SupportPackage.ChooseDestination(packageDialog, owner, PackageTitle);

        void OpenSupport()
        {
            var owner = FindForm();
            string title = contactSupport.Text;
            var choice = MessageBox.Show(owner, UiText.T(
                "Attach a support ZIP you have saved and reviewed?",
                "Vil du vedhæfte en support-ZIP, som du har gemt og gennemgået?"),
                title, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2, AppForm.MessageDirection);
            if (choice == DialogResult.Cancel)
                return;
            try
            {
                string path = null;
                if (choice == DialogResult.Yes)
                {
                    if (attachDialog.ShowDialog(owner) != DialogResult.OK)
                        return;
                    path = attachDialog.FileName;
                }
                SupportContactForm.Open(owner, path == null ? "general" : "issue", path);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(owner, UiText.T("Choose a readable support ZIP up to 8 MB.",
                    "Vælg en support-ZIP på højst 8 MB, som kan læses."), title,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, AppForm.MessageDirection);
            }
        }
    }
}
