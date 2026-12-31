# <img src="ClickBadge.svg" width="48" height="48" align="middle" alt=""> ClickBadge — Benutzerhandbuch

WINDOWS 64-BIT / VERSION 1.51.0

Dokumentieren Sie Abläufe, markieren Sie Klicks und verbergen Sie vertrauliche Daten vor der Weitergabe.

ZIP entpacken und [Guide-de-DE.html](Guide-de-DE.html) zum Offline-Lesen oder [Essai-de-DE.html](Essai-de-DE.html) zum Üben öffnen.

[Français](Guide.md) · [English (United States)](Guide-en-US.md) · [Español (España)](Guide-es-ES.md) · [Português (Portugal)](Guide-pt-PT.md) · [Erste Aufnahme](#first) · [Aufnahmemodi](#sources) · [Sprache und Einstellungen](#settings) · [Tastenkürzel](#keys) · [Sortieren und zuschneiden](#edit) · [Textstile teilen](#text-styles) · [Markierungen und Farben](#markers) · [Stile teilen und Importe rückgängig machen](#styles) · [Daten maskieren oder ersetzen](#mask) · [Lokale Texterkennung](#ocr) · [OCR-Profile und Regeln](#profiles) · [Websites, Apps und Aufnahmen](#links) · [Geschützte Profile teilen](#share) · [Speichern und prüfen](#files) · [Befehlszeile und Hilfe](#cli)

<a name="first"></a>

## Erste Aufnahme

Entpacken Sie unter Windows 11 x64 mit .NET Framework ab 4.8 die gesamte ZIP-Datei in einen beschreibbaren lokalen Ordner. Lassen Sie Programm, HTML-Seiten und Bilder zusammen.

Öffnen Sie [die Übungsseite](Essai-de-DE.html) im Browser und starten Sie ClickBadge.exe. Wählen Sie das Browserfenster und **Ganzes Fenster**. Auf Französisch finden Sie die Sprachwahl unter Paramètres → Langue de l’application → Deutsch (Deutschland).

### Vorschau prüfen

Wählen Sie über **Ordner** einen Speicherort und klicken Sie auf **Vorschau prüfen**. Prüfen Sie die Bildränder. Starten Sie nicht bei schwarzem oder falschem Bild. Aktivieren Sie **Links- und Rechtsklicks erfassen** und **Ergebnis nach 1 Sekunde aufnehmen**. Klicken Sie auf **Starten**, wechseln Sie zum Browser und klicken Sie zweimal im Abstand von zwei Sekunden auf die Schaltfläche. Beenden Sie mit Alt + F und wählen Sie **Öffnen**.

[![Vorschau prüfen](de-DE-Interface.png)](de-DE-Interface.png)

_Vorschau prüfen · Bild vergrößern_

> Üben Sie mit erfundenen Daten. Pausieren Sie vor vertraulichen Eingaben. Setzen Sie erst fort, wenn die Daten nicht mehr sichtbar sind. Schützen Sie Originale, Sicherungen und Profile.

<a name="sources"></a>

## Aufnahmemodi

### Ganzes Fenster

Die Aufnahme enthält auch die Fensterleisten. Wählen Sie für Citrix oder RDP das wiederhergestellte Fenster des lokalen Clients. Manche Sitzungen blockieren Aufnahmen.

### Nur aktiver Tab

Lassen Sie den Tab im Browser, in Notepad++, Windows Terminal oder im Windows-11-Datei-Explorer aktiv. Beim Explorer wird nur die Dateiliste erfasst. Nach einem Tabwechsel zum ursprünglichen Tab zurückkehren und fortsetzen. Nach einer Größenänderung warten, bis der Ausschnitt angepasst ist, und ggf. die letzte Aktion wiederholen.

### Bildschirmbereich

Klicken Sie auf **Auswählen** und ziehen Sie ein Rechteck. Esc bricht ab. Prüfen Sie die Vorschau. Alles im festen Bereich wird aufgenommen, auch Benachrichtigungen und Teile anderer Fenster. Nach Änderungen der Bildschirmanordnung die Sitzung beenden und den Bereich neu wählen.

[![Bildschirmbereich](de-DE-Zone-ecran.png)](de-DE-Zone-ecran.png)

_Bildschirmbereich · Bild vergrößern_

### Rechtsklick

Öffnen Sie das Kontextmenü per Rechtsklick, warten Sie kurz und wählen Sie mit links einen Eintrag. Fehlt das Menü im Bild, verwenden Sie **Bildschirmbereich**.

<a name="settings"></a>

## Sprache und Einstellungen

### App-Sprache

Öffnen Sie vor oder nach der Aufnahme **Einstellungen** → **App-Sprache**. Wählen Sie eine Sprache oder **Windows-Sprache verwenden**. Das Fenster öffnet sich erneut und die Auswahl bleibt für Ihr Konto gespeichert. Prüfen Sie die Vorschau erneut.

[![App-Sprache](de-DE-Parametres.png)](de-DE-Parametres.png)

_App-Sprache · Bild vergrößern_

### OCR-Sprache

**Einstellungen → OCR-Sprache** · Wählen Sie eine der unter Windows installierten OCR-Sprachen. So können Sie bei deutscher Oberfläche englische Texte erkennen lassen. Die Auswahl wird für Ihr Konto gespeichert und gilt ab der nächsten Analyse ohne Neustart.

**Automatisch** bevorzugt Französisch, dann Englisch und danach die erste andere verfügbare Sprache. Ist Ihre Auswahl nicht mehr verfügbar, behält ClickBadge die Einstellung bei und weist auf die Ersatzsprache hin. Das Erkennungsfenster und `-check` zeigen die verwendete Sprache an. Ohne OCR können Sie Bereiche manuell maskieren.

Bei der ersten Verwendung gilt die Windows-Sprache. Varianten von Französisch, Englisch, Spanisch, Deutsch und Portugiesisch verwenden fr-FR, en-US, es-ES, de-DE und pt-PT. Sonst gilt en-US. Bei vorhandenen Einstellungen ohne Sprachwahl bleibt Französisch aktiv. OCR, Daten und Dateinamen ändern sich nicht. Systemdialoge können der Windows-Sprache folgen.

### Darstellung

Wählen Sie Windows, **Hell** oder **Dunkel**. Der blaue Rahmen zeigt Ihre Auswahl. Das Windows-Design bleibt unverändert.

[![Darstellung](de-DE-Parametres-clairs.png)](de-DE-Parametres-clairs.png)

_Darstellung · Bild vergrößern_

### Neue Aufnahme

Kehren Sie zu **Neue Aufnahme** zurück. Fehlt ein neues Fenster in der Liste, klicken Sie auf **Aktualisieren**.

[![Neue Aufnahme](de-DE-Interface-claire.png)](de-DE-Interface-claire.png)

_Neue Aufnahme · Bild vergrößern_

### Kompaktes Fenster

[![Kompaktes Fenster](de-DE-Interface-compacte.png)](de-DE-Interface-compacte.png)

_Kompaktes Fenster · Bild vergrößern_

Bei geringer Breite zeigt die Seitenleiste Symbole. Bewegen Sie die Maus darüber, um die Funktionen zu sehen.

### Großes Fenster

[![Großes Fenster](de-DE-Interface-agrandie.png)](de-DE-Interface-agrandie.png)

_Großes Fenster · Bild vergrößern_

Vergrößern Sie das Fenster für mehr Details. Die App merkt sich Größe und Position jedes Fensters auch bei mehreren Bildschirmen.

### Größe und Position

Unter **Einstellungen** auf **Zurücksetzen** klicken und bestätigen. Das Hauptfenster wird zentriert. Die 20 weiteren Fenster werden beim Öffnen zurückgesetzt. Design, Aufnahmen und Profile bleiben erhalten.

[![Größe und Position](de-DE-Reinitialisation.png)](de-DE-Reinitialisation.png)

_Größe und Position · Bild vergrößern_

<a name="keys"></a>

## Tastenkürzel

| Tasten | Aktion | Verwendung |
| --- | --- | --- |
| <kbd>Alt + Q</kbd> | Manuelle Aufnahme | drücken, um den Bereich (Fenster oder Tab) aufzunehmen. |
| <kbd>Alt + Z</kbd> | Aufnahme mit Markierung | drücken, um den Bereich (Fenster oder Tab) mit Zeigermarkierung aufzunehmen. |
| <kbd>Alt + D</kbd> | Pause / weiter | drücken, um die Aufnahme bei vertraulichen Eingaben anzuhalten. Zum Fortsetzen erneut drücken. |
| <kbd>Alt + F</kbd> | Beenden | drücken, um die Sitzung zu beenden. |

Die Kürzel funktionieren auch im festen Bildschirmbereich. Zeigen Sie mit der Maus auf ein Kürzel, um die Hilfe einzublenden.

### Tastenkürzel

Die Kürzel funktionieren mit und ohne Klickautomatik. Lassen Sie das Zielfenster im Vordergrund. Bei einem festen Bereich gelten die Kürzel in allen Apps. Unter **Einstellungen** → **Tastenkürzel** die Aktion wählen, Strg, Alt oder Alt Gr mit A bis Z drücken und mit **Speichern** bestätigen. Bei Konflikten ein anderes Kürzel wählen.

[![Tastenkürzel](de-DE-Raccourcis.png)](de-DE-Raccourcis.png)

_Tastenkürzel · Bild vergrößern_

<a name="edit"></a>

## Sortieren und zuschneiden

### Aufnahmen bearbeiten

Öffnen Sie den Ordner mit Etapes.csv. Entfernen Sie das Häkchen bei **Behalten** oder drücken Sie Entf zum Ausschließen. **Ergebnisse entfernen** entfernt Folgebilder. Vergleichen Sie **Vorher** und **Nachher** vor dem Speichern.

[![Aufnahmen bearbeiten](de-DE-Tri.png)](de-DE-Tri.png)

_Aufnahmen bearbeiten · Bild vergrößern_

### Zuschneiden

Ziehen Sie den gewünschten Ausschnitt auf oder geben Sie Pixelränder ein. Wählen Sie **Diese Aufnahme** oder **Ganze Sitzung**. Bei unterschiedlichen Bildgrößen proportionale Ränder verwenden.

[![Zuschneiden](de-DE-Recadrage.png)](de-DE-Recadrage.png)

_Zuschneiden · Bild vergrößern_

### Vorschau

Der Klickmittelpunkt muss sichtbar bleiben. Korrigieren Sie Zeilen mit „!“ einzeln oder wählen Sie **Zuschnitte aufheben**. Beim Speichern werden die Koordinaten angepasst.

[![Vorschau](de-DE-Apercu-recadrage.png)](de-DE-Apercu-recadrage.png)

_Vorschau · Bild vergrößern_

### Titel der Aufnahme

Wählen Sie unter Aufnahmen bearbeiten mit Strg oder Umschalt die gewünschten Zeilen und klicken Sie auf „Titel…“. Geben Sie bis zu 200 Zeichen ein und klicken Sie auf „Anwenden“. Der Titel bleibt beim Sortieren und Zuschneiden erhalten. Eine sortierte Kopie speichert die Spalte Titre in Etapes.csv und das Metadatenfeld Title in beiden PNGs, ohne den Titel ins Bild zu zeichnen. Für eine Kopie ohne Titel wählen Sie die Option zum Entfernen unter „Titel…“. Auch Text-, EXIF- und Zeitangaben der PNGs werden entfernt. Prüfen Sie sichtbare Inhalte und andere Dateien separat. Sitzungen ohne Titel verwenden sieben Spalten.

[![Titel der Aufnahme](de-DE-Titre.png)](de-DE-Titre.png)

_Titel der Aufnahme_

### Textanmerkungen

Aktivieren Sie unter Aufnahmen bearbeiten eine Zeile und wählen Sie „Text…“. Geben Sie eine Zeile ein, wählen Sie Schriftart, Größe und Farben und ziehen Sie den Text an die gewünschte Stelle. Rahmen, transparenter Hintergrund und Pfeil sind optional. Klicken Sie auf das Ziel oder ziehen Sie die Pfeilspitze. Mit „Hinzufügen“ sind bis zu 32 Anmerkungen pro Aufnahme möglich. Wählen Sie eine Anmerkung zum Ändern oder Löschen. Übernehmen Sie die Änderungen und erstellen Sie eine sortierte Kopie. Nur die PNGs in Annotes zeigen den Text. Bewahren Sie Annotations.txt zur Bearbeitung mit der Sitzung auf. Die Datei enthält die Texte im Klartext. Maskieren Sie sensible Daten. Verschieben Sie Text oder Pfeilspitze, wenn sie außerhalb des Zuschnitts liegen.

Öffnen Sie Sitzungen mit Titeln ab ClickBadge 1.45. Für Textanmerkungen benötigen Sie mindestens Version 1.46 und dieselben Schriftarten. Weicht die Darstellung vom gespeicherten PNG ab, wird die Sortierung zum Schutz manueller Änderungen blockiert.

[![Textanmerkungen](de-DE-Texte.png)](de-DE-Texte.png)

_Textanmerkungen_

### Stil für Textanmerkungen wiederverwenden

Wählen Sie unter „Text…“ eine Anmerkung, passen Sie die Darstellung an und klicken Sie auf „Speichern unter…“. Geben Sie einen Namen wie „Tipp“ ein und klicken Sie auf „Erstellen“. Wählen Sie in einer anderen Sitzung die Anmerkung und unter „Stil“ den Eintrag „Tipp“. Prüfen Sie den Bildausschnitt und klicken Sie auf „Anwenden“. Der Stil enthält Schriftart, Größe, Text- und Hintergrundfarbe, Transparenz, Rahmen und Pfeiloption. Text und Positionen bleiben erhalten. „Ausgangswerte“ stellt die ursprüngliche Darstellung wieder her. Unter „Verwalten“ können Sie Stile aktualisieren, umbenennen oder löschen. Änderungen werden sofort gespeichert. Gespeicherte Sitzungen bleiben unverändert. Die Stile liegen in der lokalen Datei styles-textes.txt Ihres Windows-Kontos.

[![Stil für Textanmerkungen wiederverwenden](de-DE-Style-texte.png)](de-DE-Style-texte.png)

_Stil für Textanmerkungen wiederverwenden_

<a name="text-styles"></a>

### Textstile exportieren

Wählen Sie unter „Text…“ den Eintrag „Verwalten → Stile exportieren…“. Markieren Sie die gewünschten gespeicherten Stile, prüfen Sie die Vorschau und klicken Sie auf „Exportieren…“. Wählen Sie einen neuen Dateinamen mit der Endung `.cbtextstyles`. Die Datei enthält ausschließlich die Namen und Formatierungen der ausgewählten Stile im Klartext. Prüfen Sie die Namen vor der Weitergabe. Beschriftungen, Positionen, Bildschirmaufnahmen und OCR-Profile bleiben auf Ihrem Computer.

[![Textstile exportieren](de-DE-Partage-texte.png)](de-DE-Partage-texte.png)

_Textstile exportieren_

### Textstile importieren

Wählen Sie in ClickBadge ab Version 1.48.0 „Text… → Verwalten → Stile importieren…“ und öffnen Sie die `.cbtextstyles`-Datei. Markieren Sie die gewünschten Stile. Identische Stile mit gleichem Namen werden übersprungen. Bei unterschiedlicher Formatierung vergleichen Sie die Vorschauen und wählen „Kopie erstellen“ (Voreinstellung), „Behalten“ oder „Ersetzen“. Über „Alle Konflikte“ können Sie eine gemeinsame Aktion festlegen und einzelne Zeilen anpassen. Nach der Bestätigung werden die Stile sofort in der Bibliothek gespeichert. Wählen Sie einen Stil in der Liste „Stil“, um ihn auf die Beschriftung anzuwenden.

[![Textstile importieren](de-DE-Import-texte.png)](de-DE-Import-texte.png)

_Textstile importieren_

<a name="text-default"></a>

### Standardaktion für Textstile auswählen

Wählen Sie unter „Einstellungen → Standardaktionen bei Importkonflikten“ für „Stile für Textanmerkungen“ die Option „Kopie erstellen“, „Behalten“ oder „Ersetzen“. ClickBadge speichert die Einstellung sofort für Ihr Windows-Konto, unabhängig von den Markierungsstilen. Sie gilt für gleichnamige Stile mit unterschiedlicher Formatierung. Standardmäßig schlägt ClickBadge eine nummerierte Kopie vor oder behält eine bereits vorhandene identische Kopie. Sie können einzelne Zeilen vor der Bestätigung anpassen, ohne die Einstellung zu ändern.

<a name="text-undo"></a>

### Einen oder mehrere Importe von Textstilen rückgängig machen

Öffnen Sie „Text… → Verwalten → Importverlauf…“. Wählen Sie unter „Importe zum Rückgängigmachen“ den Eintrag „Letzter Import“ oder mehrere aufeinanderfolgende Importe, beginnend mit dem neuesten. Datum und erster Stilname kennzeichnen den ältesten ausgewählten Import. Prüfen Sie die Vorschau und bestätigen Sie beispielsweise mit „3 Importe rückgängig machen“. „Zurück“ schließt die Vorschau ohne Änderungen. Ersetzte Stile werden wiederhergestellt und hinzugefügte Stile einschließlich Kopien entfernt. Vorhandene Beschriftungen behalten ihre Formatierung. Der Verlauf enthält auch nach einem Neustart die letzten 20 Importe, die die Bibliothek geändert haben. Wenn Sie einen Stil bearbeiten, umbenennen oder löschen, werden davon abhängige Importe aus dem Verlauf entfernt. Andere Importe bleiben verfügbar.

[![Einen oder mehrere Importe von Textstilen rückgängig machen](de-DE-Annulation-texte.png)](de-DE-Annulation-texte.png)

_Einen oder mehrere Importe von Textstilen rückgängig machen_

<a name="markers"></a>

## Markierungen und Farben

### Markierungen und Masken

Öffnen Sie **Einstellungen** → **Marken und Masken**. Wählen Sie Farben für Kreis, Hintergrund, Nummer und Maske. **Automatischer Kontrast** wählt Schwarz oder Weiß für die Nummer. Speichern Sie die Vorgaben für künftige Aufnahmen.

[![Markierungen und Masken](de-DE-Annotations.png)](de-DE-Annotations.png)

_Markierungen und Masken · Bild vergrößern_

### Markierungen

Wählen Sie im Editor Nummern mit Strg oder Umschalt aus und klicken Sie auf **Markierungen**. Die Zeilenauswahl ist unabhängig von den Häkchen unter **Behalten**.

[![Markierungen](de-DE-Reperes-selection.png)](de-DE-Reperes-selection.png)

_Markierungen · Bild vergrößern_

### Markierungen anpassen

Wenden Sie den Stil auf die Auswahl oder die Sitzung an. ◆ kennzeichnet einen eigenen Stil. **Sitzungsstil verwenden** stellt den gemeinsamen Stil wieder her.

[![Markierungen anpassen](de-DE-Reperes.png)](de-DE-Reperes.png)

_Markierungen anpassen · Bild vergrößern_

### Speichern unter

Geben Sie einen Namen ein und wählen Sie **Erstellen**. Farben, Kontrast, Stärke und Plakettengröße werden gespeichert. Die Maske bleibt unabhängig.

[![Speichern unter](de-DE-Style-repere.png)](de-DE-Style-repere.png)

_Speichern unter · Bild vergrößern_

<a name="styles"></a>

## Stile teilen und Importe rückgängig machen

### Stile exportieren

Unter **Verwalten ▾** auf **Stile exportieren** klicken. Stile markieren und **Exportieren** wählen. Die Datei .cbstyles enthält Namen und Einstellungen im Klartext. Prüfen Sie die Namen vor dem Teilen.

[![Stile exportieren](de-DE-Styles-export.png)](de-DE-Styles-export.png)

_Stile exportieren · Bild vergrößern_

### Stile importieren

Öffnen Sie die erhaltene Datei und vergleichen Sie die Stile. Identische Duplikate werden übersprungen.

[![Stile importieren](de-DE-Styles-import.png)](de-DE-Styles-import.png)

_Stile importieren · Bild vergrößern_

### Standard bei Konflikten

Wählen Sie bei Namenskonflikten **Behalten**, **Ersetzen** oder **Kopie erstellen**. Sie können zuerst alle Konflikte gleich behandeln und einzelne Zeilen anpassen. Unter **Einstellungen** → **Standardaktionen bei Importkonflikten → Markierungsstile** legen Sie die Vorgabe fest. Prüfen Sie die Anzahl der Ersetzungen vor der Bestätigung.

[![Standard bei Konflikten](de-DE-Styles-conflits.png)](de-DE-Styles-conflits.png)

_Standard bei Konflikten · Bild vergrößern_

### Importverlauf

Wählen Sie im Verlauf bis zu 20 der letzten Importe aus. Prüfen Sie, welche Stile wiederhergestellt oder gelöscht werden. Sitzungen bleiben unverändert. Spätere Stiländerungen können das Rückgängigmachen verhindern.

[![Importverlauf](de-DE-Styles-annulation.png)](de-DE-Styles-annulation.png)

_Importverlauf · Bild vergrößern_

<a name="mask"></a>

## Daten maskieren oder ersetzen

### Maskieren oder ersetzen

Wählen Sie eine Aufnahme und **Maskieren oder ersetzen**. Zeichnen Sie ein Rechteck mit etwas Rand. Leerer Text erzeugt eine deckende Maske. Wählen Sie eine Farbe oder die **Pipette**. Rechtsklick entfernt einen Bereich, Strg+Z macht den letzten Schritt rückgängig.

[![Maskieren oder ersetzen](de-DE-Masquage.png)](de-DE-Masquage.png)

_Maskieren oder ersetzen · Bild vergrößern_

### Alle Masken

Nutzen Sie **Ganze Sitzung** nur bei gleichbleibenden Positionen. Prüfen Sie nach dem Scrollen jede Aufnahme und passen Sie verschobene Bereiche einzeln an.

[![Alle Masken](de-DE-Apercu-masquage.png)](de-DE-Apercu-masquage.png)

_Alle Masken · Bild vergrößern_

### Ersatztext

Geben Sie einen erfundenen Wert wie 12345-jdoe ein und wählen Sie den Hintergrund. Jedes Rechteck kann einen eigenen Text enthalten.

[![Ersatztext](de-DE-Remplacement.png)](de-DE-Remplacement.png)

_Ersatztext · Bild vergrößern_

### Vorschau

Prüfen Sie die Lesbarkeit und achten Sie auf sichtbare Zeichen am Rand. Passen Sie jede Aufnahme vor dem Speichern an.

[![Vorschau](de-DE-Apercu-remplacement.png)](de-DE-Apercu-remplacement.png)

_Vorschau · Bild vergrößern_

<a name="ocr"></a>

## Lokale Texterkennung

> Die automatische Erkennung von Telefonnummern ist unabhängig von der Anzeigesprache auf französische Formate ausgelegt. Prüfen Sie weitere Formate mit der Zusatzsuche oder maskieren Sie sie manuell.

### OCR-Erkennung

Klicken Sie im Editor auf **OCR-Erkennung**. Windows-OCR sucht E-Mail-Adressen, IPv4-Adressen, Benutzerkennungen, mögliche Codes und Telefonnummern auch an wechselnden Positionen. Ergänzen Sie Namen oder Referenzen mit Semikolon als Trennzeichen und klicken Sie auf **Suchen**.

[![OCR-Erkennung](de-DE-OCR.png)](de-DE-OCR.png)

_OCR-Erkennung · Bild vergrößern_

**Groß-/Kleinschreibung** berücksichtigt die Schreibweise. **Nur ganze Wörter** schließt Treffer innerhalb längerer Wörter aus. Beide Optionen sind für die Zusatzsuche zunächst aus. Wiederholen Sie die Suche nach einer Änderung. Die automatische Erkennung bleibt unverändert.

### Ersetzungen vorbereiten

Prüfen Sie die Vorschläge. Ändern Sie den Text, leeren Sie die Zelle zum Maskieren oder entfernen Sie das Häkchen zum Überspringen. Wählen Sie **Ersetzungen vorbereiten** und prüfen Sie alle Vorschaubilder. Ergänzen Sie fehlende Bereiche manuell.

[![Ersetzungen vorbereiten](de-DE-Apercu-OCR.png)](de-DE-Apercu-OCR.png)

_Ersetzungen vorbereiten · Bild vergrößern_

<a name="profiles"></a>

## OCR-Profile und Regeln

### OCR-Sprache pro Profil

Öffnen Sie **OCR-Profile und Regeln…** und wählen Sie ein Profil aus. Wählen Sie eine unter Windows installierte **OCR-Sprache** und klicken Sie auf **Profil speichern**. Mit **Allgemeine Einstellung** gilt die Sprache aus den App-Einstellungen, wie bei Profilen ohne Sprachzuordnung.

ClickBadge wählt vor der Texterkennung für jede Aufnahme ein Profil aus. So können Sie Französisch und britisches Englisch in derselben Sitzung verwenden. Bei einem Profilwechsel werden nur Aufnahmen mit geänderter OCR-Sprache erneut gelesen. Ohne Profil gilt die allgemeine Einstellung.

[![OCR-Sprache pro Profil](de-DE-Langue-profil.png)](de-DE-Langue-profil.png)

_OCR-Sprache pro Profil_

Fehlt die Sprache, weist ClickBadge darauf hin und verwendet die allgemeine Einstellung, ohne das Profil zu ändern. Beim Umbenennen, Duplizieren und verschlüsselten Austausch bleibt die Sprache erhalten. Beim Zusammenführen gilt die Auswahl des Ausgangsprofils. Profile mit eigener Sprache erfordern ClickBadge 1.44.0 oder höher.

### Neues Profil

Markieren Sie nach der Analyse die gewünschten Zeilen und wählen Sie **Neues Profil**. Verwenden Sie einen neutralen Namen. Er bleibt sichtbar, obwohl Ihr Windows-Konto die Regeln schützt.

[![Neues Profil](de-DE-Profil-creation.png)](de-DE-Profil-creation.png)

_Neues Profil · Bild vergrößern_

### OCR-Profil

Wählen Sie nach der Analyse ein Profil aus, um Ersatztexte erneut zu verwenden. **Aktualisieren** speichert markierte Regeln, entfernt abgewählte und behält Regeln, die in dieser Sitzung nicht vorkommen.

[![OCR-Profil](de-DE-Profil-OCR.png)](de-DE-Profil-OCR.png)

_OCR-Profil · Bild vergrößern_

### Als Standard

Öffnen Sie **OCR-Profile und Regeln**, wählen Sie das Profil und klicken Sie auf **Als Standard**. Mit **Standard aufheben** beenden Sie die automatische Auswahl, ohne das Profil zu löschen.

[![Als Standard](de-DE-Profil-defaut.png)](de-DE-Profil-defaut.png)

_Als Standard · Bild vergrößern_

### Standardprofil

Das Standardprofil gilt, wenn keine genauere Zuordnung greift. Prüfen Sie die Auswahl. Ist das Profil nicht verfügbar, wählen Sie ein anderes oder fahren Sie ohne Profil fort.

[![Standardprofil](de-DE-OCR-defaut.png)](de-DE-OCR-defaut.png)

_Standardprofil · Bild vergrößern_

### OCR-Profile und Regeln

Sie können Profile ohne laufende Aufnahme verwalten. Speichern oder verwerfen Sie offene Regeländerungen vor dem Profilwechsel. **Profil löschen** löscht das lokale Profil nach Bestätigung.

[![OCR-Profile und Regeln](de-DE-Gestion-profils.png)](de-DE-Gestion-profils.png)

_OCR-Profile und Regeln · Bild vergrößern_

### Umbenennen

Wählen Sie einen freien Namen. Regeln, die Festlegung als Standard und die manuelle Profilwahl je Aufnahme bleiben erhalten.

[![Umbenennen](de-DE-Renommage-profil.png)](de-DE-Renommage-profil.png)

_Umbenennen · Bild vergrößern_

### Duplizieren

Die Kopie enthält die Regeln und ist unabhängig. Beim Kopieren des Standardprofils bleibt das Original als Standard ausgewählt.

[![Duplizieren](de-DE-Duplication-profil.png)](de-DE-Duplication-profil.png)

_Duplizieren · Bild vergrößern_

### Regeln filtern

Filtern Sie nach Typ oder Ersatz. Mit **Exakte Quelle** finden Sie einen vollständigen Wert auch dann, wenn nur sein Hashwert gespeichert ist. Zeigen Sie eigene Suchbegriffe nur in geschützter Umgebung an.

[![Regeln filtern](de-DE-Regles-OCR.png)](de-DE-Regles-OCR.png)

_Regeln filtern · Bild vergrößern_

### Hinzufügen

Geben Sie Quelle und Ersatztext ein oder wählen Sie **Deckende Maske**. Für freien Text nutzen Sie **Wörtliche Suche erzwingen**. Bestätigen Sie und klicken Sie auf **Profil speichern**. Empfänger des Profils können wörtliche Suchbegriffe lesen.

[![Hinzufügen](de-DE-Regle-ajout.png)](de-DE-Regle-ajout.png)

_Hinzufügen · Bild vergrößern_

<a name="links"></a>

## Websites, Apps und Aufnahmen

### Zuordnungen

Wählen Sie **Website** oder **App**. Geben Sie den genauen Host wie portal.example.org oder die Programmdatei wie mstsc.exe ein. Wählen Sie ein Profil und klicken Sie auf **Zuordnen**.

[![Zuordnungen](de-DE-Associations-OCR.png)](de-DE-Associations-OCR.png)

_Zuordnungen · Bild vergrößern_

### Automatisches Profil

Die genaue Website hat Vorrang vor der App. Danach gilt das Standardprofil, sonst kein Profil. Feste Bildschirmbereiche erkennen weder Website noch App.

[![Automatisches Profil](de-DE-OCR-associe.png)](de-DE-OCR-associe.png)

_Automatisches Profil · Bild vergrößern_

### Automatisch • pro Aufnahme

Vergleichen Sie bei mehreren Websites Profil und Aufnahmenummern jeder Zeile. Derselbe Wert kann je nach Profil verschiedene Ersatztexte haben.

[![Automatisch • pro Aufnahme](de-DE-OCR-multisite.png)](de-DE-OCR-multisite.png)

_Automatisch • pro Aufnahme · Bild vergrößern_

### Profile je Aufnahme

Wählen Sie eine oder mehrere Zeilen. Weisen Sie ein Profil oder **(Kein Profil)** zu oder wählen Sie **Automatik wiederherstellen**. Bestätigen Sie, bereiten Sie Ersetzungen vor und speichern Sie die sortierte Sitzung. Andere Zuordnungen bleiben unverändert.

[![Profile je Aufnahme](de-DE-OCR-choix.png)](de-DE-OCR-choix.png)

_Profile je Aufnahme · Bild vergrößern_

<a name="share"></a>

## Geschützte Profile teilen

### Profil exportieren

Öffnen Sie **OCR-Profil teilen**. Wählen Sie Profil und Zieldatei .cgocrx. Bestätigen Sie ein eigenes Passwort mit mindestens 15 Zeichen. Klicken Sie auf **Exportieren**. Übermitteln Sie Datei und Passwort getrennt. Aufnahmen sind nicht enthalten.

[![Profil exportieren](de-DE-Partage-export.png)](de-DE-Partage-export.png)

_Profil exportieren · Bild vergrößern_

### Profil importieren

Öffnen Sie nur vertrauenswürdige Dateien. Wählen Sie einen freien lokalen Namen und geben Sie das erhaltene Passwort ein. Vorhandene Profile bleiben erhalten.

[![Profil importieren](de-DE-Partage-import.png)](de-DE-Partage-import.png)

_Profil importieren · Bild vergrößern_

### Zusammenführen

Wählen Sie das Basisprofil und ein zweites lokales Profil oder eine geschützte Datei. Klicken Sie auf **Vergleichen**. Beide Originale bleiben erhalten.

[![Zusammenführen](de-DE-Fusion-source.png)](de-DE-Fusion-source.png)

_Zusammenführen · Bild vergrößern_

### Nur Konflikte

Prüfen Sie die Unterschiede. Wählen Sie den lokalen oder importierten Wert, eigenen Text oder eine Maske. Prüfen Sie orange markierte Wiederholungen, lösen Sie alle Konflikte und wählen Sie **Neues Profil erstellen**.

[![Nur Konflikte](de-DE-Fusion-OCR.png)](de-DE-Fusion-OCR.png)

_Nur Konflikte · Bild vergrößern_

<a name="files"></a>

## Speichern und prüfen

### Sortierte Kopie erstellen

Mit dieser Option bleibt die ursprüngliche Sitzung erhalten. Bei zusätzlichen Dateien ist eine Kopie erforderlich. Bilder, Markierungen und Einträge in Etapes.csv erhalten neue Nummern.

### Sortieren

Diese Option ersetzt die Sitzung nach einer vollständigen Sicherung in einem benachbarten Ordner. Prüfen Sie die Anzahl der betroffenen Aufnahmen vor der Bestätigung.

> Maskierte und ersetzte Pixel werden in den ausgegebenen PNGs unter Originaux und Annotes dauerhaft überschrieben. Original und Sicherung können sensible Daten enthalten. Prüfen Sie jedes Bild und geben Sie nur die erforderlichen Dateien weiter.

<a name="cli"></a>

## Befehlszeile und Hilfe

Öffnen Sie cmd.exe im entpackten Ordner und führen Sie die Befehle nacheinander aus. Verwenden Sie nur eine Option pro Aufruf. Ohne Option öffnet sich das Hauptfenster.

`start "" /b /wait ".\ClickBadge.exe" -check`

`echo %ERRORLEVEL%`

| Option | Aktion |
| --- | --- |
| -check | Lokale Voraussetzungen ohne Aufnahme prüfen. |
| -version | Version anzeigen. |
| -help | Diese Hilfe anzeigen. |

| Rückgabecode | Ergebnis |
| --- | --- |
| 0 | Erfolg |
| 1 | Warnung |
| 2 | Voraussetzung fehlt |
| 3 | Ungültiger Befehl oder Diagnosefehler |

Die Diagnose prüft 11 lokale Voraussetzungen, darunter die ausgewählte OCR-Sprache. Beenden Sie bei belegten Kürzeln die Sitzung oder ändern Sie die Belegung. Fehlen Bilder in der Anleitung, entpacken Sie die ZIP-Datei vollständig.

Bei schwarzer Vorschau das Fenster wiederherstellen und Grafiktreiber sowie Berechtigungen prüfen. Beachten Sie Aufnahmesperren. Fehlt OCR, installieren Sie die Zeichenerkennung in den Windows-Sprachoptionen oder markieren Sie Bereiche manuell.

### GPLv3-Lizenz

Öffnen Sie unter **Einstellungen** → **Info** die **GPLv3-Lizenz** zum Offline-Lesen. Verwenden Sie für Fehlermeldungen Beispieldaten und für Sicherheitslücken den privaten Meldeweg auf GitHub.

[![GPLv3-Lizenz](de-DE-Licence.png)](de-DE-Licence.png)

_GPLv3-Lizenz · Bild vergrößern_

---

ClickBadge 1.51.0 · © 2026 lambda-it-mu · Windows 11 x64
