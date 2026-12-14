using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ZoomShareTest.ZoomBridge;

namespace ZoomShareTest
{
    public partial class ShareTestForm : Form
    {
        private readonly ConcurrentQueue<(ZoomBridge.Event Kind, int RequestId, int Code)> events =
            new ConcurrentQueue<(ZoomBridge.Event, int, int)>();
        private Notify notify;
        private DateTime connectDeadline;
        private bool sessionOpen;
        private bool authenticated;
        private bool ipcConnected;
        private bool busy;
        private int requestId;
        private TaskCompletionSource<Result?> pendingResult;

        private bool Connected => authenticated && ipcConnected;

        public ShareTestForm()
        {
            InitializeComponent();
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            notify = (kind, id, code) => events.Enqueue((kind, id, code));
            connectButton.Click += ConnectButton_Click;
            loginButton.Click += LoginButton_Click;
            forgetLoginButton.Click += ForgetLoginButton_Click;
            refreshButton.Click += (_, __) => RefreshScreens();
            screenBox.SelectedIndexChanged += (_, __) => UpdateControls();
            soundBox.CheckedChanged += (_, __) => UpdateControls();
            startButton.Click += async (_, __) => await RunExclusiveAsync(StartSharingAsync);
            stopButton.Click += async (_, __) => await RunExclusiveAsync(() => SendAsync(Command.Stop, "StopShare"));
            pauseButton.Click += async (_, __) => await RunExclusiveAsync(() => SendAsync(Command.PauseResume, "PauseResumeShareToggle"));
            statusButton.Click += (_, __) => ReadZoomStatus();
            eventTimer.Tick += (_, __) => ProcessEvents();
            Shown += async (_, __) =>
            {
                audioModeBox.SelectedIndex = (int)AudioMode.ZoomDefault;
                RefreshScreens();
                eventTimer.Start();
                await SignInAsync(restoreOnly: true);
            };
            FormClosed += (_, __) =>
            {
                eventTimer.Stop();
                loginCancellation?.Cancel();
                CloseSession();
            };
        }

        private void RefreshScreens()
        {
            string previousName = (screenBox.SelectedItem as Display)?.DeviceName;
            var displays = Screen.AllScreens.Select(screen => new Display(screen)).ToArray();

            screenBox.BeginUpdate();
            screenBox.Items.Clear();
            screenBox.Items.AddRange(displays);
            var preferred = displays.FirstOrDefault(display => display.DeviceName == previousName);
            if (previousName == null)
                preferred = displays.FirstOrDefault(display => display.DeviceName == @"\\.\DISPLAY2");
            screenBox.SelectedItem = preferred;
            screenBox.EndUpdate();
            UpdateControls();
        }

        private void ConnectButton_Click(object sender, EventArgs e)
        {
            if (sessionOpen)
            {
                CloseSession();
                Log("Forbindelsen til Zoom er afbrudt.");
                return;
            }

            string token = tokenBox.Text.Trim();
            if (token.Length == 0)
            {
                Log("Indsæt et OAuth-adgangstoken med plugin_sdk:read:connection_meta.");
                tokenBox.Focus();
                return;
            }

            if (ConnectWithToken(token))
                tokenBox.Clear();
        }

