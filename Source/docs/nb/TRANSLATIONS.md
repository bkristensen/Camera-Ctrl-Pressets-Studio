# Oversett Camera Control Studio

[Produktoversikt](https://camera-control-studio.briankristensen.dk/?lang=nb)

*Skrevet for Camera Control Studio 1.1.5.*

## Rediger et språk

1. Åpne `Source/Shared/Locales/<kode>.xml`. Bruk `en.xml` som referanse for sammenheng og nøkler.
2. Rediger teksten mellom `<text>`-taggene. Behold nøkler, plassholdere som `{0}` og lagrede ID-er. Lagre som UTF-8. Skriv & som `&amp;` i XML.
3. Hvis du endrer hjelpen, rediger den tilhørende mappen i `Source/docs`. Test lenker til veiledninger og bilder i visningen.

## Legg til et språk

1. Kopier `en.xml` til en fil med den nye språkkoden og oversett alle verdier.
2. Registrer kode og visningsnavn på samme indeks i `LanguageCodes` og `LanguageNames` i `Source/Shared/UiText.cs`. Tilpass visning fra høyre mot venstre ved behov.
3. Legg appens språk til i MSIX-manifestet. Følg en eksisterende mappe i `Source/docs` for en ny brukerveiledning. Legg den til i `USER-GUIDES.md` og kontroller at visningen åpner den.

## Test og send inn

Kjør `powershell -File scripts/check-translations.ps1` fra `Source` og bygg. Start med `--lang=<kode>`. Test dialogene i minste vindusstørrelse og naviger med tastaturet. Kontroller lange tekster, tekstretning og meldinger med plassholdere.

Følg [GitHub-veiledningen](GITHUB.md) for å åpne en pull request. Oppgi språk og kode, forklar endringene og si hva du testet. Legg ved et skjermbilde ved behov. Legg oppfølgingsendringer på samme gren.
