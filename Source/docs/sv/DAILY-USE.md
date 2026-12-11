# Daglig användning

[Produktöversikt](https://camera-control-studio.briankristensen.dk/?lang=sv)

**[Visa kamerabilden utan att starta ett möte](#kameraf%C3%B6rhandsvisning)**

![Snabbguide för att styra kameran, zooma, välja en förinställning, dra med mittknappen och öppna hela guiden. En gul pil pekar på ögat längst ned, som öppnar kameraförhandsvisningen.](../images/quick-guide/sv.png)

*Skriven för Camera Control Studio 1.1.5.*

Rikta kameran och zooma i Camera Control Studio. Se eller spela in bilden i videoappen. En **förinställning** sparar ett utsnitt. En **profil** samlar kameran och inställningarna.

**Förinställningar för livesändning**

Spara de utsnitt du behöver innan du börjar sända. Börja med en översiktsbild av scenen, en närbild av talaren och en bild av kafébordet. Ge förinställningarna namn som är lätta att hitta.

När samtalet flyttar sig klickar du på **▶** vid nästa utsnitt. Kameran rör sig till den sparade positionen. Följ bilden i strömningsappen medan kameran rör sig.

![Pilar kopplar sex sparade positioner till sina kameravyer, bland annat hela scenen, talaren och kafébordet.](../images/preset-app-example-4k/preset-app-example-sv.png)

Välj kamera i videoappen. Välj profil längst ned i Camera Control Studio. Dubbelklicka på kameraknappen mitt i hjulet och välj samma kamera. Följ bilden medan du flyttar kameran.

![Riktningshjul, zoom och sparade utsnitt · Kameraförhandsvisning](../images/screenshots/1.1.5/sv/main.png)

## Kameraförhandsvisning

Klicka på ögat längst ned i huvudfönstret och välj **Ja**. Kamerabilden öppnas i ett eget fönster. Stäng det innan du använder kameran i ett möte eller för strömning. Förhandsvisningen kan störa mötes- eller strömningsappar som använder den här kameran.

[Kameran saknas eller är otillgänglig](TROUBLESHOOTING.md#kameraf%C3%B6rhandsvisning) · [Testa din kamera](HARDWARE-TEST.md)

## Använd en förinställning

Klicka på ▶, dubbelklicka på namnet eller markera raden och tryck på Enter.

| Färg | Betydelse |
| --- | --- |
| Gul | Kameran rör sig mot den sparade positionen. |
| Grön | Drivrutinen bekräftar positionen och det eventuellt sparade synfältet. |
| Blå | Förinställningen är inte aktiv. |

Kontrollera bilden i strömmen. Om drivrutinen inte bekräftar i tid blir raden blå. Läs statusmeddelandet längst ned.

### Kortkommandon för positioner

Välj **Lägg till permanent förinställning** eller **Redigera förinställning** under **Inställningar → Förinställningar**. Välj ett **Kortkommando**, till exempel Ctrl+Shift+1, och spara. Kortkommandot tar fram positionen när Camera Control Studio körs, även om en annan app har fokus. Det gäller den aktiva kameran och profilen.

Dialogrutan varnar om kortkommandot redan är tilldelat eller om Windows inte kan registrera det. Välj en annan kombination. Välj **Inget kortkommando** och spara för att ta bort kortkommandot.

![Positionsdialog med Ctrl, Shift och tangenten 1 valda](../images/screenshots/1.1.5/sv/preset-editor.png)

## Finjustera utsnittet

Använd inre pilar för vanliga steg och yttre pilar för större steg. Diagonalpilarna flyttar kameran åt sidan och upp eller ned samtidigt. Håll ned pilen för att fortsätta, och släpp för att stanna. En riktning stannar vid drivrutinens gräns.

- **Kameraknappen**. Dubbelklicka för att välja kamera. Håll ned och dra åt sidan för att panorera eller upp och ned för att luta. Dra längre för att öka hastigheten till upp till dubbel snabb hastighet. Släpp knappen eller dra tillbaka till startpunkten för att stanna. Ändra beteendet under **Inställningar → Panorering**.
- **Zoom**. Tryck på förstoringsglasen eller håll ned för att upprepa. Dra reglaget för att välja zoom direkt.
- **Full bild**. Klicka på ramknappen under Zooma ut. Kameran väljer minsta zoom och bredaste tillgängliga vinkel. Fönstret behåller sin storlek.
### Piltangenter och mushjul

Slå på **Styr kameran med piltangenter och mushjul** under **Inställningar → Panorering**. Inställningen är av som standard. Kontrollerna fungerar bara när huvudfönstret har fokus.

Använd piltangenterna för att panorera eller luta kameran i vanliga steg. Håll ned Shift för snabba steg eller Ctrl för små steg. Rulla över kamerareglagen för att zooma. Släpp piltangenten eller tryck på Esc för att stanna.

![Inställningen för piltangenter och mushjul är av](../images/screenshots/1.1.5/sv/settings.png)

Manuell panorering, lutning eller zoom avbryter övergången och rensar den aktiva färgen. [Synfält](SETUP.md#ställ-in-synfältet)

## Spara ett tillfälligt utsnitt

Klicka på **+** ovanför listan. Ange ett namn och spara. Utsnittet visas utan ikon under permanenta rader och gäller aktiv kamera och profil under sessionen. Markera en tillfällig rad och klicka på **×** för att ta bort den. Skapa ett permanent utsnitt under **Inställningar → Förinställningar** för att använda det senare. Permanenta rader går inte att ändra i huvudlistan.

## Avsluta och få hjälp

Klicka på **?** för hjälp eller håll pekaren över en knapp för att se vad den gör. Läs statusmeddelandet om ett reglage inte fungerar. Kameran kanske saknar stöd eller är otillgänglig. Stäng appen som vanligt. Den minns aktiv profil och fönsterlayout.

Rapportera problem eller föreslå funktioner under **Kontakt och om → Kontakt**. Installationsguiden täcker riktning, permanenta utsnitt, bildreglage, profiler och rörelsesteg.

## Felmeddelande

Stäng dialogen och försök igen. Öppna appen igen om den avslutas. Visa loggen i Utforskaren eller rapportera på GitHub. Appen kan spara ett supportpaket med dialogbild, loggar, profil- och fönsterdata samt systemrapport. Granska paketet innan du bifogar det.

![Feldialog med rapportering, logg och stängningsknapp](../images/screenshots/1.1.5/sv/error-dialog.png)

[Installation](SETUP.md) · [Felsökning](TROUBLESHOOTING.md)
