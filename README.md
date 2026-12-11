# Camera Control Studio

**[Product overview](https://camera-control-studio.briankristensen.dk/?lang=en)** · [Install from Microsoft Store](https://apps.microsoft.com/detail/9mt38s8kmwlv) · [Guides in 15 languages](Source/docs/USER-GUIDES.md) · [FAQ](Source/faq.md)

![Camera Control Studio showing how the centre camera button acts as a joystick and how presets change the framing in a video meeting](Source/docs/images/app-zoom-banner.png)

Camera Control Studio is a Windows app for moving and zooming a compatible camera during meetings, recordings and live streams. Frame the speaker, the stage or the demo table. Save each view and switch between them with one click.

Use Zoom Workplace or your usual video app to see, share or record the picture. Camera Control Studio controls where the camera points and how far it zooms.

![Camera Control Studio main window with the camera arrows and zoom slider on the left and saved views on the right](Source/docs/images/screenshots/1.1.4/en/main.png)

## Contents

- [Why I built it](#why-i-built-it)
- [Install](#install)
- [Try your first camera move](#try-your-first-camera-move)
- [Check camera compatibility](#check-camera-compatibility)
- [Find a guide](#find-a-guide)
- [About the project](#about-the-project)

## Why I built it

I’ve watched Zoom meetings where a conversation started at the café table and the camera was still pointed somewhere else. Our webcam hangs upside down, so it was easy to move it the wrong way. Getting the pan and zoom right during a meeting could take a few tries, and sometimes the shot still had too much empty space.

I wanted people joining on Zoom to follow the conversation without thinking about the camera. With Camera Control Studio, you can frame the café table before the meeting, save the shot and bring it back with one click when the conversation moves there. Small movements help you fine-tune the shot, and you can reverse the controls if your camera hangs upside down.

If that sounds familiar, you’re welcome to try it for free and see how it works in your own meetings.

## Install

Open Camera Control Studio in the Microsoft Store app and choose **Get**. If you can’t open the Store app, use **Download** on the [Microsoft Store website](https://apps.microsoft.com/detail/9mt38s8kmwlv). Open the installer from **Downloads** in File Explorer or from the folder where you saved it. Follow the on-screen steps.

To remove the app, open **Installed apps** in Windows Settings and choose **Uninstall** next to Camera Control Studio. Your profiles and settings stay in your Windows account.

## Try your first camera move

1. Open your meeting or video app and choose your camera. Start the camera preview so you can see what changes.
2. Open Camera Control Studio. Double-click the camera button in the middle of the wheel and select the same camera.
3. Use the inner arrows for normal moves and the outer arrows for bigger moves. Use the magnifier buttons or the slider to zoom. Watch the picture in your video app.
4. Click **+** above the list to save the current view for this session. To keep it for later, open **Settings → Presets → Add permanent preset**.
5. Click **▶** next to a saved view to return to it. Yellow means the camera is moving. Green means the Windows camera driver reports that it reached the saved position. Check the picture in your video app.

A **preset** is a saved view. A **profile** keeps the settings for one camera setup together. For example, you can keep a profile for each room. See the [setup guide](Source/docs/en/SETUP.md) for profiles, picture settings and how fast the camera moves between saved views.

## Check camera compatibility

Start with the built-in camera preview to check the picture, pan, tilt, zoom and presets without a meeting. The Windows camera driver and your meeting or streaming app can affect the result. Share what works and where you ran into trouble. [Test your hardware](Source/docs/en/HARDWARE-TEST.md) · [Reported camera compatibility](Source/docs/COMPATIBILITY.md)

## Find a guide

| I want to | Guide |
| --- | --- |
| Check whether my webcam works without starting a meeting | [Test your hardware](Source/docs/en/HARDWARE-TEST.md) |
| Install the app and choose a camera | [Setup](Source/docs/en/SETUP.md) |
| Move the camera and use saved views | [Daily use](Source/docs/en/DAILY-USE.md) |
| Find a missing camera or fix a control | [Troubleshooting](Source/docs/en/TROUBLESHOOTING.md) |
| See what each tab looks like | [Screenshot index](Source/docs/SCREENSHOTS.md) |
| Read in a different language | [All 15 guide languages](Source/docs/USER-GUIDES.md) |

In the app, click **?** to open the guides.

## About the project

Brian Kristensen develops Camera Control Studio in Vejle Uhrhøj, Denmark. The app is **open source**, which means anyone can read the source code. The [MIT licence](LICENSE) lets you use, change and share the code if you keep the copyright and licence notices. To install and use the app, you need neither a GitHub account nor programming skills.

Use the [contact form](https://camera-control-studio.briankristensen.dk/?page=contact&lang=en&topic=issue) to report a bug or suggest a feature. Read the [source code on GitHub](https://github.com/bkristensen/Camera-Ctrl-Pressets-Studio) or see [Contributing](Source/CONTRIBUTING.md) to help with development.

[Source and build instructions](Source/README.md) · [Development guide](Source/docs/en/DEVELOPMENT.md) · [Build and release guide](Source/docs/en/BUILD-AND-RELEASE.md) · [Website development](Source/Website/README.md) · [Privacy](Source/PRIVACY.md) · [Third-party notices](Source/THIRD-PARTY-NOTICES.md)