        private bool ConnectWithToken(string token)
        {
            try
            {
                if (ZoomShareBridgeVersion() != 1)
                {
                    Log("ZoomShareBridge.dll har en forkert version. Pak hele ZIP-filen ud igen.");
                    return false;
                }

                sessionOpen = true;
                connectDeadline = DateTime.UtcNow.AddSeconds(25);
                bool sent = ConnectZoom(token, notify) != 0;
                Log($"StartToolSuiteAuth → {(sent ? "sendt" : "afvist af SDK'et")}");
                if (!sent)
                    CloseSession();
                return sent;
            }
            catch (Exception ex) when (ex is DllNotFoundException || ex is BadImageFormatException || ex is EntryPointNotFoundException)
            {
                sessionOpen = false;
                Log($"Zoom SDK kunne ikke indlæses ({ex.GetType().Name}). Pak hele x64-ZIP-filen ud igen.");
                return false;
            }
            finally
            {
                UpdateControls();
            }
        }

        private void CloseSession()
        {
            if (sessionOpen)
                DisconnectZoom();

            sessionOpen = false;
            authenticated = false;
            ipcConnected = false;
            pendingResult?.TrySetResult(null);
            while (events.TryDequeue(out _))
            {
            }
            if (!IsDisposed && !Disposing)
                UpdateControls();
        }

        private void ProcessEvents()
        {
            while (events.TryDequeue(out var message))
            {
                switch (message.Kind)
                {
                    case ZoomBridge.Event.Auth:
                        var auth = (AuthResult)message.Code;
                        Log($"OnAuthResult → {auth} ({message.Code})");
                        authenticated = auth == AuthResult.Success;
                        if (!authenticated)
                        {
                            Log("Tjek tokenets udløb, tilladelser og den konto, der er logget ind i Zoom.");
                            CloseSession();
                        }
                        break;
                    case ZoomBridge.Event.Connection:
                        var status = (ConnectionStatus)message.Code;
                        Log($"OnIPCConnectStatusChanged → {status} ({message.Code})");
                        ipcConnected = status == ConnectionStatus.Connected;
                        if (status == ConnectionStatus.Timeout || status == ConnectionStatus.Disconnected)
                            CloseSession();
                        break;
                    case ZoomBridge.Event.Result:
                        if (message.RequestId == requestId)
                            pendingResult?.TrySetResult((Result)message.Code);
                        break;
                    case ZoomBridge.Event.Meeting:
                        Log($"OnMeetingStatusChanged → {MeetingStatusText(message.Code)}");
                        break;
                    case ZoomBridge.Event.ShareStarted:
                        Log("OnStartSendShare → Zoom deler skærm eller andet indhold.");
                        break;
                    case ZoomBridge.Event.ShareStopped:
                        Log("OnStopSendShare → Zoom har stoppet delingen.");
                        break;
                    case ZoomBridge.Event.AudioStarted:
                        Log("OnStartShareAudio → Zoom deler computerlyd.");
                        break;
                    case ZoomBridge.Event.AudioStopped:
                        Log("OnStopShareAudio → Zoom har stoppet deling af computerlyd.");
                        break;
                    case ZoomBridge.Event.PauseChanged:
                        Log($"OnShareSendStatusChanged → pause {OnOff(message.Code != 0)}");
                        break;
                }
            }

            if (sessionOpen && !Connected && DateTime.UtcNow >= connectDeadline)
            {
                Log("Zoom svarede ikke inden for 25 sekunder. Tjek, at Zoom Workplace er åbent og logget ind.");
                CloseSession();
            }
            UpdateControls();
        }

        private async Task RunExclusiveAsync(Func<Task> action)
        {
            if (busy || !Connected)
                return;

            busy = true;
            UpdateControls();
            try
            {
                await action();
            }
            finally
            {
                busy = false;
                if (!IsDisposed && !Disposing)
                    UpdateControls();
            }
        }

        private async Task StartSharingAsync()
        {
            if (!(screenBox.SelectedItem is Display display) || !IsScreenConnected(display))
            {
                Log("Vælg en tilsluttet skærm. Brug Opdater skærme efter ændringer.");
                return;
            }

            bool sound = soundBox.Checked;
            bool optimize = optimizeBox.Checked;
            var audioMode = (AudioMode)audioModeBox.SelectedIndex;
            Log($"Valgt {display}. Computerlyd {OnOff(sound)}. Videooptimering {OnOff(optimize)}.");

            if (!await SendAsync(Command.CanStart, "CanStartShare") ||
                !await SendAsync(Command.ComputerSound, "EnableShareComputerSoundFeature", sound ? 1 : 0) ||
                (sound && audioMode != AudioMode.ZoomDefault &&
                    !await SendAsync(Command.AudioMode, "SetAudioShareMode", (int)audioMode)) ||
                !await SendAsync(Command.OptimizeVideo, "EnableOptimizeForSharedVideoFeature", optimize ? 1 : 0))
                return;

            if (!IsScreenConnected(display))
            {
                Log("Den valgte skærm forsvandt. Opdater skærmlisten, og vælg skærmen igen.");
                return;
            }

            await SendAsync(Command.StartMonitor, "StartMonitorShare", monitor: display.DeviceName);
        }

        private async Task<bool> SendAsync(Command command, string name, int option = 0, string monitor = null)
        {
            if (!Connected)
                return false;

            var completion = new TaskCompletionSource<Result?>(TaskCreationOptions.RunContinuationsAsynchronously);
            pendingResult = completion;
            try
            {
                var dispatch = RunZoomShareCommand(command, ++requestId, option, monitor);
                Log($"{name} → {DispatchText(dispatch)}");
                if (dispatch != Dispatch.Accepted)
                    return false;

                if (await Task.WhenAny(completion.Task, Task.Delay(TimeSpan.FromSeconds(12))) != completion.Task)
                {
                    Log($"{name} → intet svar efter 12 sekunder. Se den aktuelle deling i Zoom.");
                    return false;
                }

                var result = await completion.Task;
                if (!result.HasValue)
                    return false;
                Log($"{name} → svar {result.Value} ({(int)result.Value})");
                return result == Result.Success;
            }
            finally
            {
                pendingResult = null;
            }
        }

        private void ReadZoomStatus()
        {
            if (!Connected)
                return;

            Log($"GetMeetingStatus → {MeetingStatusText(GetZoomMeetingStatus())}");
            int options = GetZoomShareOptions();
            if (options < 0)
            {
                Log("Zooms delingsfunktioner er ikke tilgængelige. Deltag i et møde, og prøv igen.");
                return;
            }

            Log($"Computerlyd {OnOff((options & 2) != 0)}. Understøttes {YesNo((options & 1) != 0)}.");
            Log($"Videooptimering {OnOff((options & 8) != 0)}. Understøttes {YesNo((options & 4) != 0)}.");
        }

        private void UpdateControls()
        {
            bool signingIn = loginCancellation != null;
            connectButton.Text = sessionOpen ? "Afbryd forbindelse" : "Forbind med token";
            connectButton.Enabled = !busy && !signingIn;
            tokenBox.Enabled = !sessionOpen && !signingIn;
            clientIdBox.Enabled = !sessionOpen && !signingIn;
            loginButton.Text = signingIn ? "Annuller login" : "Log ind med Zoom";
            loginButton.Enabled = !sessionOpen && !busy;
            forgetLoginButton.Enabled = hasSavedLogin && !signingIn && !busy;
            connectionLabel.Text = Connected ? "Forbundet til Zoom Workplace."
                : sessionOpen ? "Venter på godkendelse fra Zoom."
                : signingIn ? "Venter på Zoom-login."
                : "Åbn Zoom Workplace, log ind, og deltag i et testmøde.";
            startButton.Enabled = Connected && !busy && screenBox.SelectedIndex >= 0;
            stopButton.Enabled = Connected && !busy;
            pauseButton.Enabled = Connected && !busy;
            statusButton.Enabled = Connected && !busy;
            refreshButton.Enabled = !busy;
            screenBox.Enabled = !busy;
            soundBox.Enabled = !busy;
            optimizeBox.Enabled = !busy;
            audioModeBox.Enabled = !busy && soundBox.Checked;
        }

        private void Log(string message) => logBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");

        private static bool IsScreenConnected(Display display) =>
            Screen.AllScreens.Any(screen => screen.DeviceName == display.DeviceName);

        private static string OnOff(bool value) => value ? "til" : "fra";

        private static string YesNo(bool value) => value ? "ja" : "nej";

        private static string DispatchText(Dispatch dispatch)
        {
            switch (dispatch)
            {
                case Dispatch.Accepted: return "sendt";
                case Dispatch.ToolkitUnavailable: return "delingsfunktioner utilgængelige";
                default: return "afvist af SDK'et";
            }
        }

        private static string MeetingStatusText(int code)
        {
            switch (code)
            {
                case -1: return "utilgængelig";
                case 0: return "intet aktivt møde (0)";
                case 3: return "i mødet (3)";
                case 7: return "mødet er afsluttet (7)";
                case 10: return "i venteværelset (10)";
                default: return code.ToString();
            }
        }

        private sealed class Display
        {
            private readonly Screen screen;
            public string DeviceName => screen.DeviceName;

            public Display(Screen screen) => this.screen = screen;

            public override string ToString()
            {
                string device = DeviceName.StartsWith(@"\\.\DISPLAY", StringComparison.OrdinalIgnoreCase)
                    ? $"Skærm {DeviceName.Substring(11)}"
                    : DeviceName;
                var bounds = screen.Bounds;
                string primary = screen.Primary ? ", primær" : "";
                return $"{device}  ·  {bounds.Width} × {bounds.Height}  ·  ({bounds.X}, {bounds.Y}){primary}";
            }
        }
    }
}
