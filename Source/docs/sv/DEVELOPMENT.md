# Redigera gränssnittet och översättningarna

[Produktöversikt](https://camera-control-studio.briankristensen.dk/?lang=sv)

*Skriven för Camera Control Studio 1.1.5.*

## Öppna rätt fil

Öppna `Camera-Control-Pressets-Studio.sln`. Bygg lösningen i Visual Studio och öppna `CameraControlStudio → Forms → MainForm.cs` i Solution Explorer. Tryck på **Shift+F7** för att öppna Windows Forms Designer. Tryck på **F7** för att återgå till koden. Använd `MainForm.cs` som designyta.

Installera Visual Studios arbetsbelastning för .NET-skrivbord från `.vsconfig`. Programmet använder WinForms på .NET Framework 4.8.

## Ändra layouten

Använd panelen Egenskaper för att ändra `Dock`, `Margin`, `Padding`, radhöjd och kolumnbredd. Välj kapslade paneler i Dokumentdisposition. Huvudfönstret använder tabeller och en `SplitContainer`. Undvik fasta skärmkoordinater.

Varje fönster ärver från `AppForm` och har en publik konstruktor utan parametrar. Lägg layouten i `.Designer.cs` och händelserna i motsvarande `.cs`-fil. Ange formulärets `Icon` i designern. Kontrollera layouten i både Visual Studio och programmet.

Kamerahjulet och de blå knapparna ritas i `Controls/BlueControls.cs`. Avdelaren och zoomreglagen finns i `Controls/MainViewControls.cs`. Flytta och ändra storlek på kontrollerna i designern. Positionssymboler och neutrala titlar finns i `Assets/PressetIcons.resx` och läses in av `Controls/PresetIcons.cs`. Videoflikens reglage definieras i designern. Programmet visar de reglage som kamerans drivrutin stöder.

## Ange standardvärden

Ändra `SavedData.Defaults` i `Shared/Models.cs` för nya profiler. Ändra `ProfileLayout` för det ursprungliga fönsterläget. Befintliga profiler behåller sina sparade värden. Skapa en ny profil för att testa standardvärdena.

## Uppdatera en översättning

Ändra värdet i språkfilen under `Shared/Locales`. Behåll `key`. Skriv & som `&amp;` i XML. Alla språkfiler ska ha samma nycklar. Behåll sparade kamera- och symbol-ID:n.

Kör `scripts/check-translations.ps1` och bygg. Testa med `"Camera Control Studio.exe" --lang=sv` eller språkvalet i inställningarna. Starta om när du har ändrat det sparade språket.

## Lägg till ett språk

Kopiera `en.xml` till en fil med den nya språkkoden. Översätt alla värden och registrera kod och namn i `Shared/UiText.cs`. Översättningskontrollen och språktesterna hittar tillägget automatiskt. Lägg in språket i MSIX-manifestet.

Automatiskt språkval använder Windows språkkod. Engelska används som reserv. Testa smala fönster och långa texter så att kontrollerna förblir synliga.
