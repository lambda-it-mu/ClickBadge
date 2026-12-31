# <img src="ClickBadge.svg" width="48" height="48" align="middle" alt=""> ClickBadge

[Français](README.md) · [English (United States)](README-en-US.md) · [Español (España)](README-es-ES.md) · [Português (Portugal)](README-pt-PT.md)

Dokumentieren Sie Abläufe, markieren Sie Klicks und verbergen Sie vertrauliche Daten vor der Weitergabe.

[Windows x64](https://github.com/lambda-it-mu/ClickBadge/releases/latest) · [Benutzerhandbuch](Guide-de-DE.md) · [HTML](Guide-de-DE.html) · [CHANGELOG](CHANGELOG.md) · [GNU GPL v3](LICENSE)

## Erste Schritte

1. Entpacken Sie unter Windows 11 x64 mit .NET Framework ab 4.8 das vollständige portable ZIP-Archiv in einen beschreibbaren lokalen Ordner. Lassen Sie Bilder und HTML-Seiten bei `ClickBadge.exe`.
2. Öffnen Sie die [Übungsseite](Essai-de-DE.html) im Browser, starten Sie ClickBadge und wählen Sie das Browserfenster. Wählen Sie **Ganzes Fenster** und klicken Sie auf **Vorschau prüfen**.
3. Prüfen Sie den Ausschnitt. Klicken Sie auf **Starten** und wechseln Sie zurück in den Browser. Nutzen Sie die Klickautomatik oder Tastenkürzel. Öffnen Sie Kontextmenüs mit der rechten Maustaste und warten Sie kurz vor dem Linksklick auf den Eintrag.
4. Beenden Sie die Sitzung und wählen Sie **Aufnahmen bearbeiten**. Wählen Sie unnötige Schritte ab, schneiden Sie Bilder zu und maskieren Sie sensible Daten. Mit **Sortierte Kopie erstellen** bleibt das Original erhalten.

[![ClickBadge](de-DE-Interface.png)](Guide-de-DE.md)

**Nur aktiver Tab** erfasst den Inhalt unterstützter Anwendungen. **Bildschirmbereich** erfasst alles Sichtbare im Rechteck, einschließlich Benachrichtigungen und Teilen anderer Fenster. Citrix, RDP und andere Apps können Aufnahmen einschränken. Siehe [Anleitung](Guide-de-DE.md#sources).

## Textanmerkungen

Aktivieren Sie unter Aufnahmen bearbeiten eine Zeile und wählen Sie „Text…“. Geben Sie eine Zeile ein, wählen Sie Schriftart, Größe und Farben und ziehen Sie den Text an die gewünschte Stelle. Rahmen, transparenter Hintergrund und Pfeil sind optional. Klicken Sie auf das Ziel oder ziehen Sie die Pfeilspitze. Mit „Hinzufügen“ sind bis zu 32 Anmerkungen pro Aufnahme möglich. Wählen Sie eine Anmerkung zum Ändern oder Löschen. Übernehmen Sie die Änderungen und erstellen Sie eine sortierte Kopie. Nur die PNGs in Annotes zeigen den Text. Bewahren Sie Annotations.txt zur Bearbeitung mit der Sitzung auf. Die Datei enthält die Texte im Klartext. Maskieren Sie sensible Daten. Verschieben Sie Text oder Pfeilspitze, wenn sie außerhalb des Zuschnitts liegen.

Öffnen Sie Sitzungen mit Titeln ab ClickBadge 1.45. Für Textanmerkungen benötigen Sie mindestens Version 1.46 und dieselben Schriftarten. Weicht die Darstellung vom gespeicherten PNG ab, wird die Sortierung zum Schutz manueller Änderungen blockiert.

### Stil für Textanmerkungen wiederverwenden

Wählen Sie unter „Text…“ eine Anmerkung, passen Sie die Darstellung an und klicken Sie auf „Speichern unter…“. Geben Sie einen Namen wie „Tipp“ ein und klicken Sie auf „Erstellen“. Wählen Sie in einer anderen Sitzung die Anmerkung und unter „Stil“ den Eintrag „Tipp“. Prüfen Sie den Bildausschnitt und klicken Sie auf „Anwenden“. Der Stil enthält Schriftart, Größe, Text- und Hintergrundfarbe, Transparenz, Rahmen und Pfeiloption. Text und Positionen bleiben erhalten. „Ausgangswerte“ stellt die ursprüngliche Darstellung wieder her. Unter „Verwalten“ können Sie Stile aktualisieren, umbenennen oder löschen. Änderungen werden sofort gespeichert. Gespeicherte Sitzungen bleiben unverändert. Die Stile liegen in der lokalen Datei styles-textes.txt Ihres Windows-Kontos.

### Textstile exportieren

Wählen Sie unter „Text…“ den Eintrag „Verwalten → Stile exportieren…“. Markieren Sie die gewünschten gespeicherten Stile, prüfen Sie die Vorschau und klicken Sie auf „Exportieren…“. Wählen Sie einen neuen Dateinamen mit der Endung `.cbtextstyles`. Die Datei enthält ausschließlich die Namen und Formatierungen der ausgewählten Stile im Klartext. Prüfen Sie die Namen vor der Weitergabe. Beschriftungen, Positionen, Bildschirmaufnahmen und OCR-Profile bleiben auf Ihrem Computer. [Textstile teilen](Guide-de-DE.md#text-styles)

### Textstile importieren

Wählen Sie in ClickBadge ab Version 1.48.0 „Text… → Verwalten → Stile importieren…“ und öffnen Sie die `.cbtextstyles`-Datei. Markieren Sie die gewünschten Stile. Identische Stile mit gleichem Namen werden übersprungen. Bei unterschiedlicher Formatierung vergleichen Sie die Vorschauen und wählen „Kopie erstellen“ (Voreinstellung), „Behalten“ oder „Ersetzen“. Über „Alle Konflikte“ können Sie eine gemeinsame Aktion festlegen und einzelne Zeilen anpassen. Nach der Bestätigung werden die Stile sofort in der Bibliothek gespeichert. Wählen Sie einen Stil in der Liste „Stil“, um ihn auf die Beschriftung anzuwenden.

### Standardaktion für Textstile auswählen

Wählen Sie unter „Einstellungen → Standardaktionen bei Importkonflikten“ für „Stile für Textanmerkungen“ die Option „Kopie erstellen“, „Behalten“ oder „Ersetzen“. ClickBadge speichert die Einstellung sofort für Ihr Windows-Konto, unabhängig von den Markierungsstilen. Sie gilt für gleichnamige Stile mit unterschiedlicher Formatierung. Standardmäßig schlägt ClickBadge eine nummerierte Kopie vor oder behält eine bereits vorhandene identische Kopie. Sie können einzelne Zeilen vor der Bestätigung anpassen, ohne die Einstellung zu ändern.

### Einen oder mehrere Importe von Textstilen rückgängig machen

Öffnen Sie „Text… → Verwalten → Importverlauf…“. Wählen Sie unter „Importe zum Rückgängigmachen“ den Eintrag „Letzter Import“ oder mehrere aufeinanderfolgende Importe, beginnend mit dem neuesten. Datum und erster Stilname kennzeichnen den ältesten ausgewählten Import. Prüfen Sie die Vorschau und bestätigen Sie beispielsweise mit „3 Importe rückgängig machen“. „Zurück“ schließt die Vorschau ohne Änderungen. Ersetzte Stile werden wiederhergestellt und hinzugefügte Stile einschließlich Kopien entfernt. Vorhandene Beschriftungen behalten ihre Formatierung. Der Verlauf enthält auch nach einem Neustart die letzten 20 Importe, die die Bibliothek geändert haben. Wenn Sie einen Stil bearbeiten, umbenennen oder löschen, werden davon abhängige Importe aus dem Verlauf entfernt. Andere Importe bleiben verfügbar.

## Titel der Aufnahme

Wählen Sie unter Aufnahmen bearbeiten mit Strg oder Umschalt die gewünschten Zeilen und klicken Sie auf „Titel…“. Geben Sie bis zu 200 Zeichen ein und klicken Sie auf „Anwenden“. Der Titel bleibt beim Sortieren und Zuschneiden erhalten. Eine sortierte Kopie speichert die Spalte Titre in Etapes.csv und das Metadatenfeld Title in beiden PNGs, ohne den Titel ins Bild zu zeichnen. Für eine Kopie ohne Titel wählen Sie die Option zum Entfernen unter „Titel…“. Auch Text-, EXIF- und Zeitangaben der PNGs werden entfernt. Prüfen Sie sichtbare Inhalte und andere Dateien separat. Sitzungen ohne Titel verwenden sieben Spalten.

## **App-Sprache**

Öffnen Sie vor oder nach der Aufnahme **Einstellungen** → **App-Sprache**. In der französischen Oberfläche wählen Sie **Paramètres → Langue de l’application → Deutsch (Deutschland)**. Nach der Sprachwahl öffnet sich das Fenster erneut. Prüfen Sie die Vorschau noch einmal.

Der Windows-Modus erkennt regionale Varianten von Französisch, Englisch, Spanisch, Deutsch und Portugiesisch. Für andere Sprachen gilt US-Englisch. Bei vorhandenen Einstellungen ohne Sprachwahl bleibt Französisch aktiv. Die Auswahl wird pro Konto in `language.txt` gespeichert.

**Français** (`fr-FR`) · **English (United States)** (`en-US`) · **Español (España)** (`es-ES`) · **Deutsch (Deutschland)** (`de-DE`) · **Português (Portugal)** (`pt-PT`)

## OCR-Sprache

**Einstellungen → OCR-Sprache** · Wählen Sie eine der unter Windows installierten OCR-Sprachen. So können Sie bei deutscher Oberfläche englische Texte erkennen lassen. Die Auswahl wird für Ihr Konto gespeichert und gilt ab der nächsten Analyse ohne Neustart. (`ocr-language.txt`)

**Automatisch** bevorzugt Französisch, dann Englisch und danach die erste andere verfügbare Sprache. Ist Ihre Auswahl nicht mehr verfügbar, behält ClickBadge die Einstellung bei und weist auf die Ersatzsprache hin. Das Erkennungsfenster und `-check` zeigen die verwendete Sprache an. Ohne OCR können Sie Bereiche manuell maskieren.

### OCR-Sprache pro Profil

Öffnen Sie **OCR-Profile und Regeln…** und wählen Sie ein Profil aus. Wählen Sie eine unter Windows installierte **OCR-Sprache** und klicken Sie auf **Profil speichern**. Mit **Allgemeine Einstellung** gilt die Sprache aus den App-Einstellungen, wie bei Profilen ohne Sprachzuordnung.

ClickBadge wählt vor der Texterkennung für jede Aufnahme ein Profil aus. So können Sie Französisch und britisches Englisch in derselben Sitzung verwenden. Bei einem Profilwechsel werden nur Aufnahmen mit geänderter OCR-Sprache erneut gelesen. Ohne Profil gilt die allgemeine Einstellung.

Fehlt die Sprache, weist ClickBadge darauf hin und verwendet die allgemeine Einstellung, ohne das Profil zu ändern. Beim Umbenennen, Duplizieren und verschlüsselten Austausch bleibt die Sprache erhalten. Beim Zusammenführen gilt die Auswahl des Ausgangsprofils. Profile mit eigener Sprache erfordern ClickBadge 1.44.0 oder höher.

## **Tastenkürzel**

- **Alt + Q** drücken, um den Bereich (Fenster oder Tab) aufzunehmen.
- **Alt + Z** drücken, um den Bereich (Fenster oder Tab) mit Zeigermarkierung aufzunehmen.
- **Alt + D** drücken, um die Aufnahme bei vertraulichen Eingaben anzuhalten. Zum Fortsetzen erneut drücken.
- **Alt + F** drücken, um die Sitzung zu beenden.

Die Kürzel gelten mit und ohne Klickautomatik. Unter **Einstellungen** → **Tastenkürzel** können Sie Strg, Alt oder Alt Gr mit einem Buchstaben kombinieren. Bei einer festen Fläche gelten sie in allen Apps.

## Lokale Daten und OCR

Einstellungen und Profile liegen unter `%LOCALAPPDATA%\ClickBadge`. Existiert nur `%LOCALAPPDATA%\CaptureGuide`, wird dieser Ordner verwendet. Behalten Sie beim Verschieben einer Sitzung die Namen `Originaux`, `Annotes` und `Etapes.csv` bei.

Die Profilwahl je Aufnahme hat Vorrang vor Website, App und Standardprofil.

**Prüfen Sie jedes Bild vor der Weitergabe.** OCR kann Daten übersehen. Schützen Sie Originale und Sicherungen. Wörtliche Suchbegriffe können vertrauliche Daten enthalten. Senden Sie das Passwort getrennt vom .cgocrx-Profil. Dateien mit der Endung .cbstyles enthalten Namen und Einstellungen im Klartext.

## Befehlszeile

```bat
start "" /b /wait ".\ClickBadge.exe" -check
echo %ERRORLEVEL%
```

Verwenden Sie eine Option pro Aufruf. `-check` prüft die lokalen Voraussetzungen, `-version` zeigt die Version und `-help` die Hilfe. Rückgabecodes: 0 Erfolg, 1 Warnung, 2 fehlende Voraussetzung, 3 ungültiger Befehl oder Diagnosefehler.

## Kompilieren und testen

Schließen Sie ClickBadge und führen Sie diese Befehle in PowerShell ab 7.2 im Projektordner aus. Der Compiler verwendet .NET Framework und Windows-Metadaten. Die Übersetzungen sind im Programm enthalten. Anwendung und Anleitung funktionieren offline. Siehe [Abhängigkeiten](lambda-it-mu_Dependances_ClickBadge_v1.51.0.json).

```powershell
.\src\Compiler.cmd
if ($LASTEXITCODE) { throw $LASTEXITCODE }
.\src\Compiler.cmd test
if ($LASTEXITCODE) { throw $LASTEXITCODE }
.\tests\Verifier-Dependances.ps1
.\tests\Verifier-Langues.ps1
```

Testen Sie die Bearbeitung mit `tests\SortTests.exe de-DE`, OCR mit `tests\SortTests.exe de-DE ocr` und die Sprachwahl mit `tests\SortTests.exe language`. Verwenden Sie den vollständigen Programmpfad und für jeden Test einen leeren temporären Ordner. Mit `.\tools\Generer-Guide.ps1 -Langue de-DE` erzeugen Sie die Markdown-Anleitung aus HTML.

## Lizenz und Meldungen

© 2026 lambda-it-mu · [GNU GPL v3](LICENSE)

Forks und [Fehlermeldungen](https://github.com/lambda-it-mu/ClickBadge/issues/new/choose) mit Beispieldaten sind willkommen. Das offizielle Repository nimmt keine externen Beiträge an. Melden Sie [Sicherheitslücken vertraulich](https://github.com/lambda-it-mu/ClickBadge/security/advisories/new).
