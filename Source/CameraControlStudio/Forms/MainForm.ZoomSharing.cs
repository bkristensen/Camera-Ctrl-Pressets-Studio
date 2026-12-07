using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CameraControlStudio
{
    public partial class MainForm
    {
        CancellationTokenSource zoomShareRequest;

        void WireZoomSharing()
        {
            zoomStartSharing.Text = UiText.Translate(zoomStartSharing.Text, zoomStartSharing.Text);
            zoomStopSharing.Text = UiText.Translate(zoomStopSharing.Text, zoomStopSharing.Text);
            SetMainToolTip(zoomSharingButton, UiText.Translate("Zoom sharing", "Zoom sharing"));
            zoomSharingButton.Click += (sender, args) =>
                zoomSharingMenu.Show(zoomSharingButton, Point.Empty, ToolStripDropDownDirection.AboveRight);
            zoomStartSharing.Click += async (sender, args) => await RunZoomSharing(start: true);
            zoomStopSharing.Click += async (sender, args) => await RunZoomSharing(start: false);
            Disposed += (sender, args) => zoomShareRequest?.Cancel();
        }

        async Task RunZoomSharing(bool start)
        {
            if (documentationMode || zoomShareRequest != null)
                return;

            using (var request = new CancellationTokenSource())
            {
                zoomShareRequest = request;
                zoomSharingButton.Enabled = false;
                try
                {
                    await Task.Run(() =>
                    {
                        if (start)
                            ZoomSharing.Start(request.Token);
                        else
                            ZoomSharing.Stop(request.Token);
                    });
                }
                catch (OperationCanceledException) when (request.IsCancellationRequested)
                {
                }
                catch (Exception ex)
                {
                    DiagnosticLog.Current.Write("WARNING", start ? "Start Zoom sharing" : "Stop Zoom sharing", ex);
                    if (!Disposing && !IsDisposed)
                    {
                        const string generic = "Zoom could not complete the sharing command. Check the meeting in Zoom.";
                        string message = ex is ZoomSharingException ? ex.Message : generic;
                        ShowMessage(UiText.Translate(message, message), zoomSharingButton.AccessibleName,
                            icon: MessageBoxIcon.Warning);
                    }
                }
                finally
                {
                    zoomShareRequest = null;
                    if (!Disposing && !IsDisposed)
                        zoomSharingButton.Enabled = true;
                }
            }
        }
    }
}
