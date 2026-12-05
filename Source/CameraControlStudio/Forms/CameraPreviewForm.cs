using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading;
using Windows.Graphics.Imaging;
using Windows.Media.Capture;
using Windows.Media.Capture.Frames;
using Windows.Media.MediaProperties;

namespace CameraControlStudio
{
    public partial class CameraPreviewForm : AppForm
    {
        internal const string Confirmation = "Opening the preview can interfere with meeting or streaming apps that use this camera. Close the preview before using the camera in another app. Open the preview?";
        internal const string NoCamera = "The selected camera is unavailable. Reconnect it or choose another camera with the center button.";
        const string CaptureFailed = "The preview could not show video. A meeting or streaming app may already be using this camera. Close the other app or turn off its camera and try again.";
        const string AccessDenied = "Windows denied camera access. Check camera access for desktop apps in Windows Settings and try again.";

        readonly Stopwatch frameClock = new Stopwatch();
        readonly object frameLock = new object();
        readonly string videoDeviceId;
        CancellationTokenSource startup;
        MediaCapture capture;
        MediaFrameReader reader;
        SoftwareBitmap pendingFrame;
        Exception frameError;
        byte[] pixels;
        internal bool HasLiveVideo => picture.Image != null;
        internal string CameraId { get; }

        public CameraPreviewForm()
        {
            InitializeComponent();
            if (InDesigner)
                return;
            FormText.Translate(this);
            closeButton.Click += (sender, args) => Close();
            frameTimer.Tick += (sender, args) => ReadFrame();
            Disposed += (sender, args) => ReleaseVideo();
        }

        internal CameraPreviewForm(string cameraId, string videoDeviceId, string cameraName) : this()
        {
            CameraId = cameraId;
            this.videoDeviceId = videoDeviceId;
            Text += " · " + cameraName;
            picture.AccessibleName = Text;
            Shown += (sender, args) => StartVideo();
        }

        async void StartVideo()
        {
            var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(12));
            startup = timeout;
            MediaCapture opening = null;
            MediaFrameReader openingReader = null;
            try
            {
                opening = new MediaCapture();
                await opening.InitializeAsync(new MediaCaptureInitializationSettings
                {
                    VideoDeviceId = videoDeviceId,
                    StreamingCaptureMode = StreamingCaptureMode.Video,
                    SharingMode = MediaCaptureSharingMode.ExclusiveControl,
                    MemoryPreference = MediaCaptureMemoryPreference.Cpu
                }).AsTask(timeout.Token);

                var source = opening.FrameSources.Values.Where(frame => frame.Info.SourceKind == MediaFrameSourceKind.Color)
                    .OrderByDescending(frame => frame.Info.MediaStreamType == MediaStreamType.VideoPreview)
                    .FirstOrDefault();
                if (source == null)
                    throw new InvalidOperationException("The selected camera has no color video source.");

                var format = source.CurrentFormat.VideoFormat;
                double scale = 960d / Math.Max(format.Width, format.Height);
                var createReader = scale >= 1
                    ? opening.CreateFrameReaderAsync(source, MediaEncodingSubtypes.Bgra8)
                    : opening.CreateFrameReaderAsync(source, MediaEncodingSubtypes.Bgra8, new BitmapSize
                    {
                        Width = Math.Max(1, (uint)Math.Round(format.Width * scale)),
                        Height = Math.Max(1, (uint)Math.Round(format.Height * scale))
                    });
                openingReader = await createReader.AsTask(timeout.Token);
                var result = await openingReader.StartAsync().AsTask(timeout.Token);
                if (result != MediaFrameReaderStartStatus.Success)
                    throw new InvalidOperationException("Camera preview start: " + result);

                timeout.Token.ThrowIfCancellationRequested();
                openingReader.FrameArrived += FrameArrived;
                lock (frameLock)
                    reader = openingReader;
                openingReader = null;
                capture = opening;
                opening = null;
                frameClock.Restart();
                frameTimer.Start();
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    ShowFailure(ex);
            }
            finally
            {
                startup = null;
                timeout.Dispose();
                DisposeCapture(openingReader, opening);
            }
        }

        void FrameArrived(MediaFrameReader sender, MediaFrameArrivedEventArgs args)
        {
            lock (frameLock)
            {
                if (reader == null || frameError != null)
                    return;
                try
                {
                    using (var frame = sender.TryAcquireLatestFrame())
                    {
                        var bitmap = frame?.VideoMediaFrame?.SoftwareBitmap;
                        if (bitmap == null)
                            return;
                        pendingFrame?.Dispose();
                        pendingFrame = bitmap;
                    }
                }
                catch (Exception ex) { frameError = ex; }
            }
        }

        void ReadFrame()
        {
            try
            {
                SoftwareBitmap bitmap;
                lock (frameLock)
                {
                    if (frameError != null)
                        throw frameError;
                    bitmap = pendingFrame;
                    pendingFrame = null;
                }
                using (bitmap)
                {
                    if (bitmap == null)
                    {
                        if (frameClock.Elapsed > TimeSpan.FromSeconds(5))
                            throw new TimeoutException("No video frames from the selected camera.");
                        return;
                    }
                    CopyFrame(bitmap);
                }
                frameClock.Restart();
                message.Visible = false;
                picture.Invalidate();
            }
            catch (Exception ex)
            {
                ReleaseVideo();
                ShowFailure(ex);
            }
        }

        void CopyFrame(SoftwareBitmap source)
        {
            int width = source.PixelWidth;
            int height = source.PixelHeight;
            int size = checked(width * height * 4);
            if (pixels?.Length != size)
                pixels = new byte[size];
            source.CopyToBuffer(pixels.AsBuffer());

            var image = (Bitmap)picture.Image;
            if (image == null || image.Width != width || image.Height != height)
            {
                picture.Image = new Bitmap(width, height, PixelFormat.Format32bppRgb);
                image?.Dispose();
                image = (Bitmap)picture.Image;
            }
            var data = image.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
            try { Marshal.Copy(pixels, 0, data.Scan0, size); }
            finally { image.UnlockBits(data); }
        }

        void ShowFailure(Exception error)
        {
            DiagnosticLog.Current.Write("WARNING", "Camera preview", error);
            string text = error is UnauthorizedAccessException ? AccessDenied : CaptureFailed;
            message.Text = UiText.Translate(text, text);
            message.Visible = true;
        }

        void ReleaseVideo()
        {
            startup?.Cancel();
            MediaFrameReader currentReader;
            lock (frameLock)
            {
                currentReader = reader;
                reader = null;
                pendingFrame?.Dispose();
                pendingFrame = null;
                frameError = null;
            }
            var currentCapture = capture;
            capture = null;
            frameTimer.Stop();
            var image = picture.Image;
            picture.Image = null;
            image?.Dispose();
            pixels = null;
            DisposeCapture(currentReader, currentCapture);
        }

        void DisposeCapture(MediaFrameReader reader, MediaCapture capture)
        {
            try
            {
                if (reader != null)
                    reader.FrameArrived -= FrameArrived;
            }
            catch (Exception ex) { DiagnosticLog.Current.Write("WARNING", "Detach preview frame reader", ex); }
            try { reader?.Dispose(); }
            catch (Exception ex) { DiagnosticLog.Current.Write("WARNING", "Release preview frame reader", ex); }
            try { capture?.Dispose(); }
            catch (Exception ex) { DiagnosticLog.Current.Write("WARNING", "Release preview camera", ex); }
        }
    }
}
