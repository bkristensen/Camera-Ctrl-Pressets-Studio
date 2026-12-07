# Vianmääritys

*Kirjoitettu Camera Control Studion versiolle 1.1.5.*

Esiasetus tallentaa rajauksen. Kuvakulma määrää, kuinka paljon kamera näyttää.

## Kapea kuvakulma Zoom Workplacessa

**Oire.** Kuvan reunat puuttuvat. Zoomaus ja panorointi pysähtyvät liian varhain. Esiasetusten rajaus muuttuu. **Optimize for video sharing** voi olla poissa käytöstä. Sama rajoitus havaittiin Logitech BRIO Controlissa.

**Vahvistettu ilmoitetussa tapauksessa.** **Efficiency Mode** oli käytössä. Kuvakulma palautui, kun tila poistettiin käytöstä ja Zoom käynnistettiin uudelleen. Esiasetukset säilyivät. Mekanismia ei tunneta.

1. Avaa profiilikuva Zoom Workplacessa. Valitse **Settings → Meeting & webinar → Advanced**.
2. Poista **Efficiency Mode** kohdasta **Performance**. Kysy Zoomin ylläpitäjältä, jos valinta on lukittu.
3. Sulje Zoom kokonaan ja avaa se uudelleen. Tarkista kuvan reunat ja vertaa tallennettuja rajauksia videokuvaan.

