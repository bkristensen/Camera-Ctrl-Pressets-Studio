# Camera Control Studio

**[Install from Microsoft Store](https://apps.microsoft.com/detail/9mt38s8kmwlv)**

Camera Control Studio moves and zooms a compatible camera on Windows. Save views of a speaker, stage or demo table. Switch between them with one click during a meeting, recording or live stream.

Use your video app to see or record the picture. Camera Control Studio controls the camera through its Windows driver. The driver determines which controls you can use.

![Main window with the camera arrows and zoom slider on the left and saved views on the right](docs/images/screenshots/1.1.2/en/main.png)

**Source version 1.1.3.** See the [validation notes](docs/VALIDATION.md) for the checks that were run.

| Language | Set up | Daily use |
| --- | --- | --- |
| English | [Setup](docs/en/SETUP.md) | [Daily use](docs/en/DAILY-USE.md) |
| Dansk | [Opsætning](docs/da/SETUP.md) | [Daglig brug](docs/da/DAILY-USE.md) |
| Deutsch | [Einrichtung](docs/de/SETUP.md) | [Tägliche Nutzung](docs/de/DAILY-USE.md) |

The app includes [user guides for all 15 supported languages](docs/USER-GUIDES.md). See the [screenshots](docs/SCREENSHOTS.md) for each settings tab and subtab.

## Contents

- [Use](#use)
- [Build](#build)
- [Contribute](#contribute)
- [Code signing policy](#code-signing-policy)

## Use

Start with the [setup guide](docs/en/SETUP.md) to install the app and choose a camera. Read [Daily use](docs/en/DAILY-USE.md) to save and recall camera views.

## Build

Open **`Camera-Control-Pressets-Studio.sln`** in Visual Studio. Import `.vsconfig` in Visual Studio Installer for the .NET desktop workload. Install the .NET 8 SDK selected by `global.json` as well. Set **CameraControlStudio** as the startup project.

```powershell
./scripts/setup-dev.ps1
```

If WinGet is unavailable, install the SDK from [Microsoft](https://dotnet.microsoft.com/download/dotnet/8.0), reopen the terminal, then run the command above. The WinForms app targets .NET Framework 4.8. The tests target .NET 8.

[Build and release guide](docs/en/BUILD-AND-RELEASE.md) · [Visual editing](docs/en/DEVELOPMENT.md) · [Project details](docs/PROJECT.md) · [FAQ](faq.md) · [Troubleshooting](docs/en/TROUBLESHOOTING.md) · [Release checklist](docs/RELEASE-CHECKLIST.md)

## Contribute

[Report a bug or request a feature](https://github.com/bkristensen/Camera-Ctrl-Pressets-Studio/issues?q=is%3Aissue) · [Discuss an idea](https://github.com/bkristensen/Camera-Ctrl-Pressets-Studio/discussions) · [Buy me a coffee](https://buymeacoffee.com/brislingveo)

Brian Kristensen develops the app as open source. Anyone can read the source code. The MIT licence allows you to use, change and share it if you keep the copyright and licence notices.

Forks and pull requests are welcome. Keep the main workflow small: choose a profile, adjust the camera, recall a position. Put administrative features in Settings. See [Contributing](CONTRIBUTING.md).

## Code signing policy

Microsoft signs the Store package. See [distribution and Store checklist](docs/MSIX-AND-STORE.md) and [SignPath](docs/SIGNPATH.md).

[MIT licence](LICENSE) · [Third-party notices](THIRD-PARTY-NOTICES.md) · [Privacy](PRIVACY.md)
