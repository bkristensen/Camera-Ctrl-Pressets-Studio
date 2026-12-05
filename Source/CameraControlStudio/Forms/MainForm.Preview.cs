using System;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Windows.Devices.Enumeration;

namespace CameraControlStudio
{
    public partial class MainForm
    {
        DeviceInformationCollection previewDevices;
        CameraPreviewForm preview;
        bool checkingPreviewDevices;

        void WirePreview()
        {
            previewButton.Click += (sender, args) => Run(OpenPreview);
            previewDevicesTimer.Tick += (sender, args) => CheckPreviewDevices();
            Shown += (sender, args) =>
            {
                if (documentationMode)
                    return;
                previewDevicesTimer.Start();
                CheckPreviewDevices();
            };
        }

        async void CheckPreviewDevices()
        {
            if (checkingPreviewDevices)
                return;
            checkingPreviewDevices = true;
            try
            {
                using (var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5)))
                    previewDevices = await DeviceInformation.FindAllAsync(DeviceClass.VideoCapture).AsTask(timeout.Token);
            }
            catch (Exception ex)
            {
                if (previewDevices != null)
                    DiagnosticLog.Current.Write("WARNING", "Enumerate preview cameras", ex);
                previewDevices = null;
            }
            finally
            {
                checkingPreviewDevices = false;
                if (!IsDisposed && !Disposing)
                    RefreshPreviewButton();
            }
        }

        void RefreshPreviewButton()
        {
            if (documentationMode)
                return;
            string path = loaded ? (devices.FirstOrDefault(device => device.Id == CameraId)?.VideoDevicePath ?? CameraId) : "";
            previewButton.Enabled = loaded && (preview != null || (CameraId == ""
                ? previewDevices?.Any(device => device.IsEnabled) == true
                : FindPreviewDevice(path) != null));
        }

        DeviceInformation FindPreviewDevice(string path)
        {
            if (string.IsNullOrEmpty(path))
                return null;
            string key = PreviewDeviceKey(path);
            return previewDevices?.FirstOrDefault(device => device.IsEnabled &&
                string.Equals(PreviewDeviceKey(device.Id), key, StringComparison.OrdinalIgnoreCase));
        }

        static string PreviewDeviceKey(string path)
        {
            const string monikerPrefix = "@device:pnp:";
            if (path.StartsWith(monikerPrefix, StringComparison.OrdinalIgnoreCase))
                path = path.Substring(monikerPrefix.Length);
            // DirectShow and WinRT may enumerate different interface classes for the same camera.
            int category = path.LastIndexOf("#{", StringComparison.Ordinal);
            int end = category < 0 ? -1 : path.IndexOf('}', category);
            return end < 0 ? path : path.Remove(category, end - category + 1);
        }

        void OpenPreview()
        {
            if (documentationMode)
                return;
            if (preview != null)
            {
                preview.WindowState = FormWindowState.Normal;
                preview.Activate();
                return;
            }

            var title = UiText.Translate("Camera preview", "Camera preview");
            if (ShowMessage(UiText.Translate(CameraPreviewForm.Confirmation, CameraPreviewForm.Confirmation),
                title, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            var sources = Camera.Enumerate();
            try
            {
                var match = sources.Where(source => CameraId == "" || source.Id == CameraId)
                    .Select(source => (Source: source, Video: FindPreviewDevice(source.VideoDevicePath ?? source.Id)))
                    .FirstOrDefault(candidate => candidate.Video != null);
                if (match.Video == null)
                {
                    ShowMessage(UiText.Translate(CameraPreviewForm.NoCamera, CameraPreviewForm.NoCamera), title, icon: MessageBoxIcon.Warning);
                    return;
                }

                var window = new CameraPreviewForm(match.Source.Id, match.Video.Id, match.Source.Name);
                preview = window;
                window.FormClosed += (sender, args) =>
                {
                    preview = null;
                    if (!Disposing && !IsDisposed)
                        RefreshPreviewButton();
                };
                try { window.Show(this); }
                catch
                {
                    preview = null;
                    window.Dispose();
                    throw;
                }
            }
            finally
            {
                foreach (var source in sources)
                    source.Dispose();
            }
        }
    }
}
