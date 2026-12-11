# Rediger grensesnittet og oversettelsene

[Produktoversikt](https://camera-control-studio.briankristensen.dk/?lang=nb)

*Skrevet for Camera Control Studio 1.1.5.*

## Åpne riktig fil

Åpne `Camera-Control-Pressets-Studio.sln`. Bygg løsningen i Visual Studio og åpne `CameraControlStudio → Forms → MainForm.cs` i Løsningsutforsker. Trykk **Shift+F7** for Windows Forms Designer. Bruk **F7** for å gå tilbake til koden. Åpne `MainForm.cs` i designeren.

Installer Visual Studio-arbeidsbelastningen for .NET-skrivebordsutvikling fra `.vsconfig`. Programmet bruker WinForms på .NET Framework 4.8.

## Endre oppsettet

Endre `Dock`, `Margin`, `Padding`, radhøyder og kolonnebredder i Egenskaper. Bruk Dokumentdisposisjon for å velge paneler som ligger inni andre paneler. Hovedvinduet bruker tabeller og en `SplitContainer`. Unngå faste skjermkoordinater.

Hvert vindu arver fra `AppForm` og har en offentlig konstruktør uten parametere. Legg oppsettet i `.Designer.cs` og hendelsene i den tilhørende `.cs`-filen. Angi skjemaets `Icon`-egenskap i designeren. Kontroller oppsettet i Visual Studio og i programmet.

Kamerahjulet og de blå knappene tegnes i `Controls/BlueControls.cs`. Skillelinjen og zoomkontrollene ligger i `Controls/MainViewControls.cs`. Flytt og endre størrelse på kontrollene i designeren. `Assets/PressetIcons.resx` inneholder posisjonssymboler og nøytrale titler. `Controls/PresetIcons.cs` laster dem. Skyveknappene i Video-fanen er definert i designeren. Programmet viser dem som kameradriveren støtter.

## Angi standarder

Endre `SavedData.Defaults` i `Shared/Models.cs` for standardene i nye profiler. Endre `ProfileLayout` for det første vindusoppsettet. Eksisterende profiler beholder de lagrede verdiene. Opprett en ny profil for å teste standardene.

## Oppdater en oversettelse

Endre verdien i den aktuelle språkfilen under `Shared/Locales`. Behold `key`. Skriv et &-tegn som `&amp;` i XML. Alle filer skal ha de samme nøklene. Behold lagrede kamera- og symbol-ID-er.

Kjør `scripts/check-translations.ps1` og bygg. Test med `"Camera Control Studio.exe" --lang=nb` eller språkvelgeren i innstillingene. Start appen på nytt etter å ha endret det lagrede språket.

## Legg til et språk

Kopier `en.xml` til en fil med den nye språkkoden. Oversett alle verdier og registrer kode og navn i `Shared/UiText.cs`. Oversettelseskontrollen og språktestene finner registreringen automatisk. Legg språket til i MSIX-manifestet.

Automatisk valg bruker Windows-språkkoden. Engelsk brukes som reserve. Test smale vinduer og lange tekster, slik at kontrollene er synlige.
