[English](../en/DAILY-USE.md) · [Dansk](../da/DAILY-USE.md) · [Deutsch](DAILY-USE.md) · [Alle Sprachen](USER-GUIDES.md)

# Tägliche Nutzung

[Produktübersicht](https://camera-control-studio.briankristensen.dk/?lang=de)

**[Kamerabild ohne Besprechung ansehen](#kameravorschau)**

![Kurzanleitung zum Steuern und Zoomen der Kamera, Abrufen einer Position, Ziehen mit der mittleren Taste und Öffnen der vollständigen Anleitung. Ein gelber Hinweis zeigt auf das Auge unten, mit dem sich die Kameravorschau öffnen lässt.](../images/quick-guide/de.png)

*Geschrieben für Camera Control Studio 1.1.5.*

![Camera Control Studio zeigt die Kamerataste als Joystick und wie gespeicherte Positionen den Bildausschnitt in einer Videokonferenz wechseln](../images/app-zoom-banner.png)

[Fehlerbehebung](TROUBLESHOOTING.md)

Mit Camera Control Studio bewegst du die Kamera und stellst den Zoom ein. Bild und Aufnahme laufen in deiner Video-App. Eine **Position** speichert einen Bildausschnitt. Ein **Profil** speichert Kamera und Einstellungen für einen Aufbau.

**Positionen für Livestreams**

Speichere die Bildausschnitte, die du im Livestream brauchst. Beginne mit einer Gesamtansicht der Bühne, einer Nahaufnahme des Redners und einem Ausschnitt vom Cafétisch. Gib den Positionen Namen, die du schnell findest.

Wenn das Gespräch an einen anderen Ort wechselt, klicke neben dem nächsten Ausschnitt auf **▶**. Die Kamera fährt zur gespeicherten Position. Behalte das Bild in der Streaming-App im Blick, während sich die Kamera bewegt.

![Pfeile verbinden sechs gespeicherte Positionen mit ihren Bildausschnitten, darunter die ganze Bühne, der Redner und der Cafétisch.](../images/preset-app-example-4k/preset-app-example-de.png)

Öffne deine Video-App und wähle die Kamera. Öffne Camera Control Studio und wähle unten ein Profil. Doppelklicke auf die Kamerataste im Steuerrad und wähle dieselbe Kamera. Prüfe beim Bewegen das Bild in deiner Video-App.

![Kamerarad und Zoomregler neben der Positionsliste · Kameravorschau](../images/screenshots/1.1.5/de/main.png)

## Inhaltsverzeichnis

- [Allgemeines](#allgemeines)
- [Kameravorschau](#kameravorschau)
- [1. Position aktivieren](#1-position-aktivieren)
- [2. Bildausschnitt feinjustieren](#2-bildausschnitt-feinjustieren)
- [3. Temporäre Position speichern](#3-temporäre-position-speichern)
- [4. Beenden](#4-beenden)
- [5. Probleme melden](#5-probleme-melden)
- [Fehlerdialog](#fehlerdialog)

## Allgemeines

Klicken Sie auf **?**, um die Hilfe zu öffnen. Zeigen Sie auf eine Taste, um ihre Funktion zu sehen. Eine Richtung stoppt an der äußersten Grenze der Kamera. [So funktioniert der automatische Sichtfeldwechsel](SETUP.md#sichtfeld-einstellen)

## Kameravorschau

Klicken Sie unten im Hauptfenster auf das Auge und wählen Sie **Ja**. Das Livebild öffnet sich in einem eigenen Fenster. Schließen Sie es vor einer Besprechung oder einem Stream. Die Vorschau kann Besprechungs- und Streaming-Apps stören, die diese Kamera verwenden.

[Kameraverbindung und Kompatibilität](TROUBLESHOOTING.md#kameravorschau) · [Hardware testen](HARDWARE-TEST.md)

## 1. Position aktivieren

Klicken Sie in einer Zeile der Positionsliste auf ▶ oder doppelklicken Sie auf den Namen.
Sie können die Zeile auch auswählen und die Eingabetaste drücken.

| Farbe | Bedeutung |
| --- | --- |
| Gelb | Die Anwendung fährt die Position an. |
| Grün | Der Kameratreiber meldet, dass die gespeicherten Koordinaten erreicht wurden. |
| Blau | Die Position ist nicht als aktiv markiert. |

Grün bedeutet, dass der Treiber die gespeicherte Position und gegebenenfalls das Sichtfeld meldet. Prüfen Sie das Bild im Stream. Kann der Treiber den Ausschnitt nicht rechtzeitig bestätigen, wird die Zeile blau. Lesen Sie die Statusmeldung.

### Tastenkürzel für Positionen

Wählen Sie unter **Einstellungen → Positionen** die Option **Dauerhaftes Preset hinzufügen** oder **Preset bearbeiten**. Wählen Sie ein **Tastenkürzel**, etwa Strg+Umschalt+1, und speichern Sie. Es ruft die Position auf, solange Camera Control Studio läuft. Dabei kann eine andere App den Fokus haben. Das Kürzel gilt für die aktive Kamera und das aktive Profil.

Der Dialog warnt, wenn das Tastenkürzel schon vergeben ist oder Windows es nicht registrieren kann. Wählen Sie eine andere Kombination. Zum Entfernen wählen Sie **Kein Tastenkürzel** und speichern.

![Positionsdialog mit ausgewählten Tasten Strg, Umschalt und 1](../images/screenshots/1.1.5/de/preset-editor.png)

## 2. Bildausschnitt feinjustieren

### Schwenken

Nutze die inneren Pfeile für normale Bewegungen und die äußeren für größere Schritte. Die schrägen Pfeile bewegen die Kamera gleichzeitig seitlich und nach oben oder unten. Halte einen Pfeil gedrückt, um weiterzufahren. Lass ihn zum Anhalten los.

![Kamerarad mit zwei Pfeilringen und der Kamerataste in der Mitte](../images/screenshots/1.1.5/de/main.png)

### Kamerataste in der Mitte des Kamerarads

- **Doppelklicken Sie, um eine Kamera zu wählen.** Die Kameraliste öffnet sich.
- **Gedrückt halten und ziehen.** Beginnen Sie auf dem Kamerasymbol. Ziehen Sie seitwärts zum Schwenken oder nach oben oder unten zum Neigen. Kurzes Ziehen bewegt die Kamera langsam. Weiteres Ziehen erhöht das Tempo bis auf das Doppelte der schnellen Stufe. Lassen Sie die Taste los oder führen Sie den Zeiger zum Ausgangspunkt zurück, um anzuhalten.

Unter **Einstellungen → Schwenken** können Sie das Ziehen ausschalten oder die Kamera mit einem Klick wählen. Beide Optionen werden im aktiven Profil gespeichert.

### Zoomen

Verwenden Sie die Lupentasten zum Zoomen. Halten Sie eine Lupentaste gedrückt, um den Vorgang zu wiederholen.
Der Zoom ändert sich, während Sie den Schieberegler ziehen.

### Vollbild wiederherstellen

Klicken Sie auf die quadratische Taste mit dem Rahmensymbol unter der Taste zum Herauszoomen. Die Kamera zoomt so weit wie möglich heraus und wählt ihr weitestes Sichtfeld, sofern sie diese Einstellung unterstützt. So ändert sich der Bildausschnitt. Die Fenstergröße bleibt gleich.

### Schwenken abbrechen

Drücken Sie Esc, um einen laufenden Schwenk abzubrechen.

> Manuelles Schwenken, Neigen oder Zoomen bricht den Positionswechsel ab und hebt die farbliche Markierung der aktiven Position auf.

### Pfeiltasten und Mausrad

Aktivieren Sie **Kamera mit Pfeiltasten und Mausrad steuern** unter **Einstellungen → Schwenken**. Die Option ist standardmäßig aus. Die Steuerung funktioniert nur, wenn das Hauptfenster den Fokus hat.

Mit den Pfeiltasten schwenken und neigen Sie in normalen Schritten. Halten Sie Umschalt für schnelle oder Strg für feine Schritte. Zoomen Sie mit dem Mausrad über der Kamerasteuerung. Lassen Sie zum Anhalten die Pfeiltaste los oder drücken Sie Esc.

![Die Kamerasteuerung mit Pfeiltasten und Mausrad ist deaktiviert](../images/screenshots/1.1.5/de/settings.png)

## 3. Temporäre Position speichern

Klicken Sie über der Positionsliste auf **+**, geben Sie einen Namen ein und speichern Sie. Die aktuelle Position erscheint unter den festen Positionen.
Temporäre Positionen haben kein Symbol. Sie bleiben bis zum Schließen der Anwendung erhalten und werden für jedes Profil und jede Kamera getrennt gespeichert.

Wählen Sie eine temporäre Zeile aus und klicken Sie über der Positionsliste auf **×**, um sie zu entfernen. Beim Schließen der Anwendung werden alle temporären Positionen entfernt.
Wenn Sie eine Position später wiederverwenden möchten, legen Sie sie unter **Einstellungen → Positionen** an. Feste Positionen lassen sich in der Hauptliste weder bearbeiten noch löschen.

## 4. Beenden

Lesen Sie bei einer Störung die Meldung im Statusbereich unten. Möglicherweise unterstützt die Kamera die Funktion nicht oder ist nicht verfügbar.

Schließen Sie die Anwendung wie gewohnt. Das aktive Profil und das Fensterlayout werden gespeichert.

## 5. Probleme melden

Melden Sie Fehler oder schlagen Sie Funktionen unter **Kontakt & Info → Kontakt** vor.

Siehe [Einrichtung](SETUP.md) für Kamerarichtung, feste Positionen, Bildeinstellungen, Profile und Bewegungsschritte.

## Fehlerdialog

Wenn ein unerwarteter Fehler einen Vorgang stoppt, schließe den Dialog und versuche es erneut. Wenn der Dialog das Ende der App ankündigt, starte sie neu.

![Fehlerdialog mit Schaltflächen zum Melden, Anzeigen des Protokolls und Schließen](../images/screenshots/1.1.5/de/error-dialog.png)

**Protokolldatei anzeigen** markiert das Diagnoseprotokoll im Datei-Explorer, sofern es vorhanden ist. **Auf GitHub melden** bietet an, eine Support-ZIP zu speichern, und öffnet dann die Fehlervorlage auf GitHub. Die ZIP-Datei kann ein Bildschirmfoto des Dialogs, Protokolle, Profil- und Fenstereinstellungen sowie einen Systembericht enthalten. Prüfe die Datei und hänge sie selbst an den Entwurf an.
