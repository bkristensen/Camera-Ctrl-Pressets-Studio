[English](../en/DAILY-USE.md) · [Dansk](../da/DAILY-USE.md) · [Deutsch](../de/DAILY-USE.md) · [All guide languages](../USER-GUIDES.md)

# Daily use

![Quick guide to moving and zooming the camera, recalling a preset, dragging with the centre button, and opening the full guide.](../images/screenshots/1.1.1/en/app-quick-guide.png)

*Written for Camera Control Studio 1.1.1.*

![Camera Control Studio showing how the centre camera button acts as a joystick and how presets change the framing in a video meeting](../images/app-zoom-banner.png)

[Troubleshooting](TROUBLESHOOTING.md)

Use Camera Control Studio to move and zoom your camera. Use your meeting or video app to see or record the picture. A **preset** saves one view. A **profile** keeps the camera and settings for one setup together.

Open your meeting or video app and choose your camera. Open Camera Control Studio. Choose your profile at the bottom. Double-click the camera button in the wheel and select the same camera. Check the picture in your video app as you move the camera.

![Direction wheel and zoom slider beside the preset list](../images/screenshots/1.1.1/en/main.png)

## Contents

- [General](#general)
- [1. Activate a preset](#1-activate-a-preset)
- [2. Fine-tune the framing](#2-fine-tune-the-framing)
- [3. Save a temporary preset](#3-save-a-temporary-preset)
- [4. Exit](#4-exit)
- [5. Report issues](#5-report-issues)
- [Error dialog](#error-dialog)

## General

Click **?** for help. Hover over a button to see its name and action. A direction locks at the last limit the camera can reach. [How the camera changes its viewing angle](SETUP.md#set-the-field-of-view)

## 1. Activate a preset

Click ▶ on a row in the preset list or double-click the name.
You can also select the row and press Enter.

| Colour | Meaning |
| --- | --- |
| Yellow | The app is moving the camera towards the preset. |
| Green | The camera driver reports that the saved coordinates have been reached. |
| Blue | The preset is not marked as active. |

Green means the driver reports the saved position and FOV, if saved. Check the picture in your stream. If the driver cannot confirm the shot in time, the row turns blue. Read the status message to see what happened.

## 2. Fine-tune the framing

### Pan

Use the inner arrows for normal moves. Use the outer arrows for larger moves. The diagonal arrows move the camera sideways and up or down at the same time. Hold an arrow to keep moving, then release it to stop.

![Direction wheel with two rings of arrows and the camera button in the centre](../images/screenshots/control%20wheel%20only.png)

### Camera button in the centre of the wheel

- **Double-click to choose a camera.** The camera list opens.
- **Hold and drag.** Start on the camera icon. Drag sideways to pan or up and down to tilt. Drag a little for slow movement or farther for faster movement, up to twice the fast speed. Release the button or move the pointer back to where you started to stop.

Under **Settings → Panning**, you can turn off dragging or switch to a single click for camera selection. Both options are saved in the active profile.

### Zoom

Use the magnifier buttons to zoom. Hold a button down to repeat the action.
Drag the slider to adjust the zoom as you move it.

### Restore full frame

Click the square button with the frame icon below the Zoom Out button. The camera zooms out as far as it can and selects its widest field of view if it supports that setting. This changes the camera picture. The app window keeps its size.

### Stop panning

Press Esc to stop a pan in progress.

> Manual pan, tilt or zoom cancels the move to the preset and clears the active colour.

### Arrow keys

Use the arrow keys when the wheel has focus. Hold Ctrl for fine moves or Shift for fast moves.

## 3. Save a temporary preset

Click **+** above the preset list, enter a name and save. The current position appears below the permanent presets.
Temporary presets have no icon. They last until you close the app and are kept separately for each profile and camera.

Select a temporary row and click **×** above the preset list to remove it. All temporary presets are removed when the app closes.
To use a position later, create it under **Settings → Presets**. You cannot edit or delete permanent presets in the main list.

## 4. Exit

If a control fails, read the message in the status area at the bottom. The camera may not support the feature or may be unavailable.

Close the app normally. The app remembers the active profile and window layout.

## 5. Report issues

Report problems or request features under **Contact & About → Contact**.

See [Setup](SETUP.md) for camera direction, permanent presets, image settings, profiles and movement steps.

## Error dialog

Close the dialog and try again if an unexpected error stops an action. If the dialog says the app will close, open it again.

![Error dialog with buttons to report the issue, find the log and close](../images/screenshots/1.1.1/en/error-dialog.png)

**Show log file** selects the diagnostic log in File Explorer if a log is available. **Report on GitHub** offers to save a support ZIP, then opens GitHub’s bug template. The ZIP can include a screenshot of the dialog, logs, profile and window settings, and a system report. Review it and attach it to the draft yourself.
