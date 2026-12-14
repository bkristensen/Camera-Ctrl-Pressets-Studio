# Zoom-delingstest

Test, hvordan Zoom Workplace deler en skærm via Zoom Plugin SDK. Testappen er portabel og beregnet til Windows 11 x64 med Zoom Workplace 7.0.2 eller nyere. Brug en klientversion, der er kompatibel med SDK'et i pakken. [Zooms systemkrav](https://developers.zoom.us/docs/plugin-sdk/windows/get-started/)

## Kør testen

1. Pak hele `ZoomShareTest-win-x64.zip` ud på test-pc'en. Dobbeltklik på `ZoomShareTest.exe` i den udpakkede mappe.
2. Åbn Zoom Workplace, log ind, og deltag i et testmøde, hvor du må dele skærm.
3. Indsæt dit **Public Client ID** og vælg **Log ind med Zoom**. Godkend i din browser med samme Zoom-konto, som du bruger i Zoom Workplace. Har du allerede et OAuth-adgangstoken, kan du sætte det ind og vælge **Forbind med token**.
4. Kontrollér skærmvalget i Windows under **Indstillinger → System → Skærm → Identificer**. Testappen vælger `DISPLAY2`, hvis Windows har det skærm-ID. Listen viser opløsning og placering. Klik **Opdater skærme**, hvis du har sat en skærm til eller taget den fra.
5. Lad **Del computerlyd** og **Optimer til video** være slået til. Klik på **Start deling**. Zoom skal vise, at den valgte skærm deles. Afspil en video på skærmen, og kontrollér billede og computerlyd fra en anden deltager.
6. Klik på **Stop deling**. Kontrollér, at delingen forsvinder hos deltageren, og at loggen viser `OnStopSendShare`.

Du kan også teste mono og stereo, sætte delingen på pause, fortsætte den og læse Zooms status for møde, lyd og videooptimering. Loggen viser, om SDK'et tog imod hvert kald, og hvilket svar Zoom gav.

## Sæt browserlogin op første gang

1. Åbn din General App i [Zoom App Marketplace](https://marketplace.zoom.us/). Slå **Plugin SDK** til, og tilføj tilladelsen `plugin_sdk:read:connection_meta`.
2. Slå **Use Public Client OAuth** til. Indsæt `http://127.0.0.1:48735/zoom-share-test/callback` i **PKCE OAuth Redirect URL** og tilføj samme adresse til **OAuth allow lists**. Gem ændringen i det samme miljø som dit Public Client ID. Testappen bruger port 48735 under browserlogin.
3. Kopiér appens **Public Client ID** fra det miljø, du bruger til testen. Sæt det ind i Zoom-delingstest. [Zooms vejledning til PKCE og lokale redirect-URL'er](https://developers.zoom.us/docs/integrations/PKCE/)

Windows gemmer fornyelsestokenet krypteret under din Windows-bruger. Appen fornyer login automatisk, når du åbner den igen. Godkend igen, hvis Zoom tilbagekalder adgangen, eller hvis der er gået 90 dage siden sidste tokenudstedelse. På en anden pc skal du godkende igen. **Glem login** fjerner det gemte login fra pc'en. Et manuelt indsat adgangstoken bruges kun til den aktuelle forbindelse.

## Fejlfinding

| Det ser du | Hvad du kan kontrollere |
| --- | --- |
| **Start deling** er grå | Vent på godkendelse og forbindelse. Vælg derefter en skærm i listen. |
| Browseren viser **Invalid redirect (4,700)** | Følg trinnene under **Zoom afviser redirect-URL'en**. |
| Appen kan ikke åbne port 48735 | Luk andre kopier af testappen, og prøv igen. Tjek, om et andet program bruger eller har reserveret porten, hvis fejlen fortsætter. |
| Zoom afviser det gemte login | Vælg **Log ind med Zoom**, og godkend igen. Brug **Glem login**, hvis du vil skifte Zoom-konto eller fjerne det gemte login. |
| `OnAuthResult` viser en fejl, eller forbindelsen udløber | Åbn Zoom Workplace, log ind med samme konto som i browseren, og tjek tilladelsen `plugin_sdk:read:connection_meta`. |
| `CanStartShare` eller `StartMonitorShare` viser en fejl | Tjek, at mødet er i gang, og at værten tillader dig at dele. Se, om du kan dele samme skærm direkte i Zoom. |
| SDK'et kan ikke indlæses | Pak hele ZIP-filen ud på en Windows x64-pc. Lad de medfølgende DLL-filer ligge ved siden af programmet. |
| Et kald får intet svar | Tjek i Zoom, om delingen er i gang, før du prøver igen. Brug **Stop deling** i Zoom, hvis delingen stadig kører. |

[Zooms fejlkoder til Plugin SDK](https://developers.zoom.us/docs/plugin-sdk/windows/error-codes/)

### Zoom afviser redirect-URL'en

Fejlen er set under browserlogin med en user-managed General App i **Development**. Browseren viste fejlen ved to forsøg med forskellige porte. Stien matchede den viste opsætning. Det samme symptom er rapporteret i Zooms udviklerforum. Testappen bruger en fast port, så den kan sende præcis den URL, der er registreret i Marketplace. [Rapport i Zooms udviklerforum](https://devforum.zoom.us/t/public-client-pkce-oauth-invalid-redirect-url-with-dynamic-loopback-port/147625) · [Zooms PKCE-vejledning](https://developers.zoom.us/docs/integrations/PKCE/#register-a-loopback-redirect-uri)

1. Brug den nyeste pakke, og luk eventuelle ældre kopier.
2. Kontrollér **PKCE OAuth Redirect URL** og **OAuth allow lists** i **Development**. Begge skal indeholde `http://127.0.0.1:48735/zoom-share-test/callback`.
3. Kopiér **Public Client ID** fra samme fane, og vælg **Log ind med Zoom**. Kontrollér, at den godkendte browserretur siger, at Zoom har sendt sit svar, og at testappen derefter forbinder til Zoom Workplace.

## Byg den portable pakke

Brug .NET 8 SDK, Visual Studio 2022 Build Tools med MSVC v143 og Windows SDK samt [Zoom Plugin SDK til Windows x64](https://developers.zoom.us/docs/plugin-sdk/windows/get-started/). Angiv den udpakkede mappe, der indeholder `x64`. Pakken er bygget til det samme SDK som de medfølgende DLL-filer.

```powershell
pwsh -File .\Source\ZoomShareTest\Publish-Portable.ps1 -SdkRoot 'C:\SDKs\zoom-plugin-sdk-windows-7.2.0.3001'
```

Bygget skriver en mappe og en ZIP-fil under `Source/artifacts`. ZIP-filen indeholder appen, DLL-filerne fra SDK'et og denne vejledning. Windows 11 leverer den .NET Framework-version, appen bruger.