Tapaus koski Windowsia, Zoom Workplacea, Logitech BRIOta, Logitech BRIO Controlia ja Camera Control Studio 0.7.0-beta.8:aa. Zoomin, ohjaimen ja laiteohjelmiston versioita ei kirjattu. [Zoom Support](https://support.zoom.com/hc/en/article?id=zm_kb&sysparm_article=KB0080877) · [GitHub #5](https://github.com/bkristensen/Camera-Ctrl-Pressets-Studio/issues/5)

## Kamera puuttuu tai ei ole käytettävissä

#### Zoomaus ei palaa tallennettuun arvoon

Kokeile zoomausta esikatselussa. Sulje esikatselu ja toista koe videosovelluksessa. Yksi testattu sisäinen kamera ei palannut ilmoittamaansa pienimpään suurennukseen esikatselun kanssa eikä ilman sitä. Tarkista kuva ja ilmoita kameran malli ja Windows-versio.

[Testaa kamerasi](HARDWARE-TEST.md)

## Kameran esikatselu

Esikatselu ei voinut näyttää videota. Kokous- tai suoratoistosovellus saattaa jo käyttää kameraa.

1. Sulje esikatselu.
2. Kytke kamera pois päältä sitä käyttävissä kokous- ja suoratoistosovelluksissa sekä selaimessa.
3. Avaa esikatselu uudelleen ja tarkista, näkyykö kuva.

Windows esti kameran käytön. Tarkista työpöytäsovellusten kameran käyttöoikeus Windowsin asetuksista ja yritä uudelleen.

[Kameran esikatselu](DAILY-USE.md#kameran-esikatselu) · [Microsoft Learn](https://learn.microsoft.com/windows/apps/develop/camera/process-media-frames-with-mediaframereader)

**Oire.** Kameraluettelo on tyhjä, aiempi kamera puuttuu tai säätimet eivät yhdistä lepotilan jälkeen. Mahdollisia syitä ovat USB, käyttöoikeudet, toinen sovellus tai lähetysvahvistus.

1. Tarkista USB-kaapeli. Aloita lähetys ennen **Kyllä**-valintaa, jos sovellus odottaa vahvistusta.
2. Tarkista Windowsin kameran käyttöoikeus. Testaa esikatselu Kamera-sovelluksessa ja sulje se.
3. Yhdistä lepotilan jälkeen käyttämällä kameransäädintä. Jos kamera puuttuu, avaa lähdeluettelo keskimmäisestä painikkeesta oletuksena kaksoisnapsauttamalla. Valitse kamera uudelleen.

Tarkista kameran nimi alareunasta ja varmista, että säädin muuttaa oikeaa kuvaa. Tämä koskee sisäisiä ja USB-kameroita. Samanaikainen käyttö riippuu ohjaimesta. [Microsoft Support](https://support.microsoft.com/en-us/windows/hardware/camera/camera-doesn-t-work-in-windows)

![Kameralähteiden luettelo](../images/screenshots/1.1.5/fi/camera-source.png)

## Säätimiä puuttuu tai sovellukset toimivat eri tavoin

Camera Control Studio käyttää Windows-ohjaimen tarjoamia säätimiä. Ohjain, laiteohjelmisto ja muut sovellukset voivat vaikuttaa säätimiin tai esikatseluun.

1. Valitse sama fyysinen kamera molemmissa sovelluksissa. Tarkista yksi esikatselu kerrallaan.
2. Sulje muut kameratyökalut, käynnistä videosovellus uudelleen ja kokeile tuettua säädintä.
3. Tarkista Windows Update ja valmistajan tukisivu tarkalle mallille. Noudata valmistajan päivitysohjeita.

Katso, mikä säädin muuttaa käytettävää videokuvaa. Kirjaa kameramalli sekä ohjaimen, laiteohjelmiston ja sovellusten versiot. [Microsoft Support](https://support.microsoft.com/en-us/windows/hardware/camera/camera-doesn-t-work-in-windows) · [Logitech BRIO 4K](https://support.logi.com/hc/en-us/articles/31952740030999-Specification-BRIO-4K)

## Liike pysähtyy, nykii tai kulkee väärään suuntaan

Ohjain määrää alueen ja askeleet. Sovellus voi kääntää nuolten suunnan. Logitech Camera Settings tai Logitech BRIO Control voi muuttaa kameran reagointia. Suunnan muutos on ilmoitettu, vaikka Zoomin kuva oli oikein päin. Akselia ja syytä ei ole vahvistettu.

1. Paina kehyskuvaketta pienennyspainikkeen alla. Kokeile nuolia ja zoomausta uudelleen.
2. Käännä vain virheellinen akseli kohdassa **Asetukset → Panorointi**.
3. Hienosäädä pitämällä Ctrl pohjassa ja painamalla nuolinäppäintä. Pidempi siirtymä ei pienennä ohjaimen askelta.
4. Kun lähetys on pois päältä, sulje Logitech-työkalu ja testaa molemmat akselit samalla zoomilla samassa videosovelluksessa. Avaa yksi työkalu kerrallaan ja tarkista, seuraako muutos sitä.

Varmista, että nuolet siirtävät kuvaa oikeaan suuntaan. Vertaa kuvassa näkyviä rajoja. Rajat riippuvat mallista, ohjaimesta ja videotilasta. [GitHub #3](https://github.com/bkristensen/Camera-Ctrl-Pressets-Studio/issues/3) · [GitHub #4](https://github.com/bkristensen/Camera-Ctrl-Pressets-Studio/issues/4)

## Kuvakulma tai esiasetus näyttää väärältä

Esiasetus kuuluu yhdelle kameralle ja profiilille. Vanha esiasetus ilman tallennettua kuvakulmaa pitää nykyisen kulman. Ohjaimessa ei ehkä ole valittavia kulmia.

1. Tarkista aktiivinen profiili ja kamera. Palauta koko kuva ja tarkista videokuva.
2. Tarkista käynnistyskulma kohdasta **Video → Kuvakulma**. Salli käsisäätö vertailua varten, jos ohjain tarjoaa kulmia.
3. Valitse esiasetus uudelleen. Noudata Zoom-ohjetta, jos kuva on kapea vain Zoomin aikana. Säilytä esiasetus testin ajan.

Vertaa kuvaa odotettuun rajaukseen. Valitse esiasetus uudelleen, kun kuvakulma on palautunut. [Asetukset](SETUP.md) · [Logitech BRIO 4K](https://support.logi.com/hc/en-us/articles/31952740030999-Specification-BRIO-4K)

Tarkista lokit ennen jakamista. Kerro kameramalli, versiot, vaiheet ja tulos. [Ilmoita virheestä](Report%20a%20bug.md) · [Kaikki oppaat](../USER-GUIDES.md)

## Zoom-jako ei käynnisty tai lopu

Avaa Zoomissa **Share**. Tarkista, että jako on sallittu ja **Screen 2**, **Share sound** ja **Optimize for video sharing** ovat käytettävissä. Valitse tarvittaessa Zoomissa **Stop Share**.

[Jaa näyttö 2 Zoomissa](DAILY-USE.md) [Zoom Support](https://support.zoom.com/hc/en/article?id=zm_kb&sysparm_article=KB0060596)
