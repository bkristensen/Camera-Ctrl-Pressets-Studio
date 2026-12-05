# Määritä sovellus

**[Säädä esiasetuksia aloittamatta kokousta](#kameran-esikatselu)**

*Kirjoitettu Camera Control Studion versiolle 1.1.4.*

Suuntaa kameraa ja zoomaa Camera Control Studiolla. Katso tai tallenna kuva kokous- tai videosovelluksessa. **Esiasetus** tallentaa yhden rajauksen. **Profiili** kokoaa kameran ja yhden kokoonpanon asetukset.

[Vianmääritys](TROUBLESHOOTING.md) · [Kaikki oppaat](../USER-GUIDES.md)

## Asenna sovellus ja tarkista lataus

Avaa [Camera Control Studio Microsoft Storessa](https://apps.microsoft.com/detail/9mt38s8kmwlv) ja valitse **Hanki**.

1. Jos Store-sovellus ei avaudu, avaa tuotesivu selaimessa ja valitse **Lataa**.
2. Etsi tiedosto **Lataukset**-kansiosta tai valitsemastasi kansiosta.
3. Kaksoisnapsauta asennustiedostoa ja noudata näytön ohjeita.

Jos SmartScreen varoittaa, tarkista tiedoston nimi ja julkaisija kohdasta **Lisätietoja**. Valitse **Suorita silti** vain, jos Windows tarjoaa vaihtoehdon, luotat virallisesta julkaisusta saatuun tiedostoon ja laitteen käytäntö sallii sen. Muussa tapauksessa sulje varoitus. [Microsoftin SmartScreen-ohje](https://learn.microsoft.com/windows/apps/package-and-deploy/smartscreen-reputation)

Asenna [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/), jos opasnäkymä pyytää sitä.

## Yhdistä kamera

Valitse profiili pääikkunan alareunasta. Kytke kamera ja valitse se ohjauspyörän keskipainikkeella. Oletusasetuksella kaksoisnapsauta keskipainiketta. Jos sovellus pyytää vahvistamaan suoratoiston aloituksen, poista kysely asetuksista testin ajaksi.

![Kameran valinta ja liitettyjen kameroiden luettelo](../images/screenshots/1.1.4/fi/camera-source.png)

Napsauta alareunan ratasta. Asetukset avautuvat omaan ikkunaansa. Voit edelleen käyttää pääikkunaa. Valitse rivi, jos painike on harmaa. Kameran ohjain määrää näkyvät videosäätimet.

![Pääikkuna erillisen asetusikkunan vieressä](../images/screenshots/camera-preview/fi/main-settings.png)

Muuta ikkunoiden kokoa tai vedä pääikkunan jakajaa. Profiili muistaa molempien ikkunoiden koon ja sijainnin sekä jakajan paikan. Valitse asetusten alareunassa **Sulje**. Pääikkuna jää auki.

### Kameran esikatselu

Tarkista rajaus kameran esikatselussa, kun käännät kameraa, zoomaat tai tallennat esiasetuksia. Voit tehdä sen aloittamatta kokousta.

1. Napsauta pääikkunan alareunan silmäpainiketta ja valitse **Kyllä**. Kamerakuva avautuu omaan ikkunaansa.
2. Suuntaa kamera nuolilla ja säädä zoomausta. Seuraa kuvaa esikatselussa.
3. Lisää pysyvä esiasetus asetuksissa. Nimeä ja tallenna se. Jos tarvitset rajauksen vain tämän istunnon ajaksi, käytä pääikkunan pluspainiketta.
4. Käännä kameraa. Palauta rajaus napsauttamalla esiasetuksen vieressä olevaa **▶**-painiketta. Tarkista kuva esikatselussa.

Sulje se ennen kokousta tai suoratoistoa. Esikatselu voi häiritä kokous- tai suoratoistosovelluksia, jotka käyttävät tätä kameraa.

[Kameran esikatselu](DAILY-USE.md#kameran-esikatselu) · [Testaa kamerasi](HARDWARE-TEST.md)

## Esiasetukset

### Pysyvät esiasetukset

Suuntaa kamera ensin. Pysyvä esiasetus tallentaa kameran tukemat panorointi-, kallistus- ja zoomausarvot sekä mahdollisen kuvakulman. Esiasetus kuuluu yhdelle kameralle yhdessä profiilissa.

- **Lisää**. Tallenna rajaus yksilöllisellä nimellä ja kuvakkeella. Kuvakkeen valinta voi ehdottaa nimeä, jos kenttä on tyhjä. Nimi ottaa **Tallenna**-painikkeen käyttöön. **Peruuta** säilyttää luettelon ennallaan.
- **Muokkaa nimeä ja kuvaketta**. Muuta valitun rivin nimeä tai kuvaketta. Rajaus säilyy.
- **Korvaa nykyisellä sijainnilla**. Käytä kameran nykyistä rajausta. Vahvista muutos. Nimi ja kuvake säilyvät.
- **Poista**. Poista valittu rivi vahvistuksen jälkeen.
- **Siirrä ylös tai alas**. Muuta järjestystä molemmissa ikkunoissa. Nuoli on harmaa luettelon päässä.

Valitse rivi, jotta voit muokata, korvata, poistaa tai siirtää sitä. Lisääminen ja korvaaminen vaativat profiilin ja kameran, jonka vähintään yhtä liikesuuntaa voi lukea ja säätää. Sovellus voi yrittää muodostaa yhteyden.

![Pysyvät esiasetukset ja muokkauspainikkeet](../images/screenshots/1.1.4/fi/presets.png)

### Siirtymät

- **Käytä nopeutta siirtymissä**. Pois käyttää kiinteää kestoa. Päällä lyhyet liikkeet päättyvät pitkiä nopeammin. Akselit saavuttavat kohteen yhdessä.
- **Siirtymän kesto**. Oletus on 1 sekunti. Kenttä on harmaa nopeustilassa.
- **Siirtymän nopeus**. Oletus on 30 % liikkeen määräävän akselin alueesta sekunnissa. Kenttä on harmaa, kun käytössä on kiinteä kesto.

![Siirtymän kesto ja nopeus](../images/screenshots/1.1.4/fi/transitions.png)

## Asetukset

### Panorointi

- **Hieno nopeus**. Pidä Ctrl painettuna ja käytä nuolinäppäintä. Oletus on 50 % normaalista nopeudesta.
- **Normaalit askeleet**. Sisärenkaan nuoli siirtää oletuksena yhden ohjaimen askeleen.
- **Nopeat askeleet**. Ulkorenkaan nuoli siirtää oletuksena neljä askelta. Arvo vaikuttaa myös kamerapainikkeen vetonopeuteen.
- **Vaihda vasen ja oikea** tai **vaihda ylös ja alas**. Käännä väärään suuntaan liikkuva akseli.
- **Vedä kamerapainiketta**. Suuntaa kameraa vetämällä. Poista valinta, jos haluat käyttää nuolia.
- **Valitse kamera kaksoisnapsauttamalla**. Poista valinta, jos yhden napsautuksen pitää avata luettelo.

Asetuksia voi muuttaa ennen yhdistämistä. Kameran ohjain määrää askelpituuden, liikesuunnat ja rajat.

![Panoroinnin askel- ja suuntavalinnat](../images/screenshots/1.1.4/fi/settings.png)

### Zoomaus

Valitse plus- ja miinuspainikkeen askel. Oletus on yksi ohjaimen askel. Arvon voi valita ennen yhdistämistä. Kamera tarvitsee zoomaustuen. Liukusäädin valitsee suurennuksen nykyisen kuvakulman sisällä.

### Sovellus

- **Kysy ennen kameran käyttöä, onko lähetys alkanut**. Valitse Kyllä, kun videosovellus on valmis. Ei jättää kameran irti. Sovellus kysyy uudelleen käynnistyksen, profiilin vaihdon tai tämän asetuksen muutoksen jälkeen. Pois sallii yhdistämisen käynnistyksessä.
- **Aina päällimmäisenä**. Pidä pääikkuna muiden ikkunoiden päällä.
- **Profiilin kieli**. Valitse 15 kielestä. Automaattinen käyttää tuettua Windowsin kieltä tai englantia. Käynnistä sovellus uudelleen. Valinta kuuluu profiilille.
- **Pikakuvakkeet**. Luo työpöydän pikakuvake tai pyydä Windowsia kiinnittämään sovellus tehtäväpalkkiin tai aloitusvalikkoon. Valinnat koskevat kaikkia profiileja. Vahvista Windowsissa. Kiinnitä käsin napsauttamalla sovelluskuvaketta hiiren kakkospainikkeella tehtäväpalkissa tai aloitusvalikossa. Kannettavan version tiedostoa voi napsauttaa Resurssienhallinnassa.

![Sovellus-välilehti, profiilin kieli ja pikakuvakkeet](../images/screenshots/1.1.4/fi/application.png)

## Video

Valitse **Lataa kuva-asetukset**. Sovellus yhdistää kameran ja näyttää käytettävissä olevat säätimet. Kuvakulma voi olla ainoa välilehti, jos kuva-asetuksia ei ole.

**Automaattinen** antaa kameran säätää arvoa. Poista valinta, jos haluat käyttää liukusäädintä. Pelkässä automaattitilassa valinta on lukittu ja säädin harmaa. Pelkässä käsisäädössä valinta piiloutuu. Palauta ohjaimen oletukset kuvan välilehdeltä. Arvot tallentuvat kameralle profiiliin.

- **Tarkennus ja valotus**. Vahvistus kirkastaa kuvaa ja voi lisätä kohinaa. Pidempi valotus kirkastaa kuvaa ja voi sumentaa liikkeen. Tarkennus valitsee etäisyyden, jolla kohde näkyy terävänä.
- **Väri**. Valkotasapaino korjaa värivirhettä. Kylläisyys muuttaa värien voimakkuutta. Gamma säätää keskisävyjä. Sävy siirtää värejä väriympyrällä.
- **Valo ja yksityiskohdat**. Kontrasti muuttaa vaalean ja tumman eroa. Kirkkaus vaikuttaa koko kuvaan. Vastavalon korjaus kirkastaa vastavalossa olevan kohteen. Terävyys korostaa reunoja.

### Valitse kuvakulma

Suurempi kulma näyttää enemmän. Zoom rajaa kuvaa valitun kulman sisällä.

- Valitse käynnistykseen laajin kulma, nykyinen kulma tai ohjaimen ilmoittama kulma. Sovellus yrittää käyttää sitä istunnon ensimmäisellä yhteyskerralla. Luettelo on harmaa, kun yhtään kulmaa ei tunneta.
- Salli käsisäätö, jos haluat kulmavalikon ohjauspyörän alle. Muuten sovellus näyttää nykyisen kulman, jos se voidaan lukea. Ohjaimen on ilmoitettava vähintään kaksi kulmaa.
- Salli kulman muuttaminen zoomauksen ja panoroinnin rajoilla. Paina zoomauspainiketta uudelleen rajalla. Sivurajalla sovellus kokeilee kulmaa, jossa voi olla tilaa. Jos liike ei jatku, se palauttaa rajauksen. Tämä toimii myös ilman käsisäätöä. Ohjaimen on ilmoitettava vähintään kaksi kulmaa.

Kun Brio on 65 asteessa ja pienimmällä zoomilla, pienennyspainike voi vaihtaa 78 asteeseen. Paina uudelleen käyttääksesi uutta kuvakulmaa. Kehyspainike kokeilee laajinta kulmaa ja pienintä zoomia samalla painalluksella. Tarkista tulos videosovelluksessa.

![Kuvakulman asetukset käynnistykseen ja liikerajoille](../images/screenshots/1.1.4/fi/field-of-view.png)

## Profiilit

- **Uusi profiili**. Anna yksilöllinen nimi. Profiili käyttää oletuksia ja tulee aktiiviseksi.
- **Kopioi aktiivinen profiili**. Kopioi asetukset ja esiasetukset ja siirry kopioon. Luettelon valinta ei vaihda kopioitavaa profiilia.
- **Nimeä valittu profiili uudelleen**. Valitse rivi. Oletusprofiilin nimeä ei voi vaihtaa. Anna nimi vahvistusta varten. Uusi ja Kopioi tarvitsevat ladatun profiilin.
- Vaihda profiilia kaksoisnapsauttamalla sitä. Valitse, säilytetäänkö ikkunoiden paikka, koko ja jakaja vai käytetäänkö kohdeprofiilin asetuksia. Vaihto käynnistää sovelluksen uudelleen ja poistaa tilapäiset esiasetukset.

## Yhteystiedot ja tietoja

![Yhteystietovälilehden ilmoituspainikkeet ja tukipaketti](../images/screenshots/1.1.4/fi/issues.png)

- **Ilmoita ongelmasta** tai **ehdota toimintoa**. Avaa GitHubin lomake. Sovellus tarjoaa ensin uudempaa versiota, jos sellainen on. Virhettä varten voit tallentaa tukipaketin ennen luonnoksen avaamista.
- **Tallenna tukipaketti**. ZIP sisältää kuvakaappauksen, lokit, profiilitiedot ja ikkunoiden asettelun. Tarkista yksityiset tiedot ja liitä paketti itse. Painikkeet ovat harmaita toiminnon aikana.
- Store-linkki ja QR-koodi avaavat tuotesivun. Muut linkit avaavat lähdekoodin ja keskustelun.

[Ilmoita virheestä](Report%20a%20bug.md) · [Ehdota toimintoa](Request%20a%20feature.md)

### Vianmäärityslokit

Lokiasetukset koskevat kaikkia profiileja. Tallenna valinnat tai peruuta. Valitse kansio tai anna Automaattisen käyttää ohjelmakansiota. Varakansio on `%LOCALAPPDATA%\CamPressets\Logs`. Polku on vain luku -tilassa. Oletus on 1 MiB tiedostoa kohti ja kaksi tiedostoa, avoin tiedosto mukaan lukien. Näytä uusin loki Resurssienhallinnassa. Sovellus kertoo, jos lokia ei ole.

### Tietoja

Katso asennettu versio ja kehittäjä. Siirrä osoitin version päälle nähdäksesi koontitunnisteen. Tukilinkki avaa kehittäjän sivun. Avaa oppaat tästä tai valitse pääikkunan **?**. Ota profiileista varmuuskopio sulkemalla sovellus ja kopioimalla `%LOCALAPPDATA%\CamPressets`. Tilapäiset esiasetukset kestävät vain istunnon ajan.

## Virheikkuna

Sulje ikkuna ja yritä uudelleen. Avaa sovellus uudelleen, jos se sulkeutuu. Näytä loki Resurssienhallinnassa tai tee ilmoitus GitHubissa. Tukipaketti voi sisältää kuvan virheikkunasta, lokit, profiili- ja ikkunatiedot sekä järjestelmäraportin. Tarkista paketti ennen liittämistä.

![Virheikkuna, GitHub-ilmoitus, loki ja sulkeminen](../images/screenshots/1.1.4/fi/error-dialog.png)

[Päivittäinen käyttö](DAILY-USE.md) · [Vianmääritys](TROUBLESHOOTING.md)
