# Ställ in programmet

**[Ställ in utsnitt utan ett möte](#kameraf%C3%B6rhandsvisning)**

*Skriven för Camera Control Studio 1.1.4.*

Använd Camera Control Studio för att rikta kameran och zooma. Se eller spela in bilden i mötes- eller videoappen. En **förinställning** sparar ett utsnitt. En **profil** samlar kameran och inställningarna för en uppställning.

[Felsökning](TROUBLESHOOTING.md) · [Alla guider](../USER-GUIDES.md)

## Installera och kontrollera hämtningen

Öppna [Camera Control Studio i Microsoft Store](https://apps.microsoft.com/detail/9mt38s8kmwlv). Välj **Hämta**.

1. Om Store-appen inte öppnas väljer du **Ladda ned** på produktsidan i webbläsaren.
2. Hitta filen i **Hämtade filer** eller i mappen du valde.
3. Dubbelklicka på installationsfilen och följ anvisningarna.

Om SmartScreen varnar kontrollerar du filnamnet och utgivaren under **Mer information**. Välj **Kör ändå** bara om Windows erbjuder valet, du litar på filen från den officiella utgåvan och enhetens regler tillåter det. Stäng annars varningen. [Microsofts SmartScreen-guide](https://learn.microsoft.com/windows/apps/package-and-deploy/smartscreen-reputation)

Installera [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) om guidevisaren behöver det.

## Anslut kameran

Välj profil längst ned i huvudfönstret. Anslut kameran och välj den med mittknappen i hjulet. Med standardinställningen dubbelklickar du på mittknappen. Om appen frågar om strömningen har startat kan du stänga av frågan i inställningarna under testet.

![Kameraval med en lista över anslutna kameror](../images/screenshots/1.1.4/sv/camera-source.png)

Klicka på kugghjulet längst ned. Inställningarna öppnas i ett eget fönster. Huvudfönstret går fortfarande att använda. Välj en rad om en knapp är grå. Kameradrivrutinen avgör vilka videoreglage som visas.

![Huvudfönstret bredvid inställningarna](../images/screenshots/camera-preview/sv/main-settings.png)

Ändra storlek på fönstren eller dra avdelaren i huvudfönstret. Profilen minns fönstrens positioner och storlekar samt avdelarens position. Välj **Stäng** längst ned i inställningarna. Huvudfönstret är kvar.

### Kameraförhandsvisning

Använd förhandsvisningen för att kontrollera utsnittet när du vrider kameran, zoomar och sparar förinställningar utan att starta ett möte.

1. Klicka på ögat längst ned i huvudfönstret och välj **Ja**. Kamerabilden öppnas i ett eget fönster.
2. Rikta kameran med pilarna och ställ in zoomen medan du tittar på bilden.
3. Lägg till en fast förinställning i inställningarna. Namnge och spara den. Använd + i huvudfönstret om den bara behövs under den här sessionen.
4. Flytta kameran. Klicka på **▶** bredvid förinställningen för att välja den. Kontrollera bilden i förhandsvisningen.

Stäng det innan du använder kameran i ett möte eller för strömning. Förhandsvisningen kan störa mötes- eller strömningsappar som använder den här kameran.

[Kameraförhandsvisning](DAILY-USE.md#kameraf%C3%B6rhandsvisning) · [Testa din kamera](HARDWARE-TEST.md)

## Förinställningar

### Permanenta förinställningar

Rikta kameran först. En permanent förinställning sparar tillgänglig panorering, lutning, zoom och eventuellt synfält för en kamera i en profil.

- **Lägg till**. Spara utsnittet med ett unikt namn och en symbol. En symbol kan föreslå ett namn om fältet är tomt. Skriv ett namn för att aktivera **Spara**. **Avbryt** lämnar listan som den var.
- **Redigera namn och symbol**. Ändra den valda radens namn eller symbol. Utsnittet sparas som tidigare.
- **Ersätt med aktuell position**. Använd kamerans aktuella utsnitt. Bekräfta ändringen. Namn och symbol behålls.
- **Ta bort**. Ta bort vald rad efter bekräftelse.
- **Flytta upp eller ned**. Ändra ordningen i båda fönstren. Pilen är grå vid listans ände.

Välj en rad för att aktivera redigering, ersättning, borttagning och tillgängliga pilar. Lägg till och Ersätt kräver en profil och en kamera som kan läsa och ändra minst en axel. Appen kan försöka ansluta om kameran är frånkopplad.

![Permanenta förinställningar och redigeringsknappar](../images/screenshots/1.1.4/sv/presets.png)

### Övergångar

- **Använd hastighet för övergångar**. Av använder fast tid. På gör korta rörelser snabbare att slutföra än långa. Axlarna når målet samtidigt.
- **Övergångstid**. Standard är 1 sekund. Fältet är grått i hastighetsläge.
- **Övergångshastighet**. Standard är 30 % av rörelseområdet för den styrande axeln per sekund. Fältet är grått i tidsläge.

![Övergångar med tid och hastighet](../images/screenshots/1.1.4/sv/transitions.png)

## Inställningar

### Panorering

- **Fin hastighet**. Håll Ctrl och tryck på en piltangent. Standard är 50 % av vanlig hastighet.
- **Vanliga steg**. Pilarna i inre ringen tar normalt ett steg.
- **Snabba steg**. Pilarna i yttre ringen tar normalt fyra steg. Valet påverkar också hur snabbt kameran rör sig när du drar kameraknappen.
- **Vänd vänster och höger** eller **vänd upp och ned**. Vänd den axel som rör sig åt fel håll.
- **Dra kameraknappen**. Dra knappen för att panorera och luta. Stäng av om du vill styra med pilarna.
- **Dubbelklicka för kameraval**. Stäng av om ett klick ska öppna listan.

Du kan ändra valen före anslutning. Drivrutinen avgör stegens storlek, tillgängliga axlar och gränser.

![Panorering med steg och riktningsval](../images/screenshots/1.1.4/sv/settings.png)

### Zoom

Välj hur långt plus- och minusknapparna zoomar per tryck. Standard är ett drivrutinssteg. Du kan ändra valet före anslutning. Kameran måste stödja zoom. Reglaget väljer en position inom det aktuella synfältet.

### Program

- **Fråga om strömningen har startat**. Välj Ja när videoappen är klar, eller Nej för att lämna kameran frånkopplad. Appen frågar igen efter omstart, profilbyte eller ändring av valet. Av tillåter anslutning vid start.
- **Alltid överst**. Håll huvudfönstret över andra fönster.
- **Profilspråk**. Välj bland 15 språk. Automatiskt följer Windows språk om det stöds, annars engelska. Starta om appen. Valet gäller profilen.
- **Genvägar**. Skapa en skrivbordsgenväg eller be Windows fästa appen i aktivitetsfältet eller på Start-menyn. Valen gäller alla profiler. Bekräfta i Windows. För att fästa manuellt högerklickar du på ikonen i aktivitetsfältet eller på Start-menyn. För en portabel kopia kan du högerklicka på filen i Utforskaren.

![Programfliken med profilspråk och genvägar](../images/screenshots/1.1.4/sv/application.png)

## Video

Välj **Läs in bildinställningar** för att ansluta och visa tillgängliga reglage. Om drivrutinen saknar bildreglage kan Synfält vara den enda fliken.

**Automatiskt** låter kameran ändra värdet. Stäng av för att använda reglaget. Vid enbart automatisk styrning är kryssrutan låst och reglaget grått. Vid enbart manuell styrning är kryssrutan dold. Återställ bilden på en bildflik för att använda drivrutinens standardvärden. Värdena sparas per kamera och profil.

- **Fokus och exponering**. Förstärkning gör bilden ljusare och kan ge korn. Längre exponering gör den ljusare och kan ge rörelseoskärpa. Fokus väljer avståndet där motivet är skarpt.
- **Färg**. Vitbalans tar bort färgstick. Mättnad påverkar färgernas styrka. Gamma ändrar mellantonerna. Nyans flyttar färgerna runt färghjulet.
- **Ljus och detaljer**. Kontrast ändrar skillnaden mellan ljusa och mörka delar. Ljusstyrka påverkar hela bilden. Motljuskompensation gör ett motiv mot starkt ljus ljusare. Skärpa framhäver kanter.

### Ställ in synfältet

En större vinkel visar mer av scenen. Zoom beskär bilden inom vinkeln.

- Välj vid start den bredaste vinkeln, behåll aktuell vinkel eller använd en vinkel som drivrutinen rapporterar. Appen försöker vid sessionens första anslutning. Listan är grå tills en vinkel är känd.
- Tillåt manuell ändring för att visa vinkelväljaren under hjulet. Annars visas den aktuella vinkeln om den går att läsa. Drivrutinen måste rapportera minst två vinklar.
- Tillåt justering vid zoom- och panoreringsgränser för att pröva en annan vinkel. Tryck igen vid zoomgränsen. Vid sidogränsen försöker appen hitta en vinkel med mer utrymme. Den återställer utsnittet om rörelsen ändå stannar. Valet fungerar även när manuell ändring är av. Det kräver minst två vinklar.

På en Brio kan zooma ut vid 65° och minsta zoom pröva 78°. Tryck igen för att zooma ut i det nya synfältet. Ramknappen prövar bredaste vinkeln och minsta zoom på en gång. Kontrollera bilden i videoappen.

![Synfält med val vid start och vid gränser](../images/screenshots/1.1.4/sv/field-of-view.png)

## Profiler

- **Ny profil**. Ange ett unikt namn. Profilen får standardinställningar och blir aktiv.
- **Kopiera aktiv profil**. Kopiera inställningar och förinställningar och byt till kopian. Markeringen i listan väljer inte vilken profil som kopieras.
- **Byt namn på vald profil**. Välj en rad. Standardprofilen kan inte byta namn. Ange ett namn för att bekräfta. Ny och Kopiera kräver en inläst profil.
- Dubbelklicka på en profil för att byta. Välj om fönstrens läge, storlek och avdelare ska följa med eller hämtas från vald profil. Bytet startar om appen och rensar tillfälliga förinställningar.

## Kontakt och om

![Kontaktfliken med rapportknappar och supportpaket](../images/screenshots/1.1.4/sv/issues.png)

- **Rapportera ett problem** eller **föreslå en funktion**. Öppna rätt GitHub-formulär. Appen erbjuder en nyare version först om en sådan finns. Vid fel kan du spara ett supportpaket innan utkastet öppnas.
- **Spara supportpaket**. ZIP-filen innehåller en skärmbild, loggar, profildata och fönsterlayout. Kontrollera privata uppgifter och bifoga filen själv. Knapparna är grå medan en åtgärd pågår.
- Store-länken och QR-koden öppnar produktsidan. Övriga länkar öppnar källkoden och diskussionsforumet.

[Rapportera fel](Report%20a%20bug.md) · [Föreslå en funktion](Request%20a%20feature.md)

### Diagnostikloggar

Logginställningar gäller alla profiler. Spara för att använda valen eller avbryt. Välj en mapp, eller låt Automatiskt använda programmappen med `%LOCALAPPDATA%\CamPressets\Logs` som reserv. Sökvägen är skrivskyddad. Standard är 1 MiB per fil och två filer inklusive den öppna filen. Välj **Visa loggfil** för att hitta den senaste i Utforskaren. Appen meddelar om loggen saknas.

### Om

Se installerad version och utvecklare. Håll pekaren över versionen för fullständigt bygg-ID. Supportlänken öppnar utvecklarens sida. Välj **Öppna guider** eller **?** i huvudfönstret. Stäng appen och kopiera `%LOCALAPPDATA%\CamPressets` för säkerhetskopiering. Tillfälliga förinställningar gäller bara sessionen.

## Felmeddelande

Stäng dialogen och försök igen. Öppna appen igen om den avslutas. Visa loggen i Utforskaren eller rapportera på GitHub. Appen kan spara en ZIP-fil med skärmbild, loggar, profil- och fönsterdata samt systemrapport. Granska den före bifogning.

![Feldialog med rapportering, logg och stängningsknapp](../images/screenshots/1.1.4/sv/error-dialog.png)

[Daglig användning](DAILY-USE.md) · [Felsökning](TROUBLESHOOTING.md)
