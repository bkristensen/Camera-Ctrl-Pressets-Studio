using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CameraControlStudio
{
    public partial class MainForm
    {
        const int WmHotkey = 0x0312;
        const uint AltModifier = 0x0001;
        const uint CtrlModifier = 0x0002;
        const uint ShiftModifier = 0x0004;
        const uint NoRepeat = 0x4000;

        readonly Dictionary<int, Keys> presetShortcuts = new Dictionary<int, Keys>();
        IntPtr shortcutWindow;

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool RegisterHotKey(IntPtr window, int id, uint modifiers, uint key);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool UnregisterHotKey(IntPtr window, int id);

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SyncPresetShortcuts();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            foreach (int id in presetShortcuts.Keys)
                UnregisterHotKey(shortcutWindow, id);
            presetShortcuts.Clear();
            shortcutWindow = IntPtr.Zero;
            base.OnHandleDestroyed(e);
        }

        static uint ShortcutModifiers(Keys shortcut)
        {
            return ((shortcut & Keys.Control) != 0 ? CtrlModifier : 0)
                | ((shortcut & Keys.Alt) != 0 ? AltModifier : 0)
                | ((shortcut & Keys.Shift) != 0 ? ShiftModifier : 0);
        }

        static int ShortcutId(Keys shortcut) =>
            (int)(ShortcutModifiers(shortcut) << 8) | (int)(shortcut & Keys.KeyCode);

        bool TryRegisterPresetShortcut(Keys shortcut)
        {
            int id = ShortcutId(shortcut);
            if (presetShortcuts.ContainsKey(id))
                return true;

            shortcutWindow = Handle;
            if (!RegisterHotKey(shortcutWindow, id, ShortcutModifiers(shortcut) | NoRepeat, (uint)(shortcut & Keys.KeyCode)))
                return false;
            presetShortcuts.Add(id, shortcut);
            return true;
        }

        void SyncPresetShortcuts()
        {
            if (!loaded || documentationMode || !IsHandleCreated)
                return;

            var wanted = new HashSet<Keys>(Permanent.Select(p => (Keys)p.Shortcut).Where(PresetShortcut.IsSupported));
            foreach (var registration in presetShortcuts.ToArray())
            {
                if (wanted.Contains(registration.Value))
                    continue;
                UnregisterHotKey(shortcutWindow, registration.Key);
                presetShortcuts.Remove(registration.Key);
            }

            foreach (var shortcut in wanted)
                TryRegisterPresetShortcut(shortcut);
        }

        string ValidatePresetShortcut(Keys shortcut, Preset except = null)
        {
            if (shortcut == Keys.None)
                return null;

            var other = Permanent.FirstOrDefault(p => p != except && p.Shortcut == (int)shortcut);
            if (other != null)
                return string.Format(UiText.Translate("This shortcut is already assigned to {0}.", "This shortcut is already assigned to {0}."), other.Name);

            return TryRegisterPresetShortcut(shortcut) ? null
                : UiText.Translate("This shortcut is unavailable. Windows or another app may be using it.",
                    "This shortcut is unavailable. Windows or another app may be using it.");
        }

        protected override void WndProc(ref Message message)
        {
            if (message.Msg != WmHotkey || !presetShortcuts.TryGetValue(message.WParam.ToInt32(), out var shortcut))
            {
                base.WndProc(ref message);
                return;
            }

            if (!loaded || !Enabled || Application.OpenForms.Cast<Form>().Any(form => form.Modal))
                return;
            var preset = Permanent.FirstOrDefault(p => p.Shortcut == (int)shortcut);
            if (preset == null)
                return;
            if (settings.streamingCheck.Checked && !permission.Approved)
            {
                SetActionStatus(UiText.Translate("Confirm streaming before using a shortcut.", "Confirm streaming before using a shortcut."), settings.Visible);
                return;
            }

            var row = new RowItem { Preset = preset, DeviceId = CameraId };
            RunAction(() => Recall(row), settings.Visible, showDialogs: false);
        }
    }
}
