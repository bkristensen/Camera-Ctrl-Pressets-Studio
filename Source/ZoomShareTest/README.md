# Zoom-delingstest

Test, hvordan Zoom Workplace deler en skærm via Zoom Plugin SDK. Testappen er portabel og beregnet til Windows 11 x64 med Zoom Workplace 7.0.2 eller nyere. Brug en klientversion, der er kompatibel med SDK'et i pakken. [Zooms systemkrav](https://developers.zoom.us/docs/plugin-sdk/windows/get-started/)

## Kør testen

1. Pak hele `ZoomShareTest-win-x64.zip` ud på test-pc'en. Dobbeltklik på `ZoomShareTest.exe` i den udpakkede mappe.
2. Åbn Zoom Workplace, log ind, og deltag i et testmøde, hvor du må dele skærm.
3. Indsæt et OAuth-adgangstoken fra en Zoom Marketplace-app med Plugin SDK slået til og tilladelsen `plugin_sdk:read:connection_meta`. Brug samme Zoom-konto til token og klient. Vælg **Forbind til Zoom**. Testappen gemmer ikke tokenet. [Zooms vejledning til OAuth](https://developers.zoom.us/docs/plugin-sdk/windows/start-join-mtg-webinar/pkce/)
4. Kontrollér skærmvalget i Windows under **Indstillinger → System → Skærm → Identificer**. Testappen vælger `DISPLAY2`, hvis Windows har det skærm-ID. Listen viser opløsning og placering. Klik **Opdater skærme**, hvis du har sat en skærm til eller taget den fra.
5. Lad **Del computerlyd** og **Optimer til video** være slået til. Klik på **Start deling**. Zoom skal vise, at den valgte skærm deles. Afspil en video på skærmen, og kontrollér billede og computerlyd fra en anden deltager.
6. Klik på **Stop deling**. Kontrollér, at delingen forsvinder hos deltageren, og at loggen viser `OnStopSendShare`.

Du kan også teste mono og stereo, sætte delingen på pause, fortsætte den og læse Zooms status for møde, lyd og videooptimering. Loggen viser, om SDK'et tog imod hvert kald, og hvilket svar Zoom gav.

## Fejlfinding

| Det ser du | Hvad du kan kontrollere |
| --- | --- |
| **Start deling** er grå | Vent på godkendelse og forbindelse. Vælg derefter en skærm i listen. |
| `OnAuthResult` viser en fejl, eller forbindelsen udløber | Åbn Zoom Workplace, log ind, og kontrollér tokenets udløb og tilladelse. Prøv igen med et nyt token fra samme konto. |
| `CanStartShare` eller `StartMonitorShare` viser en fejl | Tjek, at mødet er i gang, og at værten tillader dig at dele. Se, om du kan dele samme skærm direkte i Zoom. |
| SDK'et kan ikke indlæses | Pak hele ZIP-filen ud på en Windows x64-pc. Lad de medfølgende DLL-filer ligge ved siden af programmet. |
| Et kald får intet svar | Tjek i Zoom, om delingen er i gang, før du prøver igen. Brug **Stop deling** i Zoom, hvis delingen stadig kører. |

[Zooms fejlkoder til Plugin SDK](https://developers.zoom.us/docs/plugin-sdk/windows/error-codes/)

## Byg den portable pakke

Brug .NET 8 SDK, Visual Studio 2022 Build Tools med MSVC v143 og Windows SDK samt [Zoom Plugin SDK til Windows x64](https://developers.zoom.us/docs/plugin-sdk/windows/get-started/). Angiv den udpakkede mappe, der indeholder `x64`. Pakken er bygget til det samme SDK som de medfølgende DLL-filer.

```powershell
pwsh -File .\Source\ZoomShareTest\Publish-Portable.ps1 -SdkRoot 'C:\SDKs\zoom-plugin-sdk-windows-7.2.0.3001'
```

Bygget skriver en mappe og en ZIP-fil under `Source/artifacts`. ZIP-filen indeholder appen, DLL-filerne fra SDK'et og denne vejledning. Windows 11 leverer den .NET Framework-version, appen bruger.
