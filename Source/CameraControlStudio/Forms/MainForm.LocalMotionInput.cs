using System;
using System.Drawing;
using System.Windows.Forms;

namespace CameraControlStudio
{
    public partial class MainForm : IMessageFilter
    {
        const int WmKeyDown = 0x0100;
        const int WmKeyUp = 0x0101;
        const int WmMouseWheel = 0x020A;
        int zoomWheelRemainder;

        bool CanUseLocalMotionInput => loaded && Enabled && ContainsFocus && settings.localMotionShortcuts.Checked;

        bool IMessageFilter.PreFilterMessage(ref Message message)
        {
            if (message.Msg != WmKeyDown && message.Msg != WmKeyUp && message.Msg != WmMouseWheel)
                return false;
            if (!CanUseLocalMotionInput)
                return false;
            if (message.Msg == WmMouseWheel)
                return HandleZoomWheel(message);

            var key = (Keys)(message.WParam.ToInt64() & (int)Keys.KeyCode);
            if (message.Msg == WmKeyUp)
                return wheel.ReleaseKeyboardPan(key);
            var modifiers = ModifierKeys;
            return (modifiers == Keys.None || modifiers == Keys.Shift || modifiers == Keys.Control)
                && wheel.TryKeyboardPan(key, modifiers == Keys.Shift ? PanSpeed.Fast
                    : modifiers == Keys.Control ? PanSpeed.Fine : PanSpeed.Normal);
        }

        bool HandleZoomWheel(Message message)
        {
            int packed = unchecked((int)message.LParam.ToInt64());
            var pointer = new Point(unchecked((short)packed), unchecked((short)(packed >> 16)));
            var controls = mainSplit.Panel1;
            if (!controls.RectangleToScreen(controls.ClientRectangle).Contains(pointer))
                return false;

            const int wheelDetent = 120;
            zoomWheelRemainder += unchecked((short)(message.WParam.ToInt64() >> 16));
            int detents = zoomWheelRemainder / wheelDetent;
            zoomWheelRemainder %= wheelDetent;
            if (detents != 0)
                Run(() => Nudge("Zoom", Math.Sign(detents), Math.Abs(detents) * (int)settings.zoomSteps.Value));
            return true;
        }

        void ResetLocalMotionInput()
        {
            zoomWheelRemainder = 0;
            if (wheel.IsHoldingKeyboardDirection)
                wheel.CancelMovement();
        }
    }
}
