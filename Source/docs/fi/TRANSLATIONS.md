# Camera Control Studion kääntäminen

[Tuotteen yleiskatsaus](https://camera-control-studio.briankristensen.dk/?lang=fi)

*Kirjoitettu Camera Control Studion versiolle 1.1.5.*

## Muokkaa olemassa olevaa kieltä

1. Avaa `Source/Shared/Locales/<koodi>.xml`. Tarkista asiayhteys ja avaimet tiedostosta `en.xml`.
2. Muokkaa `<text>`-tagien välistä tekstiä. Säilytä avaimet, paikkamerkit kuten `{0}` ja tallennetut tunnukset. Tallenna UTF-8-muodossa. Kirjoita XML:ssä & merkintänä `&amp;`.
3. Jos muokkaat ohjeita, käytä vastaavaa kansiota kohdassa `Source/docs`. Testaa ohjeiden ja kuvien linkit ohjeiden katseluohjelmassa.

## Lisää kieli

1. Kopioi `en.xml` uuden kielikoodin nimiseksi tiedostoksi ja käännä kaikki arvot.
2. Rekisteröi koodi ja näyttönimi samalla indeksillä taulukoissa `LanguageCodes` ja `LanguageNames` tiedostossa `Source/Shared/UiText.cs`. Huomioi tarvittaessa oikealta vasemmalle luettavat kielet.
3. Lisää kieli MSIX-manifestiin. Tee ohje jonkin `Source/docs`-kansion rakenteen mukaan. Lisää se tiedostoon `USER-GUIDES.md` ja tarkista, että ohje aukeaa katseluohjelmassa.

## Tarkista ja lähetä

Suorita kansiosta `Source` komento `powershell -File scripts/check-translations.ps1` ja koosta sovellus. Käynnistä komennolla `--lang=<koodi>`. Testaa valintaikkunat pienimmässä ikkunakoossa ja liiku näppäimistöllä. Tarkista pitkät tekstit, lukusuunta ja paikkamerkkejä sisältävät viestit.

Tee pull request [GitHub-ohjeen](GITHUB.md) mukaan. Mainitse kieli ja koodi, kerro muutoksista ja kuvaile testit. Liitä kuvakaappaus, jos se helpottaa asettelun arviointia. Tee tarkistuksen aikaiset muutokset samaan haaraan.
