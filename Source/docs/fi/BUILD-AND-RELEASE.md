# Camera Control Studion koostaminen ja julkaisu

[Tuotteen yleiskatsaus](https://camera-control-studio.briankristensen.dk/?lang=fi)

*Kirjoitettu Camera Control Studion versiolle 1.1.5.*

Suorita komennot kansiosta, jossa on `Camera-Control-Pressets-Studio.sln`. Käytä Windowsia ja PowerShelliä asennusohjelman luomiseen ja Windows-testaukseen.

## Valmistele julkaisu

1. Aloita julkaisuun valitusta commitista. Sulje sovellus ennen koostamista tai päivitystestiä.
2. Asenna `global.json`-tiedostossa määritetty .NET 8 SDK. Käytä Inno Setup 6:ta tai 7:ää asennusohjelmaan. Käytä Windows SDK:ta SignToolia tai MakeAppxia varten.
3. Tarkista työkalut komennolla `./scripts/setup-dev.ps1 -CheckOnly`. Uudessa työasemassa komentosarja palauttaa lukitut paketit ja koostaa kannettavan version.
4. Aseta versio tiedostossa `Directory.Build.props` ja päivitä `CHANGELOG.md`. Asennuskomentosarja lukee oletusversion koontiominaisuuksista. MSIX tarvitsee erillisen neliosaisen Store-version.

## Koosta GitHub-paketit

| Paketti | Komento | Tulos |
| --- | --- | --- |
| Kannettava ZIP | `./scripts/build.ps1` | `artifacts/Camera-Control-Studio-portable.zip` |
| ZIP ja Inno-asennusohjelma | `./scripts/build-installer.ps1` | ZIP ja `artifacts/installers/CamCtrlStudio-Setup-<versio>.exe` |

`build.ps1` tarkistaa käännökset, koostaa Release-version lukituilla riippuvuuksilla, suorittaa testit ja luo ZIP-tiedoston. Suoritettava tiedosto on kansiossa `CameraControlStudio/bin/Release/net48` ja paketin tiedostot kansiossa `artifacts/portable/Camera-Control-Studio`. Julkaise koko ZIP, jossa on sovellusasetukset, kirjastot ja ohjeet.

Jos allekirjoitat nykyisen käyttäjän varmennesäilössä olevalla varmenteella, anna varmenteen sormenjälki ja SignToolin polku.

```powershell
$thumbprint = '<varmenteen sormenjälki>'
$signtool = '<signtool.exe-tiedoston koko polku>'
./scripts/build-installer.ps1 -CertificateThumbprint $thumbprint -SignToolPath $signtool
```

Käytä samoja parametreja `build.ps1`-komentosarjalle pelkkää ZIP-tiedostoa varten. Katso [SignPath-ohje](../SIGNPATH.md) sponsoroidusta allekirjoituksesta. Merkitse allekirjoittamattomat paketit selvästi.

## Testaa Windowsissa

1. Pura ZIP uuteen kansioon ja käynnistä sovellus sieltä. Avaa **?** asetusten ollessa sekä suljettuina että avoinna. Kun [WebView2](https://developer.microsoft.com/microsoft-edge/webview2/) on asennettu, testaa siirtyminen ja PDF-tulostus. Tarkista otsikko, aika, versio, projektin osoite ja sivunumerot. Testaa käynnistys, esiasetukset, kameran ohjaus ja profiilin kieli.
2. Testaa asennusohjelma puhtaalla Windowsin testitilillä. Tarkista Käynnistä-valikon pikakuvakkeet ja kaikki 18 ohjetta. Testaa asennus, päivitys ja poisto. Päivityksen on säilytettävä profiilit.
3. Noudata [julkaisun tarkistuslistaa](../RELEASE-CHECKLIST.md). Tarkista allekirjoitettujen tiedostojen allekirjoitukset SignToolilla. Laske tarkistussummat allekirjoituksen ja paketoinnin jälkeen.

## Valmistele GitHub-lataukset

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

Vaihda esimerkin versio julkaisun mukaan. Jätä asennusohjelman rivit pois, jos julkaiset vain ZIP-tiedoston. Versiokansiossa ovat valmiit paketit ja SHA-256-tiedosto.

## Julkaise GitHubissa

1. Päivitä ohjeiden versioalatunnisteet ja käännökset. Tallenna versio, muutosloki, ohjeet ja koodi commitiin. Luo [GitHub-julkaisuluonnos](https://github.com/bkristensen/Camera-Ctrl-Pressets-Studio/releases) ja lisää testattuun commitiin esimerkiksi tagi `v1.1.4`.
2. Kopioi version muutosloki julkaisutietoihin ja kerro, ovatko paketit allekirjoitettuja. Merkitse vain esikatseluversiot ennakkojulkaisuiksi.
3. Liitä ZIP, asennusohjelma ja `SHA256SUMS.txt`. Tarkista tiedostonimet ja ladattujen tiedostojen tarkistussummat ennen julkaisua.

## Muut koontitavat

- `./scripts/capture-docs.ps1` tallentaa kuvakaappauksia esimerkkitiedoilla kaikilla 18 kielellä kansioon `docs/images/screenshots/<versio>/<kieli>/`.
- `./scripts/build-docker.ps1` koostaa sovelluksen ja suorittaa testit Dockerissa. ZIP-tiedosto on kansiossa `artifacts/docker/`.
- `./scripts/build-msix.ps1` luo allekirjoittamattoman MSIX-ehdokkaan oikealla Partner Center -tunnuksella ja pakettiversiolla. Noudata [Store-tarkistuslistaa](../MSIX-AND-STORE.md).
- Kannettavan ZIP-paketin `Install.ps1` voi asentaa sovelluksen nykyiselle käyttäjälle.
