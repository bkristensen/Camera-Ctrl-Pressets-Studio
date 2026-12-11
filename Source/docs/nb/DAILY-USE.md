# Daglig bruk

[Produktoversikt](https://camera-control-studio.briankristensen.dk/?lang=nb)

**[Se kamerabildet uten å starte et møte](#kameraforh%C3%A5ndsvisning)**

![Hurtigguide for å styre kameraet, zoome, hente et lagret utsnitt, dra med midtknappen og åpne hele guiden. En gul pil peker på øyet nederst, som åpner kameraforhåndsvisningen.](../images/quick-guide/nb.png)

*Skrevet for Camera Control Studio 1.1.5.*

Beveg kameraet og zoom med Camera Control Studio. Se eller ta opp bildet i videoappen. En **forhåndsinnstilling** lagrer ett utsnitt. En **profil** samler kameraet og innstillingene.

**Forhåndsinnstillinger for direktestrømming**

Lagre utsnittene du trenger før du går direkte. Start med et oversiktsbilde av scenen, et nærbilde av taleren og et utsnitt av kafébordet. Gi forhåndsinnstillingene navn du finner raskt.

Når samtalen flytter seg, klikker du på **▶** ved neste utsnitt. Kameraet går til den lagrede posisjonen. Følg bildet i strømmeappen mens kameraet flytter seg.

![Piler kobler seks lagrede posisjoner til kamerautsnittene sine, blant annet hele scenen, taleren og kafébordet.](../images/preset-app-example-4k/preset-app-example-nb.png)

Velg kamera i videoappen. Velg profil nederst i Camera Control Studio. Dobbeltklikk kameraknappen midt i hjulet og velg samme kamera. Følg med på bildet mens du flytter kameraet.

![Retningshjul, zoom og lagrede utsnitt · Kameraforhåndsvisning](../images/screenshots/1.1.5/nb/main.png)

## Kameraforhåndsvisning

Klikk på øyet nederst i hovedvinduet og velg **Ja**. Kamerabildet åpnes i et eget vindu. Lukk det før du bruker kameraet i et møte eller til strømming. Forhåndsvisningen kan forstyrre møte- eller strømmeapper som bruker dette kameraet.

[Kameraet mangler eller er utilgjengelig](TROUBLESHOOTING.md#kameraforh%C3%A5ndsvisning) · [Test kameraet ditt](HARDWARE-TEST.md)

## Bruk en forhåndsinnstilling

Klikk ▶ på raden, dobbeltklikk navnet eller marker raden og trykk Enter.

| Farge | Betydning |
| --- | --- |
| Gul | Kameraet beveger seg mot lagret posisjon. |
| Grønn | Kameradriveren bekrefter posisjonen og eventuelt lagret synsfelt. |
| Blå | Forhåndsinnstillingen er ikke aktiv. |

Kontroller bildet i strømmingen. Hvis driveren ikke bekrefter i tide, blir raden blå. Les statusmeldingen nederst.

### Hurtigtaster for posisjoner

Velg **Legg til permanent forhåndsinnstilling** eller **Rediger forhåndsinnstilling** under **Innstillinger → Forhåndsinnstillinger**. Velg en **Hurtigtast**, for eksempel Ctrl+Shift+1, og lagre. Hurtigtasten henter posisjonen når Camera Control Studio kjører, selv om en annen app har fokus. Den gjelder for aktivt kamera og profil.

Dialogen advarer hvis hurtigtasten allerede er tildelt, eller hvis Windows ikke kan registrere den. Velg en annen kombinasjon. Velg **Ingen hurtigtast** og lagre for å fjerne hurtigtasten.

![Posisjonsdialog med Ctrl, Shift og tasten 1 valgt](../images/screenshots/1.1.5/nb/preset-editor.png)

## Finjuster utsnittet

Bruk de indre pilene for vanlige bevegelser og de ytre for større steg. Diagonalene flytter kameraet sidelengs og opp eller ned samtidig. Hold pilen inne for å fortsette. Slipp for å stoppe. En retning stopper ved driverens grense.

- **Kameraknappen**. Dobbeltklikk for å velge kamera. Hold og dra vannrett for å panorere og loddrett for å vippe. Dra lenger for å øke hastigheten til opptil to ganger rask hastighet. Slipp eller dra tilbake til startpunktet for å stoppe. Endre dette under **Innstillinger → Panorering**.
- **Zoom**. Trykk på forstørrelsesglassene eller hold inne for å gjenta. Dra skyveknappen for å velge zoom direkte.
- **Full ramme**. Trykk på rammeknappen under Zoom ut. Kameraet går til minste zoom og videste tilgjengelige vinkel. Vinduet beholder størrelsen.
### Piltaster og musehjul

Slå på **Styr kameraet med piltaster og musehjul** under **Innstillinger → Panorering**. Innstillingen er av som standard. Kontrollen virker bare når hovedvinduet har fokus.

Bruk piltastene til å panorere eller vippe kameraet i vanlige trinn. Hold Shift for raske trinn eller Ctrl for små trinn. Rull over kamerakontrollene for å zoome. Slipp piltasten eller trykk Esc for å stoppe.

![Innstillingen for piltaster og musehjul er slått av](../images/screenshots/1.1.5/nb/settings.png)

Manuell panorering, vipping eller zoom avbryter en overgang og fjerner aktiv farge. [Synsfelt](SETUP.md#still-inn-synsfeltet)

## Lagre et midlertidig utsnitt

Klikk **+** over listen. Skriv inn et navn og lagre. Utsnittet vises under de permanente radene uten ikon og gjelder bare for aktivt kamera og profil i denne økten. Marker en midlertidig rad og klikk **×** for å fjerne den. Opprett et permanent utsnitt under **Innstillinger → Forhåndsinnstillinger** hvis du vil bruke det senere. Permanente rader kan ikke endres i hovedlisten.

## Avslutt og få hjelp

Klikk **?** for veiledning, eller hold pekeren over en knapp for å se hva den gjør. Hvis en kontroll feiler, les statusmeldingen. Funksjonen kan være utilgjengelig eller mangle i driveren. Lukk appen som vanlig. Den husker aktiv profil og vindusoppsett.

Meld feil eller foreslå funksjoner under **Kontakt og om → Kontakt**. Oppsettveiledningen dekker kameraretning, varige utsnitt, bildevalg, profiler og bevegelsessteg.

## Feilvindu

Lukk dialogen og prøv igjen. Åpne appen på nytt hvis den avsluttes. Velg å vise loggen i Filutforsker eller rapportere på GitHub. Appen kan lagre en støttepakke med dialogbilde, logger, profil- og vindusdata og systemrapport. Kontroller pakken før du legger den ved.

![Feilvindu med GitHub-rapport, logg og lukkeknapp](../images/screenshots/1.1.5/nb/error-dialog.png)

[Oppsett](SETUP.md) · [Feilsøking](TROUBLESHOOTING.md)
