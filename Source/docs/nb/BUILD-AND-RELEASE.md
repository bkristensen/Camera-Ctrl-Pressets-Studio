# Bygg og publiser Camera Control Studio

[Produktoversikt](https://camera-control-studio.briankristensen.dk/?lang=nb)

*Skrevet for Camera Control Studio 1.1.5.*

Kjør kommandoene fra mappen med `Camera-Control-Pressets-Studio.sln`. Bruk Windows og PowerShell for installasjonsprogrammet og Windows-testene.

## Forbered utgivelsen

1. Start fra commiten som skal utgis. Lukk appen før du bygger eller tester en oppgradering.
2. Installer .NET 8 SDK fra `global.json`. Bruk Inno Setup 6 eller 7 for installasjonsprogrammet. Bruk Windows SDK for SignTool eller MakeAppx.
3. Kontroller verktøyene med `./scripts/setup-dev.ps1 -CheckOnly`. På en ny maskin gjenoppretter skriptet de låste pakkene og bygger den portable utgaven.
4. Sett versjonen i `Directory.Build.props` og oppdater `CHANGELOG.md`. Installasjonsskriptet henter standardversjonen fra byggeegenskapene. Bruk en separat firedelt Store-versjon for MSIX.

## Bygg GitHub-pakkene

| Pakke | Kommando | Resultat |
| --- | --- | --- |
| Portabel ZIP | `./scripts/build.ps1` | `artifacts/Camera-Control-Studio-portable.zip` |
| ZIP og Inno-installasjon | `./scripts/build-installer.ps1` | ZIP og `artifacts/installers/CamCtrlStudio-Setup-<versjon>.exe` |

`build.ps1` kontrollerer oversettelsene, bygger Release med låste avhengigheter, kjører testene og lager ZIP. Programfilen ligger i `CameraControlStudio/bin/Release/net48` og de klargjorte filene i `artifacts/portable/Camera-Control-Studio`. Publiser hele ZIP-filen med innstillinger, biblioteker og veiledninger.

For signering med et sertifikat i den gjeldende brukerens sertifikatlager, oppgi sertifikatavtrykket og stien til SignTool.

```powershell
$thumbprint = '<sertifikatavtrykk>'
$signtool = '<full sti til signtool.exe>'
./scripts/build-installer.ps1 -CertificateThumbprint $thumbprint -SignToolPath $signtool
```

Bruk de samme argumentene med `build.ps1` for bare ZIP. Se [SignPath](../SIGNPATH.md) for sponset signering. Merk usignerte pakker tydelig.

## Test på Windows

1. Pakk ut ZIP i en ny mappe. Start programmet derfra. Åpne **?** med innstillingene både lukket og åpne. Med [WebView2](https://developer.microsoft.com/microsoft-edge/webview2/) installert kan du kontrollere navigasjon og utskrift til PDF. Kontroller tittel, dato og tid, versjon, prosjektadresse og sidetall. Test også oppstart, posisjoner, kamerastyring og profilspråk.
2. Test installasjonsprogrammet på en ren Windows-testkonto. Kontroller Start-snarveiene, alle 18 veiledninger og at installasjon, oppgradering og avinstallasjon fungerer. En oppgradering skal beholde profiler.
3. Følg [sjekklisten](../RELEASE-CHECKLIST.md). Kontroller signaturer med SignTool for signerte filer. Beregn kontrollsummer etter signering og pakking.

## Klargjør GitHub-nedlastingene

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

Tilpass versjonen til utgivelsen. Utelat installasjonslinjene ved en utgivelse med bare ZIP. Den versjonerte mappen inneholder de ferdige pakkene og SHA-256-filen.

## Publiser på GitHub

1. Oppdater versjonsundertitler og oversettelser. Commit versjon, endringslogg, veiledninger og kode. Lag et [utkast på GitHub](https://github.com/bkristensen/Camera-Ctrl-Pressets-Studio/releases) med en tagg som `v1.1.4` på den testede commiten.
2. Kopier endringsloggen til den relevante utgivelsen. Oppgi om pakkene er signert. Merk bare forhåndsversjoner som prerelease.
3. Legg ved ZIP, installasjonsfil og `SHA256SUMS.txt`. Kontroller filnavn, last ned og verifiser filene før du publiserer.

## Andre byggevalg

- `./scripts/capture-docs.ps1` lager skjermbilder av demodata for alle 18 språk i `docs/images/screenshots/<versjon>/<språk>/`.
- `./scripts/build-docker.ps1` bygger og kjører logikktester i Docker. ZIP-filen ligger i `artifacts/docker/`.
- `./scripts/build-msix.ps1` lager en usignert MSIX-kandidat for Store med riktig Partner Center-identitet og pakkeversjon. Følg [Store-sjekklisten](../MSIX-AND-STORE.md).
- `Install.ps1` følger med den portable ZIP-filen og kan installere programmet for gjeldende bruker.
