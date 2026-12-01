using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CameraControlStudio
{
    public partial class SettingsForm : AppForm
    {
        readonly Size preferredMinimumSize;
        readonly Size initialSize;
        bool hasPlacement;
        bool wasMaximized;
        bool updatingShortcuts;

        public SettingsForm()
        {
            InitializeComponent();
            if (InDesigner)
                return;

            preferredMinimumSize = MinimumSize;
            initialSize = Size;
            FormText.Translate(this);
            closeSettings.Click += (sender, args) => Close();
            createDesktopShortcut.Click += async (sender, args) => await UpdateShortcutsAsync(async () =>
            {
                await Task.Run(AppShortcuts.CreateDesktopShortcut);
                return true;
            }, "Windows could not create the desktop shortcut. Check the desktop folder and try again.");
            pinToTaskbar.Click += async (sender, args) => await UpdateShortcutsAsync(AppShortcuts.PinTaskbarAsync,
                "To pin manually, right-click the app icon on the taskbar and choose Pin to taskbar.");
            pinToStart.Click += async (sender, args) => await UpdateShortcutsAsync(AppShortcuts.PinStartAsync,
                "To pin manually, right-click the app in Start and choose Pin to Start. For a portable copy, right-click the app file in File Explorer.");
        }

        internal void ShowFor(Form owner, bool documentationMode = false)
        {
            if (Visible)
            {
                Activate();
                return;
            }

            presetCategories.SelectedIndex = 0;
            settingsCategories.SelectedIndex = 0;
            imageCategories.SelectedIndex = 0;
            contactCategories.SelectedIndex = 0;
            settingsTabs.SelectedIndex = 0;
            SetStatus("");
            if (!hasPlacement)
            {
                var work = Screen.FromControl(owner).WorkingArea;
                var size = new Size(Math.Min(initialSize.Width, work.Width), Math.Min(initialSize.Height, work.Height));
                int left = work.Right - owner.Right >= size.Width ? owner.Right : owner.Left - size.Width;
                left = Math.Max(work.Left, Math.Min(left, work.Right - size.Width));
                int top = Math.Max(work.Top, Math.Min(owner.Top, work.Bottom - size.Height));
                Bounds = new Rectangle(new Point(left, top), size);
                hasPlacement = true;
            }
            Show(owner);
            if (!documentationMode)
                _ = UpdateShortcutsAsync();
        }

        async Task UpdateShortcutsAsync(Func<Task<bool>> action = null, string help = null)
        {
            if (updatingShortcuts)
                return;

            updatingShortcuts = true;
            createDesktopShortcut.Enabled = pinToTaskbar.Enabled = pinToStart.Enabled = false;
            try
            {
                bool completed = action == null || await TryShortcutOperationAsync(action);
                bool desktopExists = await TryShortcutOperationAsync(() => Task.Run(AppShortcuts.DesktopShortcutExists));
                bool taskbarPinned = await TryShortcutOperationAsync(AppShortcuts.IsTaskbarPinnedAsync);
                bool startPinned = await TryShortcutOperationAsync(AppShortcuts.IsStartPinnedAsync);
                if (IsDisposed || Disposing)
                    return;

                createDesktopShortcut.Enabled = !desktopExists;
                pinToTaskbar.Enabled = !taskbarPinned;
                pinToStart.Enabled = !startPinned;
                if (!completed && Visible)
                    ShowMessage(UiText.Translate(help, help), shortcutsGroup.Text, icon: MessageBoxIcon.Information);
            }
            finally
            {
                updatingShortcuts = false;
            }
        }

        static async Task<bool> TryShortcutOperationAsync(Func<Task<bool>> operation)
        {
            try
            {
                return await operation();
            }
            catch (Exception error)
            {
                DiagnosticLog.Current.Write("WARNING", "Check or create application shortcut", error);
                return false;
            }
        }

        internal void ApplyPlacement(ProfileLayout layout)
        {
            hasPlacement = layout?.HasBounds == true;
            wasMaximized = false;
            WindowState = FormWindowState.Normal;
            if (hasPlacement)
            {
                ProfileWindow.Apply(this, layout, preferredMinimumSize);
                wasMaximized = layout.Maximized;
            }
        }

        internal ProfileLayout CapturePlacement()
        {
            if (!hasPlacement)
                return null;

            var placement = new ProfileLayout();
            ProfileWindow.Capture(this, placement, wasMaximized);
            return placement;
        }

        internal void SetStatus(string message)
        {
            settingsStatus.Text = message;
            settingsStatus.AccessibleDescription = message;
        }

        protected override void OnResize(EventArgs e)
        {
            if (WindowState != FormWindowState.Minimized)
                wasMaximized = WindowState == FormWindowState.Maximized;
            base.OnResize(e);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.CloseReason == CloseReason.UserClosing && !e.Cancel)
            {
                e.Cancel = true;
                Hide();
            }
        }
    }
}
