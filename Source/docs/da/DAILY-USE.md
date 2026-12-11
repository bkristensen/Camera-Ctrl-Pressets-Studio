[English](../en/DAILY-USE.md) · [Dansk](DAILY-USE.md) · [Deutsch](../de/DAILY-USE.md) · [Alle guidesprog](USER-GUIDES.md)

# Daglig brug

[Produktoversigt](https://camera-control-studio.briankristensen.dk/?lang=da)

**[Se kameraet uden at starte et møde](#kameravisning)**

![Hurtig guide til at styre og zoome kameraet, vælge en gemt position, trække med midterknappen og åbne den fulde guide. En gul pil peger på øjeknappen nederst, som åbner kameravisningen.](../images/quick-guide/da.png)

*Skrevet til Camera Control Studio 1.1.5.*

![Camera Control Studio viser kameraknappen som joystick og hvordan gemte positioner skifter udsnittet i et videomøde](../images/app-zoom-banner.png)

[Fejlfinding](TROUBLESHOOTING.md)

Brug Camera Control Studio til at dreje, vippe og zoome med kameraet. Brug dit møde- eller videoprogram til at se eller optage billedet. En **position** gemmer ét udsnit. En **profil** samler kamera og indstillinger for én opsætning.

**Positioner til livestreaming**

Gem de udsnit, du forventer at bruge, før du går live. Start med et bredt billede af scenen, et nærbillede af taleren og et udsnit af cafébordet. Giv positionerne navne, du kan finde hurtigt.

Når samtalen flytter sig, klikker du på **▶** ved det næste udsnit. Kameraet går tilbage til den gemte position. Følg billedet i streamingprogrammet, mens kameraet flytter sig.

![Pile forbinder seks gemte positioner med deres kameraudsnit, blandt andet hele scenen, taleren og cafébordet.](../images/preset-app-example-4k/preset-app-example-da.png)

Åbn dit møde- eller videoprogram, og vælg kameraet. Åbn Camera Control Studio, og vælg profil nederst. Dobbeltklik på kameraknappen i hjulet, og vælg det samme kamera. Se billedet i videoprogrammet, mens du flytter kameraet.

![Kamerahjul og zoomskyder ved siden af positionslisten · Kameravisning](../images/screenshots/1.1.5/da/main.png)

## Indholdsfortegnelse

- [Generelt](#generelt)
- [Kameravisning](#kameravisning)
- [1. Aktivér en position](#1-aktivér-en-position)
- [2. Finjustér billedudsnittet](#2-finjustér-billedudsnittet)
- [3. Gem en midlertidig position](#3-gem-en-midlertidig-position)
- [4. Afslut](#4-afslut)
- [5. Fejl eller mangler](#5-fejl-eller-mangler)
- [Fejldialog](#fejldialog)

## Generelt
Klik på **?** for at få hjælp. Hold musen over en knap for at se, hvad den gør. En retning stopper ved den sidste grænse, kameraet kan nå. [Sådan virker automatisk synsfelt](SETUP.md#indstil-synsfeltet)

## Kameravisning

Klik på øjet nederst i hovedvinduet, og vælg **Ja**. Kamerabilledet åbner i et separat vindue. Luk det, før du bruger kameraet i et møde eller til streaming. Kameravisningen kan forstyrre møde- eller streamingprogrammer, der bruger kameraet.

[Forbindelse og kompatibilitet](TROUBLESHOOTING.md#kameravisning) · [Test dit kamera](HARDWARE-TEST.md)

## 1. Aktivér en position

Tryk ▶ på en række i positionslisten, eller dobbeltklik på navnet.
Du kan også markere rækken og trykke Enter.

| Farve | Betydning |
| --- | --- |
| Gul | Programmet flytter mod positionen. |
| Grøn | Kameradriveren melder, at de gemte koordinater er nået. |
| Blå | Positionen er ikke markeret som aktiv. |

Grøn betyder, at driveren melder de gemte koordinater og et eventuelt gemt synsfelt tilbage. Tjek billedet i din udsendelse. Rækken bliver blå, hvis driveren ikke kan bekræfte udsnittet i tide. Læs statusbeskeden for at se hvorfor.

### Genveje til positioner

Vælg **Tilføj permanent position** eller **Rediger position** under **Indstillinger → Positioner**. Vælg en **Tastaturgenvej**, for eksempel Ctrl+Shift+1, og gem. Genvejen henter positionen, mens Camera Control Studio kører, også når et andet program har fokus. Den gælder for det aktive kamera og den aktive profil.

Dialogen advarer, hvis genvejen allerede er tildelt, eller hvis Windows ikke kan registrere den. Vælg en anden kombination. Vælg **Ingen genvej**, og gem, hvis du vil fjerne genvejen.

![Positionsdialog med Ctrl, Shift og tasten 1 valgt](../images/screenshots/1.1.5/da/preset-editor.png)

## 2. Finjustér billedudsnittet

### Panorering
Brug de inderste pile til normale bevægelser og de yderste til større bevægelser. De skrå pile flytter kameraet til siden og op eller ned på samme tid. Hold en pil nede for at fortsætte, og slip for at stoppe.

![Kamerahjulet med retningspile i to ringe og kameraknappen i midten](../images/screenshots/1.1.5/da/main.png)

### Kameraknappen midt i hjulet

- **Dobbeltklik for at vælge kamera.** Så åbner listen med kameraer.
- **Hold nede og træk.** Start på kameraikonet. Træk til siden for at panorere eller op og ned for at vippe kameraet. Et kort træk giver langsom bevægelse, og et længere træk øger farten op til det dobbelte af den hurtige hastighed. Slip knappen, eller før markøren tilbage til startpunktet for at stoppe.

Under **Indstillinger → Panorering** kan du slå træk fra eller vælge kamera med ét klik. Begge valg gemmes i den aktive profil.

### Zoom
Brug lupknapperne til at zoome. Hold en lupknap nede for at gentage.
Træk i skyderen for at justere zoom løbende.

### Gendan fuldt billede

Klik på den firkantede knap med rammeikonet under Zoom ud. Kameraet zoomer så langt ud som muligt og vælger det bredeste synsfelt, hvis kameraet understøtter det. Knappen ændrer kamerabilledet. Vinduet beholder sin størrelse.

### Afbryd panorering
Du kan afbryde en startet panorering ved at trykke på ESC.

> Manuel panorering, lodret bevægelse eller zoom afbryder positionsskiftet og fjerner den aktive farve.

### Piletaster og musehjul

Slå **Styr kameraet med piletaster og musehjul** til under **Indstillinger → Panorering**. Indstillingen er slået fra som standard. Styringen virker kun, når hovedvinduet har fokus.

Brug en piletast til at panorere eller vippe i normale trin. Hold Shift nede for hurtige trin eller Ctrl for fine trin. Rul med musehjulet over kamerastyringen for at zoome. Slip piletasten, eller tryk på Esc for at stoppe.

![Indstillingen til piletaster og musehjul er slået fra](../images/screenshots/1.1.5/da/settings.png)

## 3. Gem en midlertidig position

Tryk **+** over positionslisten, skriv et navn, og gem. Den aktuelle position vises under de faste positioner.
Midlertidige positioner har intet ikon. De gælder kun, indtil programmet lukkes, og holdes adskilt for hver profil og hvert kamera.

Markér en midlertidig række, og tryk på **×** over positionslisten for at fjerne den. Alle midlertidige positioner forsvinder, når programmet lukkes.
Skal en position bruges senere, skal du oprette den under **Indstillinger → Positioner**. Faste positioner kan ikke rettes eller slettes i hovedlisten.

## 4. Afslut

Læs beskeden i statusområdet i bunden, hvis en funktion fejler. Kameraet kan mangle funktionen eller være utilgængeligt.

Luk programmet normalt. Den aktive profil og vinduets udseende huskes.

## 5. Fejl eller mangler
Rapportér fejl eller foreslå funktioner under **Kontakt & Om → Kontakt**.

Se [Opsætning](SETUP.md) for kamera retning, permanente positioner, billedindstillinger, profiler og bevægelsestrin.

## Fejldialog

Luk dialogen, og prøv igen, hvis en uventet fejl stopper en handling. Hvis dialogen siger, at programmet lukker, skal du åbne det igen.

![Fejldialog med knapper til at rapportere fejlen, finde logfilen og lukke](../images/screenshots/1.1.5/da/error-dialog.png)

**Vis logfil** markerer diagnoseloggen i Stifinder, når den er tilgængelig. **Rapportér på GitHub** tilbyder at gemme en support-ZIP og åbner derefter fejlskabelonen på GitHub. ZIP-filen kan indeholde et skærmbillede af dialogen, logfiler, profil- og vinduesindstillinger samt en systemrapport. Gennemgå filen, og vedhæft den selv til kladden.
