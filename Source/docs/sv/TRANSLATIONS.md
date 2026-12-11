# Översätt Camera Control Studio

[Produktöversikt](https://camera-control-studio.briankristensen.dk/?lang=sv)

*Skriven för Camera Control Studio 1.1.5.*

## Redigera ett språk

1. Öppna `Source/Shared/Locales/<kod>.xml`. Använd `en.xml` som referens för sammanhang och nycklar.
2. Redigera texten mellan `<text>`-taggarna. Behåll nycklar, platshållare som `{0}` och sparade ID:n. Spara som UTF-8. Skriv & som `&amp;` i XML.
3. Om du ändrar hjälpen, redigera motsvarande mapp i `Source/docs`. Testa länkar till guider och bilder i guidevisaren.

## Lägg till ett språk

1. Kopiera `en.xml` till en fil med den nya språkkoden och översätt alla värden.
2. Registrera kod och visningsnamn vid samma index i `LanguageCodes` och `LanguageNames` i `Source/Shared/UiText.cs`. Anpassa visning från höger till vänster vid behov.
3. Lägg till språket i MSIX-manifestet. Utgå från en befintlig mapp i `Source/docs` för en ny guide. Lägg till den i `USER-GUIDES.md` och kontrollera att guidevisaren kan öppna den.

## Testa och skicka in

Kör `powershell -File scripts/check-translations.ps1` från `Source` och bygg. Starta med `--lang=<kod>`. Testa dialogerna i minsta fönsterstorlek och navigera med tangentbordet. Kontrollera långa texter, läsriktning och meddelanden med platshållare.

Följ [GitHub-guiden](GITHUB.md) för att öppna en pull request. Ange språk och kod, beskriv ändringarna och vad du testade. Bifoga en skärmbild om den hjälper granskningen. Lägg uppföljningar på samma gren.
