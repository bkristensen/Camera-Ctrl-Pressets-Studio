# Felsökning

*Skriven för Camera Control Studio 1.1.5.*

En förinställning sparar ett utsnitt. Synfält är den del av scenen som kameran visar.

## Smalt synfält i Zoom Workplace

**Symtom.** Scenens kanter saknas. Zooma ut och panorering stannar för tidigt. Sparade utsnitt ser annorlunda ut. **Optimize for video sharing** kan vara otillgängligt. Samma begränsning syntes i Logitech BRIO Control.

**Bekräftat i det rapporterade fallet.** **Efficiency Mode** var aktiverat. Synfältet återkom när läget stängdes av och Zoom startades om. Förinställningarna behölls. Mekanismen är okänd.

1. Öppna profilbilden i Zoom Workplace. Välj **Settings → Meeting & webinar → Advanced**.
2. Stäng av **Efficiency Mode** under **Performance**. Fråga Zoom-administratören om valet är låst.
3. Avsluta Zoom helt och öppna igen. Kontrollera scenens kanter och jämför sparade utsnitt med livebilden.

Fallet gällde Windows, Zoom Workplace, Logitech BRIO, Logitech BRIO Control och Camera Control Studio 0.7.0-beta.8. Versionerna av Zoom, drivrutinen och den fasta programvaran finns inte dokumenterade. [Zoom Support](https://support.zoom.com/hc/en/article?id=zm_kb&sysparm_article=KB0080877) · [GitHub #5](https://github.com/bkristensen/Camera-Ctrl-Pressets-Studio/issues/5)

## Kameran saknas eller är otillgänglig

**Symtom.** Listan är tom, en tidigare kamera saknas eller reglagen är frånkopplade efter vila. Kontrollera USB, behörighet, andra appar och eventuell väntan på strömningsbekräftelse.

1. Kontrollera USB-kabeln. Starta strömmen före **Ja** om appen väntar på bekräftelse.
2. Kontrollera kamerabehörigheten i Windows. Testa förhandsvisningen i Kamera-appen och stäng den.
3. Använd ett reglage för att återansluta efter vila. Öppna källistan från mittknappen med dubbelklick som standard och välj kameran igen om den saknas.

Kontrollera kamerans namn längst ned och att ett reglage ändrar rätt bild. Gäller inbyggda kameror och USB-kameror. Samtidig åtkomst beror på drivrutinen. [Microsoft Support](https://support.microsoft.com/en-us/windows/hardware/camera/camera-doesn-t-work-in-windows)

![Listan över kamerakällor](../images/screenshots/1.1.5/sv/camera-source.png)

#### Zoomen återgår inte till det sparade värdet

Prova zoomen i förhandsvisningen. Stäng den och upprepa i videoappen. En testad inbyggd kamera återgick inte till sitt rapporterade minsta zoomläge med eller utan förhandsvisning. Kontrollera bilden och ange modell och Windows-version.

[Testa din kamera](HARDWARE-TEST.md)

## Kameraförhandsvisning

Förhandsvisningen kunde inte visa video. En mötes- eller strömningsapp använder kanske redan kameran.

1. Stäng förhandsvisningen om den är öppen.
2. Stäng av kameran i mötesappar, strömningsappar och webbläsare som använder den.
3. Öppna förhandsvisningen igen och se om bilden visas.

Windows nekade kameraåtkomst. Kontrollera kameraåtkomsten för skrivbordsappar i Windows-inställningarna och försök igen.

[Kameraförhandsvisning](DAILY-USE.md#kameraf%C3%B6rhandsvisning) · [Microsoft Learn](https://learn.microsoft.com/windows/apps/develop/camera/process-media-frames-with-mediaframereader)

**Symtom.** Listan är tom, en tidigare kamera saknas eller reglagen är frånkopplade efter vila. Kontrollera USB, behörighet, andra appar och eventuell väntan på strömningsbekräftelse.

1. Kontrollera USB-kabeln. Starta strömmen före **Ja** om appen väntar på bekräftelse.
2. Kontrollera kamerabehörigheten i Windows. Testa förhandsvisningen i Kamera-appen och stäng den.
3. Använd ett reglage för att återansluta efter vila. Öppna källistan från mittknappen med dubbelklick som standard och välj kameran igen om den saknas.

Kontrollera kamerans namn längst ned och att ett reglage ändrar rätt bild. Gäller inbyggda kameror och USB-kameror. Samtidig åtkomst beror på drivrutinen. [Microsoft Support](https://support.microsoft.com/en-us/windows/hardware/camera/camera-doesn-t-work-in-windows)

![Listan över kamerakällor](../images/screenshots/1.1.5/sv/camera-source.png)

## Reglage saknas eller fungerar olika i olika appar

Camera Control Studio använder vad Windows-drivrutinen erbjuder. Drivrutin, fast programvara och andra appar kan påverka reglagen och förhandsvisningen.

1. Välj samma fysiska kamera i båda apparna. Testa en förhandsvisning i taget.
2. Stäng andra kameraverktyg, öppna videoappen igen och testa ett tillgängligt reglage.
3. Kontrollera Windows Update och tillverkarens supportsida för exakt modell. Följ tillverkarens anvisningar för uppdateringar.

Kontrollera vilket reglage som ändrar den riktiga bilden. Notera modell, drivrutin, fast programvara och appversioner för en rapport. [Microsoft Support](https://support.microsoft.com/en-us/windows/hardware/camera/camera-doesn-t-work-in-windows) · [Logitech BRIO 4K](https://support.logi.com/hc/en-us/articles/31952740030999-Specification-BRIO-4K)

## Rörelsen stannar, hoppar eller går åt fel håll

Drivrutinen styr rörelseområdet och stegen. Appen kan vända pilarna. Logitech Camera Settings eller Logitech BRIO Control kan påverka kamerans rörelse. En ändrad riktning har rapporterats trots att bilden i Zoom fortfarande var rättvänd. Axel och orsak har inte bekräftats.

1. Klicka på ramknappen under Zooma ut. Testa pilar och zoom igen.
2. Vänd bara den berörda axeln under **Inställningar → Panorering**.
3. Håll Ctrl och använd en piltangent för fin rörelse. Längre övergång krymper inte drivrutinens steg.
4. Stäng Logitech-verktyget när du inte sänder. Testa båda axlarna vid samma zoom i samma videoapp. Öppna ett verktyg åt gången och kontrollera om ändringen följer det.

Kontrollera att pilarna flyttar bilden åt rätt håll. Jämför gränserna i livebilden. Gränser varierar med modell, drivrutin och videoläge. [GitHub #3](https://github.com/bkristensen/Camera-Ctrl-Pressets-Studio/issues/3) · [GitHub #4](https://github.com/bkristensen/Camera-Ctrl-Pressets-Studio/issues/4)

## Synfältet eller sparat utsnitt ser fel ut

Förinställningar tillhör en kamera i en profil. Äldre utsnitt utan sparad vinkel behåller aktuell vinkel. Drivrutinen kan sakna valbara vinklar.

1. Kontrollera profil och kamera. Återställ full bild och kontrollera förhandsvisningen.
2. Kontrollera startvinkeln under **Video → Synfält**. Aktivera manuella ändringar för att jämföra vinklar om det stöds.
3. Välj förinställningen igen. Följ Zoom-stegen om bilden bara är för smal när Zoom körs. Spara utsnittet under testet.

Jämför bilden med det förväntade utsnittet. Välj om förinställningen när synfältet har återställts. [Installation](SETUP.md) · [Logitech BRIO 4K](https://support.logi.com/hc/en-us/articles/31952740030999-Specification-BRIO-4K)

Granska loggar innan du delar dem. Bifoga kameramodell, versioner, steg och resultat. [Rapportera ett fel](Report%20a%20bug.md) · [Alla guider](../USER-GUIDES.md)

## Zoom-delningen startar eller stoppar inte

Öppna **Share** i Zoom och kontrollera att delning är tillåten och att **Screen 2**, **Share sound** och **Optimize for video sharing** är tillgängliga. Använd **Stop Share** i Zoom vid behov.

[Dela skärm 2 i Zoom](DAILY-USE.md) [Zoom Support](https://support.zoom.com/hc/en/article?id=zm_kb&sysparm_article=KB0060596)
