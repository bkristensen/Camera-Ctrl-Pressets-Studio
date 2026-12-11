# Bygg och publicera Camera Control Studio

[Produktöversikt](https://camera-control-studio.briankristensen.dk/?lang=sv)

*Skriven för Camera Control Studio 1.1.5.*

Kör kommandona i mappen med `Camera-Control-Pressets-Studio.sln`. Använd Windows och PowerShell för installationsprogram och Windows-tester.

## Förbered utgåvan

1. Utgå från den commit som ska släppas. Stäng programmet före bygge eller uppgraderingstest.
2. Installera .NET 8 SDK enligt `global.json`. Använd Inno Setup 6 eller 7 för installationsprogrammet. Använd Windows SDK för SignTool eller MakeAppx.
3. Kontrollera verktygen med `./scripts/setup-dev.ps1 -CheckOnly`. På en ny dator återställer skriptet de låsta paketen och bygger den portabla utgåvan.
4. Ange versionen i `Directory.Build.props` och uppdatera `CHANGELOG.md`. Installationsskriptet hämtar standardversionen från byggegenskaperna. Använd en separat fyrdelad Store-version för MSIX.

## Bygg GitHub-paketen

| Paket | Kommando | Resultat |
| --- | --- | --- |
| Portabel ZIP | `./scripts/build.ps1` | `artifacts/Camera-Control-Studio-portable.zip` |
| ZIP och Inno-installation | `./scripts/build-installer.ps1` | ZIP och `artifacts/installers/CamCtrlStudio-Setup-<version>.exe` |

`build.ps1` kontrollerar översättningarna, bygger Release med låsta beroenden, kör testerna och skapar ZIP-filen. Programfilen ligger i `CameraControlStudio/bin/Release/net48` och de förberedda filerna i `artifacts/portable/Camera-Control-Studio`. Publicera hela ZIP-filen med konfiguration, bibliotek och guider.

Ange certifikatets tumavtryck och sökvägen till SignTool om du signerar med ett certifikat i den aktuella användarens certifikatlager.

```powershell
$thumbprint = '<certifikatets tumavtryck>'
$signtool = '<fullständig sökväg till signtool.exe>'
./scripts/build-installer.ps1 -CertificateThumbprint $thumbprint -SignToolPath $signtool
```

Använd samma argument med `build.ps1` för bara ZIP. Se [SignPath](../SIGNPATH.md) för sponsrad signering. Märk osignerade paket tydligt.

## Testa på Windows

1. Packa upp ZIP-filen i en ny mapp och starta programmet därifrån. Öppna **?** med inställningarna stängda och öppna. Med [WebView2](https://developer.microsoft.com/microsoft-edge/webview2/) kan du testa navigering och utskrift till PDF. Kontrollera titel, datum och tid, version, projektadress och sidnummer. Testa även start, positioner, kamerareglage och profilspråk.
2. Testa installationsprogrammet på ett rent Windows-testkonto. Kontrollera genvägarna i Start, de 18 guiderna och att installation, uppgradering och avinstallation fungerar. Profiler ska finnas kvar efter uppgradering.
3. Följ [checklistan](../RELEASE-CHECKLIST.md). Kontrollera eventuella signaturer med SignTool. Beräkna kontrollsummor efter signering och paketering.

## Förbered GitHub-nedladdningarna

```powershell
$version = '1.1.4'
$release = "artifacts/releases/$version"
New-Item -ItemType Directory -Path $release -Force | Out-Null
$zip = "Camera-Control-Studio-$version-portable.zip"
$installer = "CamCtrlStudio-Setup-$version.exe"
Copy-Item 'artifacts/Camera-Control-Studio-portable.zip' (Join-Path $release $zip)
Copy-Item "artifacts/installers/$installer" $release
@($zip, $installer) | ForEach-Object {
    $hash = Get-FileHash -LiteralPath (Join-Path $release $_) -Algorithm SHA256
    '{0}  {1}' -f $hash.Hash.ToLowerInvariant(), $_
} | Set-Content -LiteralPath (Join-Path $release 'SHA256SUMS.txt') -Encoding ascii
```

Anpassa versionen till utgåvan. Hoppa över installationsraderna om du bara publicerar ZIP. Den versionsmärkta mappen innehåller färdiga paket och SHA-256-filen.

## Publicera på GitHub

1. Uppdatera versionsunderrubriker och översättningar. Committa version, ändringslogg, guider och kod. Skapa ett [utkast på GitHub](https://github.com/bkristensen/Camera-Ctrl-Pressets-Studio/releases) med en tagg som `v1.1.4` på den testade commiten.
2. Kopiera den aktuella ändringsloggen till versionsnoterna och ange om paketen är signerade. Välj prerelease för förhandsversioner.
3. Bifoga ZIP, installationsfil och `SHA256SUMS.txt`. Kontrollera filnamnen och verifiera nedladdningarna före publicering.

## Andra byggalternativ

- `./scripts/capture-docs.ps1` tar skärmbilder med demodata för alla 18 språk i `docs/images/screenshots/<version>/<språk>/`.
- `./scripts/build-docker.ps1` bygger och kör tester i Docker. ZIP-filen hamnar i `artifacts/docker/`.
- `./scripts/build-msix.ps1` skapar en osignerad MSIX-kandidat med rätt Partner Center-identitet och paketversion. Följ [Store-checklistan](../MSIX-AND-STORE.md).
- `Install.ps1` i den portabla ZIP-filen kan installera programmet för den aktuella användaren.
