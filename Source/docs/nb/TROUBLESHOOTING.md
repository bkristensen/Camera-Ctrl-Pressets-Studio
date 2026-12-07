# Feilsøking

*Skrevet for Camera Control Studio 1.1.5.*

En forhåndsinnstilling lagrer ett utsnitt. Synsfelt er den delen av scenen kameraet viser.

## Smalt synsfelt i Zoom Workplace

**Symptom.** Kantene av scenen mangler. Zoom ut og panorering stopper for tidlig, og lagrede utsnitt ser annerledes ut. **Optimize for video sharing** kan være utilgjengelig. Det samme ble sett i Logitech BRIO Control.

**Bekreftet i den rapporterte saken.** **Efficiency Mode** var aktiv. Da den ble slått av og Zoom ble startet på nytt, kom synsfeltet tilbake. Forhåndsinnstillingene ble beholdt. Mekanismen er ukjent.

1. Åpne profilbildet i Zoom Workplace. Velg **Settings → Meeting & webinar → Advanced**.
2. Slå av **Efficiency Mode** under **Performance**. Spør Zoom-administratoren hvis valget er låst.
3. Avslutt Zoom helt og start på nytt. Se etter scenekantene og sammenlign lagrede utsnitt med bildet.

Saken gjaldt Windows, Zoom Workplace, Logitech BRIO, Logitech BRIO Control og Camera Control Studio 0.7.0-beta.8. Versjonene av Zoom, driver og fastvare ble ikke registrert. [Zoom Support](https://support.zoom.com/hc/en/article?id=zm_kb&sysparm_article=KB0080877) · [GitHub #5](https://github.com/bkristensen/Camera-Ctrl-Pressets-Studio/issues/5)

## Kameraet mangler eller er utilgjengelig

**Symptom.** Listen er tom, et lagret kamera mangler eller kontrollene kobler seg ikke til etter hvilemodus. Mulige årsaker er USB, tillatelser, en annen app eller ventende strømmingsbekreftelse.

1. Sjekk USB-kabelen. Hvis appen venter på bekreftelse, start strømmingen før du velger **Ja**.
2. Sjekk kameratilgang i Windows. Test forhåndsvisning i Kamera-appen og lukk den.
3. Bruk en kamerakontroll for å koble til etter hvilemodus. Hvis kameraet mangler, åpne listen fra midtknappen med dobbeltklikk som standard og velg kameraet igjen.

Se etter riktig kamera nederst. Bruk en støttet kontroll og sjekk at riktig videobilde endres. Gjelder innebygde kameraer og USB-kameraer. Samtidig tilgang avhenger av driveren. [Microsoft Support](https://support.microsoft.com/en-us/windows/hardware/camera/camera-doesn-t-work-in-windows)

![Listen over kamerakilder](../images/screenshots/1.1.5/nb/camera-source.png)

#### Zoomen går ikke tilbake til lagret verdi

Prøv zoomen mens forhåndsvisningen er åpen. Lukk den og gjenta i videoappen. Et testet integrert kamera nådde ikke sin rapporterte minste zoom med eller uten forhåndsvisning. Kontroller bildet og meld fra om modell og Windows-versjon.

[Test kameraet ditt](HARDWARE-TEST.md)

## Kameraforhåndsvisning

Forhåndsvisningen kunne ikke vise video. En møte- eller strømmeapp bruker kanskje kameraet allerede.

1. Lukk forhåndsvisningen hvis den er åpen.
2. Slå av kameraet i møteapper, strømmeapper og nettlesere som bruker det.
3. Åpne forhåndsvisningen igjen og se om bildet vises.

Windows nektet tilgang til kameraet. Sjekk kameratilgang for skrivebordsapper i Windows-innstillingene, og prøv igjen.

[Kameraforhåndsvisning](DAILY-USE.md#kameraforh%C3%A5ndsvisning) · [Microsoft Learn](https://learn.microsoft.com/windows/apps/develop/camera/process-media-frames-with-mediaframereader)

**Symptom.** Listen er tom, et lagret kamera mangler eller kontrollene kobler seg ikke til etter hvilemodus. Mulige årsaker er USB, tillatelser, en annen app eller ventende strømmingsbekreftelse.

1. Sjekk USB-kabelen. Hvis appen venter på bekreftelse, start strømmingen før du velger **Ja**.
2. Sjekk kameratilgang i Windows. Test forhåndsvisning i Kamera-appen og lukk den.
3. Bruk en kamerakontroll for å koble til etter hvilemodus. Hvis kameraet mangler, åpne listen fra midtknappen med dobbeltklikk som standard og velg kameraet igjen.

Se etter riktig kamera nederst. Bruk en støttet kontroll og sjekk at riktig videobilde endres. Gjelder innebygde kameraer og USB-kameraer. Samtidig tilgang avhenger av driveren. [Microsoft Support](https://support.microsoft.com/en-us/windows/hardware/camera/camera-doesn-t-work-in-windows)

![Listen over kamerakilder](../images/screenshots/1.1.5/nb/camera-source.png)

## Kontroller mangler eller virker ulikt i ulike apper

Camera Control Studio bruker kontrollene Windows-driveren tilbyr. Driver, fastvare eller andre apper kan påvirke kontrollene og forhåndsvisningen.

1. Velg samme fysiske kamera i begge apper. Test én forhåndsvisning om gangen.
2. Lukk andre kameraverktøy, åpne videoappen igjen og test én støttet kontroll.
3. Sjekk Windows Update og produsentens supportside for den nøyaktige modellen. Følg produsentens oppdateringsinstruksjoner.

Sjekk hvordan den valgte kontrollen endrer bildet i appen du skal bruke. Noter kamera, driver, fastvare og appversjoner hvis du rapporterer forskjellen. [Microsoft Support](https://support.microsoft.com/en-us/windows/hardware/camera/camera-doesn-t-work-in-windows) · [Logitech BRIO 4K](https://support.logi.com/hc/en-us/articles/31952740030999-Specification-BRIO-4K)

## Bevegelsen stopper, hopper eller går feil vei

Driveren bestemmer rekkevidde og steg. Appen kan snu pilene. Logitech Camera Settings eller Logitech BRIO Control kan påvirke bevegelsen. Endret retning er rapportert selv om bildet i Zoom sto riktig vei. Årsaken og aksen er ikke bekreftet.

1. Velg rammeknappen under Zoom ut. Test pilene og zoom på nytt.
2. Snu bare den berørte aksen under **Innstillinger → Panorering**.
3. Hold Ctrl og bruk en piltast for finbevegelse. Lengre overgang gjør ikke driversteg mindre.
4. Når du ikke strømmer, lukk Logitech-verktøyet og test begge akser ved samme zoom i samme videoapp. Åpne ett verktøy om gangen for å se om endringen følger det.

Sjekk at pilene flytter riktig vei. Sammenlign grensene i bildet. Nøyaktige grenser varierer med modell, driver og videomodus. [GitHub #3](https://github.com/bkristensen/Camera-Ctrl-Pressets-Studio/issues/3) · [GitHub #4](https://github.com/bkristensen/Camera-Ctrl-Pressets-Studio/issues/4)

## Synsfelt eller lagret utsnitt ser feil ut

Forhåndsinnstillinger hører til ett kamera i én profil. Eldre utsnitt uten lagret vinkel beholder gjeldende vinkel. Driveren kan mangle valgbare vinkler.

1. Sjekk profil og kamera. Gjenopprett full ramme og se på bildet.
2. Sjekk oppstartsvalget under **Video → Synsfelt**. Slå på manuelle valg for å sammenligne vinkler hvis driveren støtter det.
3. Åpne utsnittet igjen. Følg Zoom-trinnene hvis bildet bare er for smalt når Zoom kjører. Behold utsnittet mens du tester.

Sammenlign resultatet med forventet utsnitt. Velg forhåndsinnstillingen igjen når synsfeltet er gjenopprettet. [Oppsett](SETUP.md) · [Logitech BRIO 4K](https://support.logi.com/hc/en-us/articles/31952740030999-Specification-BRIO-4K)

Gå gjennom logger før du deler dem. Oppgi kameramodell, versjoner, trinn og resultat. [Meld en feil](Report%20a%20bug.md) · [Alle veiledninger](../USER-GUIDES.md)

## Zoom-deling starter eller stopper ikke

Åpne **Share** i Zoom og sjekk at deling er tillatt, og at **Screen 2**, **Share sound** og **Optimize for video sharing** er tilgjengelige. Bruk **Stop Share** i Zoom ved behov.

[Del skjerm 2 i Zoom](DAILY-USE.md) [Zoom Support](https://support.zoom.com/hc/en/article?id=zm_kb&sysparm_article=KB0060596)
