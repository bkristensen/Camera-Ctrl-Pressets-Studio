# Käyttöliittymän ja käännösten muokkaus

[Tuotteen yleiskatsaus](https://camera-control-studio.briankristensen.dk/?lang=fi)

*Kirjoitettu Camera Control Studion versiolle 1.1.5.*

## Avaa oikea tiedosto

Avaa `Camera-Control-Pressets-Studio.sln`. Koosta ratkaisu Visual Studiossa ja avaa Ratkaisunhallinnassa `CameraControlStudio → Forms → MainForm.cs`. Avaa Windows Forms Designer painamalla **Shift+F7**. Palaa koodiin painamalla **F7**. Käytä suunnittelunäkymässä tiedostoa `MainForm.cs`.

Asenna Visual Studion .NET-työpöytäkehityksen työkuorma `.vsconfig`-tiedostosta. Sovellus käyttää WinFormsia ja .NET Framework 4.8:aa.

## Muuta asettelua

Muuta ominaisuuspaneelissa asetuksia `Dock`, `Margin` ja `Padding` sekä rivien korkeuksia ja sarakkeiden leveyksiä. Valitse sisäkkäiset paneelit Document Outline -näkymässä. Pääikkuna käyttää taulukoita ja `SplitContainer`-ohjainta. Vältä kiinteitä näyttökoordinaatteja.

Jokainen ikkuna perii luokan `AppForm`, ja sillä on julkinen parametriton konstruktori. Pidä asettelu `.Designer.cs`-tiedostossa ja tapahtumat vastaavassa `.cs`-tiedostossa. Määritä lomakkeen `Icon` suunnittelunäkymässä. Tarkista asettelu Visual Studiossa ja käynnissä olevassa sovelluksessa.

Kamerapyörä ja siniset painikkeet piirretään tiedostossa `Controls/BlueControls.cs`. Jakaja ja zoomaussäätimet ovat tiedostossa `Controls/MainViewControls.cs`. Siirrä säätimiä ja muuta niiden kokoa suunnittelunäkymässä. Esiasetusten kuvakkeet ja neutraalit otsikot ovat tiedostossa `Assets/PressetIcons.resx`. `Controls/PresetIcons.cs` lataa ne. Video-välilehden liukusäätimet määritellään suunnittelunäkymässä. Sovellus näyttää kameran ohjaimen tukemat säätimet.

## Aseta oletukset

Muuta uusien profiilien oletuksia kohdassa `SavedData.Defaults` tiedostossa `Shared/Models.cs`. Muuta ikkunan alkuasettelua luokassa `ProfileLayout`. Nykyiset profiilit säilyttävät tallennetut arvonsa. Testaa uusia oletuksia uudella profiililla.

## Päivitä käännös

Muuta arvoa vastaavassa kielitiedostossa kansiossa `Shared/Locales`. Säilytä `key`. Kirjoita XML:ssä & merkintänä `&amp;`. Kaikissa tiedostoissa on oltava samat avaimet. Säilytä tallennetut kamera- ja kuvaketunnukset.

Suorita `scripts/check-translations.ps1` ja koosta sovellus. Testaa komennolla `"Camera Control Studio.exe" --lang=fi` tai valitse kieli asetuksissa. Käynnistä sovellus uudelleen tallennetun kielen muutoksen jälkeen.

## Lisää kieli

Kopioi `en.xml` uuden kielikoodin nimiseksi tiedostoksi. Käännä kaikki arvot ja lisää koodi ja nimi tiedostoon `Shared/UiText.cs`. Käännösten tarkistus ja kielitestit löytävät lisäyksen automaattisesti. Lisää kieli MSIX-manifestiin.

Automaattinen valinta käyttää Windowsin kielikoodia. Varakieli on englanti. Testaa pienet ikkunat ja pitkät tekstit, jotta kaikki säätimet pysyvät näkyvissä.
