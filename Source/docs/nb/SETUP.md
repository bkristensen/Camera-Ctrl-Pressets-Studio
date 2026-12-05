# Sett opp programmet

**[Still inn utsnitt uten et møte](#kameraforh%C3%A5ndsvisning)**

*Skrevet for Camera Control Studio 1.1.4.*

Bruk Camera Control Studio til å bevege kameraet og zoome. Se eller ta opp bildet i møte- eller videoappen. En **forhåndsinnstilling** lagrer ett utsnitt. En **profil** samler kameraet og innstillingene for ett oppsett.

[Feilsøking](TROUBLESHOOTING.md) · [Alle veiledninger](../USER-GUIDES.md)

## Installer og kontroller nedlastingen

Åpne [Camera Control Studio i Microsoft Store](https://apps.microsoft.com/detail/9mt38s8kmwlv). Velg **Hent**.

1. Hvis Store-appen ikke åpner, åpner du produktsiden i nettleseren og velger **Last ned**.
2. Finn filen i **Nedlastinger** eller i mappen du valgte.
3. Dobbeltklikk på installasjonsfilen og følg instruksjonene.

Hvis SmartScreen advarer, sjekk filnavnet og utgiveren under **Mer informasjon**. Velg **Kjør likevel** bare hvis Windows tilbyr valget, du stoler på filen fra den offisielle utgivelsen og enhetens regler tillater det. Lukk ellers advarselen. [Microsofts SmartScreen-veiledning](https://learn.microsoft.com/windows/apps/package-and-deploy/smartscreen-reputation)

Hvis veiledningsvinduet krever WebView2, installer [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/).

## Koble til kameraet

Velg profil nederst i hovedvinduet. Koble til kameraet og velg det med midtknappen i hjulet. Med standardinnstillingen dobbeltklikker du på midtknappen. Hvis appen spør om strømming er startet, kan du slå av spørsmålet i innstillingene mens du tester.

![Kameravalg med listen over tilkoblede kameraer](../images/screenshots/1.1.4/nb/camera-source.png)

Klikk på tannhjulet nederst. Innstillingene åpnes i et eget vindu. Du kan fortsatt bruke hovedvinduet. Velg en rad hvis en knapp er grå. Kameradriveren avgjør hvilke videokontroller som vises.

![Hovedvinduet ved siden av innstillingsvinduet](../images/screenshots/camera-preview/nb/main-settings.png)

Endre størrelsen på vinduene eller dra skillelinjen i hovedvinduet. Profilen husker begge vindusplasseringene, størrelsene og plasseringen av skillelinjen. Velg **Lukk** nederst i innstillingene. Hovedvinduet forblir åpent.

### Kameraforhåndsvisning

Bruk forhåndsvisningen til å sjekke utsnittet når du dreier kameraet, zoomer og lagrer utsnitt. Du kan gjøre det uten å starte et møte.

1. Klikk på øyet nederst i hovedvinduet og velg **Ja**. Kamerabildet åpnes i et eget vindu.
2. Drei kameraet og juster zoomen mens du ser på forhåndsvisningen.
3. Legg til et fast utsnitt i innstillingene. Gi det et navn og lagre. Bruk + i hovedvinduet hvis du bare trenger utsnittet i denne økten.
4. Flytt kameraet. Klikk på **▶** ved utsnittet for å hente det. Sjekk bildet i forhåndsvisningen.

Lukk det før du bruker kameraet i et møte eller til strømming. Forhåndsvisningen kan forstyrre møte- eller strømmeapper som bruker dette kameraet.

[Kameraforhåndsvisning](DAILY-USE.md#kameraforh%C3%A5ndsvisning) · [Test kameraet ditt](HARDWARE-TEST.md)

## Forhåndsinnstillinger

### Permanente forhåndsinnstillinger

Rett inn kameraet først. En permanent forhåndsinnstilling lagrer støttet panorering, vipping, zoom og eventuelt synsfelt for ett kamera i én profil.

- **Legg til**. Lagre utsnittet med et unikt navn og et symbol. Et symbol kan foreslå navn hvis feltet er tomt. Skriv inn et navn for å aktivere **Lagre**. **Avbryt** beholder listen.
- **Rediger navn og symbol**. Endre navn eller symbol for valgt rad. Utsnittet beholdes.
- **Erstatt med gjeldende posisjon**. Bruk kameraets nåværende utsnitt. Bekreft endringen. Navn og symbol beholdes.
- **Slett**. Fjern valgt rad etter bekreftelse.
- **Flytt opp eller ned**. Endre rekkefølgen begge steder. Pilen deaktiveres ved enden av listen.

Velg en rad for å aktivere redigering, erstatning, sletting og tilgjengelige piler. Legg til og Erstatt trenger en profil og et kamera som kan lese og endre minst én akse. Appen kan prøve å koble til hvis kameraet er frakoblet.

![Permanente forhåndsinnstillinger og redigeringsknapper](../images/screenshots/1.1.4/nb/presets.png)

### Overganger

- **Bruk hastighet for overganger**. Av gir fast varighet. På gjør at korte bevegelser tar mindre tid enn lange. Aksene når målet sammen.
- **Overgangstid**. Standard er 1 sekund. Feltet er grått i hastighetsmodus.
- **Overgangshastighet**. Standard er 30 % av området på aksen som styrer bevegelsen, per sekund. Feltet er grått i tidsmodus.

![Overganger med valg av tid eller hastighet](../images/screenshots/1.1.4/nb/transitions.png)

## Innstillinger

### Panorering

- **Fin hastighet**. Hold Ctrl og en piltast. Standard er 50 % av vanlig hastighet.
- **Vanlige steg**. Pilene i den indre ringen tar ett driversteg som standard.
- **Raske steg**. Pilene i den ytre ringen tar fire steg som standard. Valget påvirker også hastigheten når du drar kameraknappen.
- **Snu venstre og høyre** eller **snu opp og ned**. Snu bare aksen som beveger seg feil.
- **Dra kameraknappen**. Dra knappen for å panorere og vippe. Slå av for å styre med pilene.
- **Dobbeltklikk for kameravalg**. Slå av hvis ett klikk skal åpne listen.

Du kan endre valgene før du kobler til. Driveren bestemmer stegstørrelsen, tilgjengelige akser og stoppunkter.

![Panoreringsvalg og retningsinnstillinger](../images/screenshots/1.1.4/nb/settings.png)

### Zoom

Still inn hvor langt pluss- og minusknappene flytter zoomen per trykk. Standard er ett driversteg. Du kan endre valget før tilkobling. Kameraet må støtte zoom. Skyveknappen velger en posisjon innenfor gjeldende synsfelt.

### Program

- **Spør om strømmingen er startet**. Velg Ja når videoappen er klar, eller Nei for å la kameraet være frakoblet. Appen spør på nytt ved omstart, profilbytte eller endring av valget. Med valget av kan kameraet kobles til ved oppstart.
- **Alltid øverst**. Hold hovedvinduet over andre vinduer.
- **Profilspråk**. Velg blant 15 språk. Automatisk bruker Windows-språket når det støttes, ellers engelsk. Start appen på nytt. Hver profil har eget valg.
- **Snarveier**. Opprett en skrivebordssnarvei, eller be Windows feste appen til oppgavelinjen eller Start. Valgene gjelder alle profiler. Bekreft i Windows. Ved manuell festing høyreklikker du appikonet på oppgavelinjen eller i Start. For en portabel kopi kan du høyreklikke programfilen i Filutforsker.

![Program-fanen med profilspråk og snarveier](../images/screenshots/1.1.4/nb/application.png)

## Video

Velg **Last inn bildeinnstillinger** for å koble til og se tilgjengelige kontroller. Synsfelt kan være den eneste fanen hvis driveren ikke tilbyr andre kontroller.

**Automatisk** lar kameraet endre verdien. Slå av for å bruke skyveknappen. Ved ren automatikk er bryteren låst og skyveknappen grå. Ved ren manuell styring er bryteren skjult. **Tilbakestill bilde** gjenoppretter driverens standardverdier på bildefanene. Verdiene lagres for kameraet i profilen.

- **Fokus og eksponering**. Forsterkning gjør bildet lysere, men kan gi korn. Lengre eksponering gjør bildet lysere, men kan sløre bevegelse. Fokus bestemmer avstanden der motivet er skarpt.
- **Farge**. Hvitbalanse fjerner fargestikk. Metning styrker eller demper farger. Gamma justerer mellomtoner. Kulør flytter fargene på fargehjulet.
- **Lys og detaljer**. Kontrast endrer forskjellen mellom lyst og mørkt. Lysstyrke endrer hele bildet. Motlyskompensasjon gjør et motiv mot sterkt lys lysere. Skarphet fremhever kantene.

### Still inn synsfeltet

En større vinkel viser mer av scenen. Zoom beskjærer bildet innenfor den valgte vinkelen.

- Ved oppstart kan appen velge største vinkel, beholde gjeldende vinkel eller bruke en bestemt vinkel fra driveren. Appen prøver ved øktens første tilkobling. Listen er grå hvis ingen vinkler er kjent.
- Tillat manuell endring for å vise vinkelvelgeren under hjulet. Ellers viser appen vinkelen hvis den kan leses. Driveren må oppgi minst to vinkler.
- Tillat justering ved zoom- og panoreringsgrenser for å prøve en annen vinkel når kontrollen stopper. Trykk igjen ved zoomgrensen. Ved sidegrensen prøver appen en vinkel med mer plass og gjenoppretter utsnittet hvis bevegelsen fortsatt stopper. Dette virker også når manuelle endringer er av. Det krever minst to vinkler.

På en Brio kan zoom ut ved 65° og minste zoom prøve 78°. Trykk igjen for å zoome ut i det nye synsfeltet. Rammeknappen prøver videste vinkel og minste zoom i ett trinn. Kontroller bildet i videoappen.

![Synsfelt med valg for oppstart, manuell endring og grenser](../images/screenshots/1.1.4/nb/field-of-view.png)

## Profiler

- **Ny profil**. Skriv et unikt navn. Profilen starter med standardinnstillinger og blir aktiv.
- **Kopier aktiv profil**. Kopier innstillinger og forhåndsinnstillinger og bytt til kopien. Valgt rad endrer ikke hvilken profil som kopieres.
- **Gi valgt profil nytt navn**. Velg en rad. Standardprofilen kan ikke gis nytt navn. Skriv inn et navn for å bekrefte. Ny og Kopier krever en innlastet profil.
- Dobbeltklikk en profil for å bytte. Velg om plassering, størrelse og skillelinje skal følge med eller hentes fra den valgte profilen. Byttet starter appen på nytt og fjerner midlertidige forhåndsinnstillinger.

## Kontakt og om

![Kontaktfanen med rapportering og støttepakke](../images/screenshots/1.1.4/nb/issues.png)

- **Meld en feil** eller **foreslå en funksjon**. Åpne riktig GitHub-skjema. Appen tilbyr først en ny utgivelse hvis den finnes. Ved feil kan du lagre en støttepakke før du åpner utkastet.
- **Lagre støttepakke**. ZIP-filen inneholder skjermbilde, logger, profildata og vindusoppsett. Kontroller private opplysninger. Legg ved filen selv. Knappene deaktiveres mens en handling pågår.
- Store-lenken og QR-koden åpner produktsiden. GitHub-lenkene åpner kildekoden og diskusjonsforumet.

[Meld en feil](Report%20a%20bug.md) · [Foreslå en funksjon](Request%20a%20feature.md)

### Diagnoselogger

Velg logginnstillinger for alle profiler. Lagre for å bruke valgene eller avbryt. Velg en mappe, eller la Automatisk bruke programmappen med `%LOCALAPPDATA%\CamPressets\Logs` som reserve. Banen er skrivebeskyttet. Standardgrensene er 1 MiB per fil og to filer med den åpne filen. Velg **Vis loggfil** for å finne den nyeste i Filutforsker. Appen sier fra hvis det ikke finnes en logg.

### Om

Se installert versjon og utvikler. Hold pekeren over versjonen for full bygge-ID. Støttelenken åpner utviklerens side. Velg **Åpne veiledninger** eller bruk **?** i hovedvinduet. Lukk appen og kopier `%LOCALAPPDATA%\CamPressets` for å ta sikkerhetskopi. Midlertidige forhåndsinnstillinger varer bare i økten.

## Feilvindu

Lukk dialogen og prøv igjen. Hvis appen må avsluttes, åpner du den på nytt. Vis loggen i Filutforsker eller opprett en GitHub-rapport. Appen kan lage en støttepakke med dialogbilde, logger, profil- og vindusdata og systemrapport. Kontroller den før du legger den ved.

![Feilvindu med GitHub-rapport, logg og lukkeknapp](../images/screenshots/1.1.4/nb/error-dialog.png)

[Daglig bruk](DAILY-USE.md) · [Feilsøking](TROUBLESHOOTING.md)
