using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows.Automation;

namespace CameraControlStudio
{
    static class ZoomSharing
    {
        const string ScreenName = "Second screen, share your second screen";
        const string ScreensName = "Entire screen Sharing options list box";
        const string SoundName = "Share sound";
        const string VideoName = "Optimize for video sharing";

        public static void Start(CancellationToken cancellation)
        {
            var windows = FindZoomWindows();
            if (FindStopButtons(windows).Length > 0)
                throw Failure("Stop the current share in Zoom first.");

            var dialog = FindDialog(windows);
            if (dialog == null)
            {
                var openers = windows.Where(window => window.Current.Name == "Zoom Meeting")
                    .SelectMany(window => Controls(window, ControlType.Button))
                    .Where(button => IsNamed(button, "Share", "Share Screen", "Share (Alt+S)"));
                Invoke(Unique(openers), "Open Share in your Zoom meeting and try again.", cancellation);
                dialog = WaitFor(() => FindDialog(FindZoomWindows()), cancellation)
                    ?? throw Failure("Open Share in your Zoom meeting and try again.");
            }

            var screens = FindScreens(dialog);
            var screen = Unique(Controls(screens, ControlType.ListItem).Where(item => IsNamed(item, ScreenName)));
            var selection = Pattern<SelectionItemPattern>(screen, SelectionItemPattern.Pattern)
                ?? throw Failure("Zoom could not select screen 2.");
            if (!selection.Current.IsSelected)
            {
                cancellation.ThrowIfCancellationRequested();
                selection.Select();
            }
            if (WaitFor(() => selection.Current.IsSelected ? selection : null, cancellation) == null)
                throw Failure("Zoom could not select screen 2.");

            var sound = EnableOption(dialog, SoundName, cancellation);
            var video = EnableOption(dialog, VideoName, cancellation);
            var share = WaitFor(() => Unique(Controls(dialog, ControlType.Button)
                .Where(button => IsNamed(button, "Share Screen 2"))), cancellation);

            if (!selection.Current.IsSelected || sound.Current.ToggleState != ToggleState.On ||
                video.Current.ToggleState != ToggleState.On)
                throw Failure("Zoom could not confirm screen 2, sound and video optimization.");

            Invoke(share, "Zoom could not confirm screen 2, sound and video optimization.", cancellation);
        }

        public static void Stop(CancellationToken cancellation)
        {
            Invoke(Unique(FindStopButtons(FindZoomWindows())),
                "Zoom's Stop Share button is unavailable. Use it in Zoom to stop sharing.", cancellation);
        }

        static AutomationElement[] FindZoomWindows()
        {
            var processes = Process.GetProcessesByName("Zoom");
            try
            {
                return processes.SelectMany(process => AutomationElement.RootElement.FindAll(TreeScope.Children,
                    new PropertyCondition(AutomationElement.ProcessIdProperty, process.Id))
                    .Cast<AutomationElement>()).ToArray();
            }
            finally
            {
                foreach (var process in processes)
                    process.Dispose();
            }
        }

        static AutomationElement[] FindStopButtons(AutomationElement[] windows) =>
            windows.SelectMany(window => Controls(window, ControlType.Button))
                .Where(button => IsNamed(button, "Stop Share", "Stop Sharing", "Stop Share (Alt+S)")).ToArray();

        static AutomationElement FindDialog(AutomationElement[] windows) =>
            Unique(windows.Where(window => FindScreens(window) != null));

        static AutomationElement FindScreens(AutomationElement window) =>
            Unique(Controls(window, ControlType.List)
                .Where(list => list.Current.Name.StartsWith(ScreensName, StringComparison.OrdinalIgnoreCase)));

        static TogglePattern EnableOption(AutomationElement dialog, string name, CancellationToken cancellation)
        {
            var option = Unique(Controls(dialog, ControlType.CheckBox).Where(box =>
                IsNamed(box, name) || box.Current.Name.StartsWith(name + " ", StringComparison.OrdinalIgnoreCase)));
            var toggle = Pattern<TogglePattern>(option, TogglePattern.Pattern);
            if (toggle == null)
                throw Failure("Zoom could not confirm screen 2, sound and video optimization.");

            if (toggle.Current.ToggleState == ToggleState.Off)
            {
                cancellation.ThrowIfCancellationRequested();
                toggle.Toggle();
            }
            return WaitFor(() => toggle.Current.ToggleState == ToggleState.On ? toggle : null, cancellation)
                ?? throw Failure("Zoom could not confirm screen 2, sound and video optimization.");
        }

        static AutomationElement[] Controls(AutomationElement root, ControlType type) =>
            root.FindAll(TreeScope.Descendants, new AndCondition(
                new PropertyCondition(AutomationElement.ControlTypeProperty, type),
                new PropertyCondition(AutomationElement.ProcessIdProperty, root.Current.ProcessId)))
                .Cast<AutomationElement>().ToArray();

        static AutomationElement Unique(IEnumerable<AutomationElement> matches)
        {
            var candidates = matches.Take(2).ToArray();
            return candidates.Length == 1 ? candidates[0] : null;
        }

        static bool IsNamed(AutomationElement element, params string[] names) =>
            names.Contains(element.Current.Name, StringComparer.OrdinalIgnoreCase);

        static T Pattern<T>(AutomationElement element, AutomationPattern pattern) where T : class =>
            element != null && element.Current.IsEnabled && element.TryGetCurrentPattern(pattern, out object value)
                ? (T)value : null;

        static void Invoke(AutomationElement element, string error, CancellationToken cancellation)
        {
            var invoke = Pattern<InvokePattern>(element, InvokePattern.Pattern) ?? throw Failure(error);
            cancellation.ThrowIfCancellationRequested();
            invoke.Invoke();
        }

        static T WaitFor<T>(Func<T> read, CancellationToken cancellation) where T : class
        {
            var elapsed = Stopwatch.StartNew();
            do
            {
                cancellation.ThrowIfCancellationRequested();
                var result = read();
                if (result != null)
                    return result;
                cancellation.WaitHandle.WaitOne(100);
            } while (elapsed.Elapsed < TimeSpan.FromSeconds(3));
            return null;
        }

        static ZoomSharingException Failure(string message) => new ZoomSharingException(message);
    }

    sealed class ZoomSharingException : Exception
    {
        public ZoomSharingException(string message) : base(message) { }
    }
}
