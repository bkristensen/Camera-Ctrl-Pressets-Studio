using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CameraControlStudio
{
    public partial class GitHubActions : UserControl
    {
        internal const string RepositoryUrl = "https://github.com/" + GitHubReleases.Repository;
        internal const string ReleasesUrl = RepositoryUrl + "/releases";

        public GitHubActions()
        {
            InitializeComponent();
            repository.LinkClicked += (sender, args) => ErrorDialog.Open(FindForm(), RepositoryUrl);
            storeLink.LinkClicked += (sender, args) => ErrorDialog.OpenRelease(FindForm(), AppUpdates.StorePage);
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                using (var stream = typeof(GitHubActions).Assembly.GetManifestResourceStream("CameraControlStudio.StoreQr.png"))
                using (var image = Image.FromStream(stream))
                    storeQr.Image = new Bitmap(image);
            }
            discussions.LinkClicked += (sender, args) => ErrorDialog.Open(FindForm(), RepositoryUrl + "/discussions");
            reportIssue.Click += (sender, args) => ReportIssue?.Invoke(this, args);
            requestFeature.Click += (sender, args) => RequestFeature?.Invoke(this, args);
            savePackage.Click += (sender, args) => SavePackage?.Invoke(this, args);
        }

        internal event EventHandler ReportIssue;
        internal event EventHandler RequestFeature;
        internal event EventHandler SavePackage;

        internal string ReportTitle => reportIssue.Text;
        internal string FeatureTitle => requestFeature.Text;
        internal string PackageTitle => savePackage.Text;

        internal void SetBusy(bool busy)
        {
            reportIssue.Enabled = requestFeature.Enabled = savePackage.Enabled = !busy;
        }

        internal string ChoosePackagePath(Form owner) =>
            SupportPackage.ChooseDestination(packageDialog, owner, PackageTitle);
    }
}
