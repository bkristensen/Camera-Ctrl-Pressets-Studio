using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace CameraControlStudio
{
    internal static class PresetShortcut
    {
        internal static readonly Keys[] Choices = new[] { Keys.None }
            .Concat(Enumerable.Range((int)Keys.A, 26).Select(key => (Keys)key))
            .Concat(Enumerable.Range((int)Keys.D0, 10).Select(key => (Keys)key))
            .Concat(Enumerable.Range((int)Keys.NumPad0, 10).Select(key => (Keys)key))
            .Concat(Enumerable.Range((int)Keys.F1, 11).Select(key => (Keys)key))
            .ToArray();

        internal static bool IsSupported(Keys shortcut)
        {
            var key = shortcut & Keys.KeyCode;
            return key != Keys.None
                && Array.IndexOf(Choices, key) >= 0
                && (shortcut & ~(Keys.KeyCode | Keys.Control | Keys.Alt | Keys.Shift)) == 0
                && ((shortcut & (Keys.Control | Keys.Alt)) != 0 || (key >= Keys.F1 && key <= Keys.F11));
        }

        internal static string KeyName(Keys key)
        {
            if (key == Keys.None)
                return UiText.Translate("No shortcut", "No shortcut");
            if (key >= Keys.D0 && key <= Keys.D9)
                return ((int)key - (int)Keys.D0).ToString(CultureInfo.InvariantCulture);
            if (key >= Keys.NumPad0 && key <= Keys.NumPad9)
                return "Num " + ((int)key - (int)Keys.NumPad0).ToString(CultureInfo.InvariantCulture);
            return key.ToString();
        }

        internal static string Format(Keys shortcut)
        {
            return ((shortcut & Keys.Control) != 0 ? "Ctrl+" : "")
                + ((shortcut & Keys.Alt) != 0 ? "Alt+" : "")
                + ((shortcut & Keys.Shift) != 0 ? "Shift+" : "")
                + KeyName(shortcut & Keys.KeyCode);
        }
    }
}
