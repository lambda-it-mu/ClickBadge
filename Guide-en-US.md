# <img src="ClickBadge.svg" width="48" height="48" align="middle" alt=""> ClickBadge — User guide

WINDOWS 64-BIT / VERSION 1.51.0

Capture a procedure, mark the clicks and remove sensitive information before sharing the screenshots.

Extract the archive and open Essai-en-US.html to practice. Open [Guide-en-US.html](Guide-en-US.html) for the illustrated offline guide.

[Français](Guide.md) · [Español (España)](Guide-es-ES.md) · [Deutsch (Deutschland)](Guide-de-DE.md) · [Português (Portugal)](Guide-pt-PT.md) · [First capture](#first) · [Capture modes](#sources) · [Language and settings](#settings) · [Keyboard shortcuts](#keys) · [Sort and crop](#edit) · [Share text styles](#text-styles) · [Markers and colors](#markers) · [Share and undo style imports](#styles) · [Manual masking and replacement](#mask) · [Local OCR](#ocr) · [OCR profiles and rules](#profiles) · [Sites and individual screenshots](#links) · [Protected profile exchange](#share) · [Save and verify](#files) · [Command line and troubleshooting](#cli)

<a name="first"></a>

## First capture

1. On Windows 11 x64 with .NET Framework 4.8 or later, extract the portable ZIP to a writable local folder. Keep the executable, HTML pages and images together.
2. Open the [local practice page](Essai-en-US.html) in a browser. Start `ClickBadge.exe`. If needed, use **Paramètres → Langue de l’application → English (United States)**.
3. Choose the browser window and **Entire window**. Select **Check preview**. Check the image edges and visible data. If it is blank, protected or incorrect, stop here.
4. Enable click capture and the follow-up option. Select **Start**, return to the browser and click **Show next step**. Wait two seconds and repeat.
5. Press <kbd>Alt + F</kbd>. Open **Edit screenshots…** to review the sequence. Use **Create sorted copy** to keep the practice session intact.

### Check the capture preview

The preview stays in memory. Click **Folder…** to select a local destination. **Open** shows the current folder. Each captured click creates a clean PNG and an annotated copy. A follow-up records the result about one second later.

[![Check the capture preview](en-US-Interface.png)](en-US-Interface.png)

_Check the capture preview. Open the image for a larger view._

> Use fictional data for practice. Pause before entering sensitive information. Resume only after the data disappears from view. Protect all original sessions, backups and exports. Review every image before sharing.

<a name="sources"></a>

## Capture modes

| Mode | What is included |
| --- | --- |
| Entire window | The selected foreground window, including its bars. Use this for ordinary desktop apps, Windows Settings, or a restored Citrix or Remote Desktop client window. Check session restrictions first. |
| Active tab only | The active page or content pane, without most surrounding controls. Supported targets include web browsers, Windows 11 File Explorer, Notepad++ and Windows Terminal. |
| Screen area | All visible pixels inside a fixed rectangle, including overlapping windows, menus and notifications. Content outside the rectangle is excluded. |

### Capture a fixed screen area

Choose **Screen area → Select area…**. Drag with the left mouse button and release. Esc cancels. Check the preview and start. ClickBadge minimizes. Shortcuts apply across apps. Keep the pointer inside the area for a marker. Select the rectangle again after changing the monitor layout.

[![Capture a fixed screen area](en-US-Zone-ecran.png)](en-US-Zone-ecran.png)

_Capture a fixed screen area. Open the image for a larger view._

For a tab, show one content pane and keep the desired tab active. File Explorer captures the file list only. Switching tabs can pause capture. Return to the original tab and resume. During resizing, wait for the framing to settle, then repeat any missed action. Restore a minimized window. If framing fails, stop and check the preview again.

Right-click to open a context menu. Leave it visible briefly, then left-click to choose an item. If the menu is drawn outside the captured window, use Screen area. For remote desktops the recognized application is the local client.

<a name="settings"></a>

## Language and settings

### Choose the display language

Open **Settings → App language** before starting or after stopping. Choose **Use Windows display language**, **Français**, **English (United States)**, **Español (España)**, **Deutsch (Deutschland)** or **Português (Portugal)**. The main window reopens in Settings and saves the choice for your Windows account. Check the preview again before recording.

[![Choose the display language](en-US-Parametres.png)](en-US-Parametres.png)

_Choose the display language. Open the image for a larger view._

### OCR language

**Settings → OCR language** · Choose an OCR language installed in Windows. For example, you can keep the interface in English and read screenshots in French. The setting is saved for your account and takes effect on the next scan without a restart.

**Automatic** prefers French, then English, then the first other available language. If your choice becomes unavailable, ClickBadge keeps your preference and warns you about the fallback. The detection window and `-check` show the language in use. Without an OCR engine, draw masks manually.

New accounts follow Windows. Regional variants of French, English, Spanish, German and Portuguese use fr-FR, en-US, es-ES, de-DE and pt-PT respectively. Other languages fall back to US English. Existing settings without a language choice keep French. Windows mode checks the display language at startup. System dialogs may use the Windows language. To switch back from French, open **Paramètres → Langue de l’application**.

> Changing the interface language leaves OCR language selection, profiles, searches, replacement text, file names and session formats unchanged. Switch guides using the link at the top of the page.

### Choose a theme

Select Windows to follow the Windows app theme, or select Light or Dark. The change is immediate and does not change Windows or your screenshots. Under Default actions for import conflicts, choose separate actions for marker styles and text annotation styles.

[![Choose a theme](en-US-Parametres-clairs.png)](en-US-Parametres-clairs.png)

_Choose a theme. Open the image for a larger view._

### Return to capture

Select **New capture** or press Esc to leave Settings. The preview shows the captured colors independently of the current app theme.

[![Return to capture](en-US-Interface-claire.png)](en-US-Interface-claire.png)

_Return to capture. Open the image for a larger view._

### Use a compact window

Narrow the window to collapse the sidebar into icons. Hover over the icons for their labels. The shortcut list hides when space is limited. The shortcuts still work.

[![Use a compact window](en-US-Interface-compacte.png)](en-US-Interface-compacte.png)

_Use a compact window. Open the image for a larger view._

### Use a large window

Widen the window to position recording controls alongside the preview. The main and secondary windows remember their sizes and positions across monitors. If a display disappears, windows are fitted to an available work area.

[![Use a large window](en-US-Interface-agrandie.png)](en-US-Interface-agrandie.png)

_Use a large window. Open the image for a larger view._

### Reset window placement

In **Settings → Windows**, select **Reset…** and confirm. Esc cancels. The main window centers on the primary display. Secondary windows reset when reopened. Language, theme, shortcuts, profiles and screenshots are retained.

[![Reset window placement](en-US-Reinitialisation.png)](en-US-Reinitialisation.png)

_Reset window placement. Open the image for a larger view._

<a name="keys"></a>

## Keyboard shortcuts

| Default | Action |
| --- | --- |
| <kbd>Alt + Q</kbd> | Capture the selected window, tab or screen area without a pointer marker. |
| <kbd>Alt + Z</kbd> | Capture the selected source and mark the current pointer position. |
| <kbd>Alt + D</kbd> | Pause before entering confidential data. Press again to resume. |
| <kbd>Alt + F</kbd> | Stop the session and keep saved images. |

### Customize shortcuts

In **Settings → Shortcuts…**, select an action, press Ctrl, Alt or Alt Gr with a letter A–Z, then save. Alt Gr is equivalent to Ctrl + Alt. Do not use Shift. Avoid duplicates and conflicts with shortcuts used by the target app. Esc cancels entry. Restore defaults to return to the table above.

[![Customize shortcuts](en-US-Raccourcis.png)](en-US-Raccourcis.png)

_Customize shortcuts. Open the image for a larger view._

Shortcuts work with automatic clicks on or off. Hover over a key or action for help. For a window or tab, keep the target in focus. If a shortcut is unavailable, use Pause or Stop in ClickBadge and change the conflicting shortcut before recording again.

<a name="edit"></a>

## Sort and crop

### Select the steps to keep

Choose **Edit screenshots…**, then a session folder containing `Etapes.csv`. Uncheck unwanted rows or press Delete. **Remove results** clears follow-ups. **Keep all** resets the selection. Compare Before and After. Use **Also number images without clicks** to include manual screenshots and results.

[![Select the steps to keep](en-US-Tri.png)](en-US-Tri.png)

_Select the steps to keep. Open the image for a larger view._

### Set the crop

Select a screenshot and choose **Crop…**. Drag the rectangle or set pixel margins. Drag an edge to resize it, or hold Shift to move it. Choose This screenshot or Entire session. Scale margins proportionally if image sizes vary.

[![Set the crop](en-US-Recadrage.png)](en-US-Recadrage.png)

_Set the crop. Open the image for a larger view._

### Check the cropped image

The click center must remain inside a crop of at least 120 × 64 pixels. Correct rows marked with an exclamation point or exclude them. Review the marker positions. Undo crops removes pending crops.

[![Check the cropped image](en-US-Apercu-recadrage.png)](en-US-Apercu-recadrage.png)

_Check the cropped image. Open the image for a larger view._

### Screenshot title

In Edit screenshots, select rows to keep with Ctrl or Shift and click Title…. Enter up to 200 characters and click Apply. Titles follow screenshots when sorted or cropped. Create a sorted copy saves the Titre column in Etapes.csv and Title metadata in both PNGs without drawing on the image. To share a copy without titles, select the removal option in Title…. It also removes PNG text, EXIF and time fields. Review visible content and other files separately. Sessions without titles use seven columns.

[![Screenshot title](en-US-Titre.png)](en-US-Titre.png)

_Screenshot title_

### Text annotations

In Edit screenshots, activate a row to keep and choose Text…. Enter a single line, set the font, size and colors, then drag the text. You can add a border, a transparent background and an arrow. Click the target or drag the arrow tip. Use Add for up to 32 annotations per screenshot. Select an annotation to edit or delete it. Apply and create a sorted copy. Only PNGs in Annotes display the text. Keep Annotations.txt with the session for editing. It contains the labels in plain text. Use a mask for sensitive data. If cropping cuts off the text or arrow tip, move them or enlarge the frame.

Open sessions with titles in ClickBadge 1.45 or later. To edit annotations, use version 1.46 or later with the same fonts. Sorting is blocked if the rendered image differs from the saved PNG, to preserve manual edits.

[![Text annotations](en-US-Texte.png)](en-US-Texte.png)

_Text annotations_

### Reuse a text annotation style

In Text…, select a label, adjust its appearance and click Save as…. Name the style, for example “Tip”, then click Create. In another session, select a label and choose “Tip” from the Style list. Check the fit and click Apply. The style includes the font, size, text and background colors, transparency, border and arrow setting. The label keeps its text and positions. Initial settings restores its original appearance. Use Manage to update, rename or delete a style. Changes take effect immediately and preserve saved sessions. Styles are stored locally in styles-textes.txt for your Windows account.

[![Reuse a text annotation style](en-US-Style-texte.png)](en-US-Style-texte.png)

_Reuse a text annotation style_

<a name="text-styles"></a>

### Export text styles

In “Text…”, choose “Manage → Export styles…”. Check the saved styles you want to share, review the preview, and click “Export…”. Choose a new `.cbtextstyles` file name. The file contains only the selected style names and formatting in plain text. Review the names before sharing. Captions, positions, screenshots, and OCR profiles stay on your computer.

[![Export text styles](en-US-Partage-texte.png)](en-US-Partage-texte.png)

_Export text styles_

### Import text styles

In ClickBadge 1.48.0 or later, choose “Text… → Manage → Import styles…” and open the `.cbtextstyles` file. Check the styles to import. Identical styles with the same name are skipped. If the formatting differs, compare previews and select “Create a copy” (default), “Keep”, or “Replace”. Use “All conflicts” to set a common action and adjust individual rows. Confirm to save the styles to your library immediately. To apply a style to a caption, select it in the “Style” list.

[![Import text styles](en-US-Import-texte.png)](en-US-Import-texte.png)

_Import text styles_

<a name="text-default"></a>

### Choose a default action for text styles

In “Settings → Default actions for import conflicts”, set “Text annotation styles” to “Create a copy”, “Keep”, or “Replace”. ClickBadge saves the choice immediately for your Windows account, independently of marker styles. It applies to same-name styles with different formatting. By default, ClickBadge suggests a numbered copy or keeps an identical copy if one already exists. You can adjust individual rows before confirming the import without changing your preference.

<a name="text-undo"></a>

### Undo one or more text style imports

Choose “Text… → Manage → Import history…”. Under “Imports to undo”, keep “Latest import” or choose several consecutive imports starting with the most recent one. The date and first style name identify the oldest import in the selection. Review the combined result, then confirm with a button such as “Undo 3 imports”. “Back” closes the preview without making changes. Replaced styles are restored and additions, including copies, are removed. Existing captions keep their formatting. The history keeps the last 20 imports that changed the library, even after a restart. Editing, renaming, or deleting a style removes dependent imports from the history. Other imports remain available.

[![Undo one or more text style imports](en-US-Annulation-texte.png)](en-US-Annulation-texte.png)

_Undo one or more text style imports_

<a name="markers"></a>

## Markers and colors

### Set the defaults

In **Settings → Annotations and masking…**, choose the circle, number background and number colors. Use automatic contrast or a fixed color. Choose thickness, badge size and the default opaque mask color. Enter colors as #RRGGBB or use the picker. Save for future captures.

[![Set the defaults](en-US-Annotations.png)](en-US-Annotations.png)

_Set the defaults. Open the image for a larger view._

### Select individual screenshots

Use Ctrl or Shift to select multiple rows in the editor. Selection and Keep are independent. Select **Markers…** and check the scope. Only retained screenshots are written.

[![Select individual screenshots](en-US-Reperes-selection.png)](en-US-Reperes-selection.png)

_Select individual screenshots. Open the image for a larger view._

### Adjust marker scope

Change the selected markers or the entire session. Applying to the session can replace per-image overrides. Use session style to remove an individual override. Check the preview before saving.

[![Adjust marker scope](en-US-Reperes.png)](en-US-Reperes.png)

_Adjust marker scope. Open the image for a larger view._

### Save a reusable marker style

Use **Save as…** to name the displayed settings. Choose the saved style in a later session. Use Manage to update, rename, delete, import or export. Existing sessions keep their own settings.

[![Save a reusable marker style](en-US-Style-repere.png)](en-US-Style-repere.png)

_Save a reusable marker style. Open the image for a larger view._

<a name="styles"></a>

## Share and undo style imports

### Export selected styles

Choose **Manage → Export styles…**. Check the styles and save a new `.cbstyles` file. Names and settings are in plain text. Review them before sharing. The file does not contain screenshots or OCR profiles.

[![Export selected styles](en-US-Styles-export.png)](en-US-Styles-export.png)

_Export selected styles. Open the image for a larger view._

### Review a style file

Choose **Import styles…** and open a trusted file. Review new and existing names. Identical styles with the same name are skipped. Uncheck any new styles you do not need.

[![Review a style file](en-US-Styles-import.png)](en-US-Styles-import.png)

_Review a style file. Open the image for a larger view._

### Resolve name conflicts

Choose Keep, Replace or Create a copy. Apply a choice to all conflicts, then adjust individual rows in the Action column. The initial suggestion comes from Settings. Check how many styles will be replaced before confirming.

[![Resolve name conflicts](en-US-Styles-conflits.png)](en-US-Styles-conflits.png)

_Resolve name conflicts. Open the image for a larger view._

### Undo recent imports

Open **Import history…**. Select how many consecutive recent imports to undo, starting with the latest. Review the affected styles, then confirm. Added styles are removed and replaced ones restored. Up to 20 imports are retained. Later edits can invalidate undo history. Saved sessions are unaffected.

[![Undo recent imports](en-US-Styles-annulation.png)](en-US-Styles-annulation.png)

_Undo recent imports. Open the image for a larger view._

<a name="mask"></a>

## Manual masking and replacement

### Draw an opaque mask

Select a screenshot and choose **Mask or replace…**. Draw around private data with a margin. Leave the replacement text blank. Choose a color, enter a hex value or sample the original with the eyedropper. Right-click a rectangle to remove it. Ctrl+Z undoes a gesture.

[![Draw an opaque mask](en-US-Masquage.png)](en-US-Masquage.png)

_Draw an opaque mask. Open the image for a larger view._

### Check repeated masks

Apply manual areas to this screenshot or the entire session. Positions scale with image size. Review every screenshot after scrolling or moving a window. Session color also affects pending opaque OCR masks.

[![Check repeated masks](en-US-Apercu-masquage.png)](en-US-Apercu-masquage.png)

_Check repeated masks. Open the image for a larger view._

### Substitute fictional data

Select a rectangle, enter replacement text or choose an example, then pick a background. The text scales to fit. You can combine opaque masks and different replacements on one image.

[![Substitute fictional data](en-US-Remplacement.png)](en-US-Remplacement.png)

_Substitute fictional data. Open the image for a larger view._

### Review replacement text

Check that the original characters are fully covered, the new text is readable and nothing sensitive remains near the edges. Correct individual images before creating the final copy.

[![Review replacement text](en-US-Apercu-remplacement.png)](en-US-Apercu-remplacement.png)

_Review replacement text. Open the image for a larger view._

<a name="ocr"></a>

## Local OCR

### Detect moving data

Choose **OCR detection…**. Windows reads the session locally. Review email addresses, IPv4 addresses, identifiers, possible codes and French telephone numbers. Enter additional terms separated by semicolons and click Search. Detected values are hidden until you choose to show them.

[![Detect moving data](en-US-OCR.png)](en-US-OCR.png)

_Detect moving data. Open the image for a larger view._

**Match case** distinguishes uppercase and lowercase. **Whole words only** excludes matches embedded in longer words. Both are off by default for additional searches. Run Search again after changing either option. They do not change automatic detectors.

### Prepare replacements

Review each value and count. Repeated matches share a suggestion within a profile. Edit the text, clear it for an opaque mask or uncheck the row to skip it. Select **Prepare replacements**. Review the editor preview. Running OCR again can replace pending OCR corrections while preserving manual areas.

[![Prepare replacements](en-US-Apercu-OCR.png)](en-US-Apercu-OCR.png)

_Prepare replacements. Open the image for a larger view._

> OCR can miss or misread information. Automatic phone number detection targets French formats regardless of display language. Use additional searches or manual rectangles when needed.

<a name="profiles"></a>

## OCR profiles and rules

### OCR language by profile

Open **OCR profiles and rules…** and select a profile. Choose an **OCR language** installed in Windows and click **Save profile**. Choose **General setting** to follow the app preference, as profiles without an assigned language do.

ClickBadge selects the profile for each screenshot before reading its text. For example, one profile can use French and another British English in the same session. Switching profiles only rescans screenshots whose recognition language changes. Screenshots without a profile use the general setting.

[![OCR language by profile](en-US-Langue-profil.png)](en-US-Langue-profil.png)

_OCR language by profile_

If the language is unavailable, ClickBadge warns you and uses the general setting without changing the profile. Renaming, copying and encrypted sharing preserve the language. Merging keeps the starting profile’s choice. Use ClickBadge 1.44.0 or later to open profiles with an explicit language.

### Create a profile after analysis

Select **New profile…**. Give it a non-sensitive name and save the checked rules. Your Windows account protects the local profile. Its name remains visible.

[![Create a profile after analysis](en-US-Profil-creation.png)](en-US-Profil-creation.png)

_Create a profile after analysis. Open the image for a larger view._

### Reuse an existing profile

Select an OCR profile to reuse its replacements. Changing profiles recalculates suggestions and can discard unsaved table edits. Update saves checked rules, removes unchecked ones and retains rules absent from the current session.

[![Reuse an existing profile](en-US-Profil-OCR.png)](en-US-Profil-OCR.png)

_Reuse an existing profile. Open the image for a larger view._

### Set a default profile

Open **OCR profiles and rules…** and select a profile. Choose **Set as default**. Clear default to stop automatic selection without deleting the profile. A temporary selection in an analysis leaves the default unchanged.

[![Set a default profile](en-US-Profil-defaut.png)](en-US-Profil-defaut.png)

_Set a default profile. Open the image for a larger view._

### Check the profile before replacing text

In OCR detection, check the selected profile and review the proposed values. If a profile is unavailable, choose another profile or review the suggestions without one.

[![Default profile in OCR detection](en-US-OCR-defaut.png)](en-US-OCR-defaut.png)

_The default profile applies when no more specific choice matches._

### Manage profiles between sessions

Save or undo pending changes before managing a profile. Deleting a profile requires confirmation and removes its automatic associations. Existing PNG files are unchanged.

[![Manage profiles between sessions](en-US-Gestion-profils.png)](en-US-Gestion-profils.png)

_Manage profiles between sessions. Open the image for a larger view._

### Rename a profile

Choose Rename and enter an unused name. The default selection, automatic links and per-screenshot choices follow the renamed profile. A deleted profile cannot be restored by creating another with the same name.

[![Rename a profile](en-US-Renommage-profil.png)](en-US-Renommage-profil.png)

_Rename a profile. Open the image for a larger view._

### Duplicate a profile

Choose Duplicate and give the copy a distinct name. The copy has independent rules. The original keeps its associations and default status.

[![Duplicate a profile](en-US-Duplication-profil.png)](en-US-Duplication-profil.png)

_Duplicate a profile. Open the image for a larger view._

### Find a rule

Filter by type or replacement. Use Exact source for a known full value stored as a hash. Show custom searches only when safe. Add, edit or remove rules, undo mistakes, then save the profile.

[![Find a rule](en-US-Regles-OCR.png)](en-US-Regles-OCR.png)

_Find a rule. Open the image for a larger view._

### Add a rule

Enter a source and replacement or choose Opaque mask. Literal search stores the text in the encrypted profile and supports case and word options. Avoid actual secrets in replacement text. Duplicate or conflicting sources require correction.

[![Add a rule](en-US-Regle-ajout.png)](en-US-Regle-ajout.png)

_Add a rule. Open the image for a larger view._

<a name="links"></a>

## Sites and individual screenshots

### Link a site or application

Open **Associations…**. Enter an exact host such as `portal.example.org` or an executable such as `msedge.exe`. Choose a profile and link it. Site paths, parameters and ports do not form part of the match. Unlinking preserves the profile.

[![Link a site or application](en-US-Associations-OCR.png)](en-US-Associations-OCR.png)

_Link a site or application. Open the image for a larger view._

### Check automatic selection

An exact site match takes precedence over the application, then the default profile, then no profile. Check the displayed source if the browser address is unavailable. For Citrix and RDP only the local client can be identified.

[![Check automatic selection](en-US-OCR-associe.png)](en-US-OCR-associe.png)

_Check automatic selection. Open the image for a larger view._

### Review a session with multiple sites

Automatic selection evaluates each screenshot separately. The same source value can have different replacements in different profiles. Check rows flagged for review before preparing the output.

[![Review a session with multiple sites](en-US-OCR-multisite.png)](en-US-OCR-multisite.png)

_Review a session with multiple sites. Open the image for a larger view._

### Override one or more screenshots

Choose **Profiles by screenshot…**. Select rows with Ctrl or Shift, or all with Ctrl+A. Apply a profile, no profile or the automatic choice. Confirm, prepare replacements and save the sorted session. These choices do not change global associations.

[![Override one or more screenshots](en-US-OCR-choix.png)](en-US-OCR-choix.png)

_Override one or more screenshots. Open the image for a larger view._

<a name="share"></a>

## Protected profile exchange

### Export a protected profile

Choose **Share an OCR profile… → Export a profile**. Pick a profile and save a new `.cgocrx` file with a unique passphrase of at least 15 characters. Confirm the passphrase. Deliver it separately. The app does not send anything.

[![Export a protected profile](en-US-Partage-export.png)](en-US-Partage-export.png)

_Export a protected profile. Open the image for a larger view._

### Import into your Windows account

Choose a trusted file, a new local name and the password. Existing profiles are protected against overwriting. If import fails, check the file, password and name. Shared literal searches can expose the original terms to recipients.

[![Import into your Windows account](en-US-Partage-import.png)](en-US-Partage-import.png)

_Import into your Windows account. Open the image for a larger view._

### Choose two profiles

Select Merge. Choose the base profile and a second local profile or a protected file. Enter the password if needed and select Compare. Both original profiles are kept.

[![Choose two profiles](en-US-Fusion-source.png)](en-US-Fusion-source.png)

_Choose two profiles. Open the image for a larger view._

### Resolve OCR conflicts

Identical rules are deduplicated. For conflicting values, keep a local or incoming suggestion, enter another replacement or use an opaque mask. Review repeated replacements highlighted in orange. Choose an unused name and create the merged profile. Older rules may need another OCR analysis to detect conflicts.

[![Resolve OCR conflicts](en-US-Fusion-OCR.png)](en-US-Fusion-OCR.png)

_Resolve OCR conflicts. Open the image for a larger view._

<a name="files"></a>

## Save and verify

**Create sorted copy** leaves the original intact. **Apply sorting** replaces the session after making a backup in a neighboring folder. Extra files can restrict editing to a copy. Sorting renumbers the images, markers and CSV and adjusts click coordinates after cropping.

| File or folder | Contents |
| --- | --- |
| Originaux | Images without markers. Cropping and permanent replacements also affect these output files. |
| Annotes | Annotated PNG images with numbered markers. |
| Etapes.csv | Chronological actions, timestamps, coordinates and dimensions. French column names and action identifiers stay stable across languages. |
| Reperes.txt | Marker settings where applicable. |
| Source.cgsrc and Profils.cgsel | Local source and profile selection information, when available. Keep session metadata with its session. |

> Original sessions and backups can contain unmasked data. Share only the reviewed output you need. Check the CSV, file names and both image folders. Keep private profiles and backups separate.

<a name="cli"></a>

## Command line and troubleshooting

In the extracted folder, open Command Prompt. Run `start "" /b /wait ".\ClickBadge.exe" -check`. On the next line, use `echo %ERRORLEVEL%`. Use one switch at a time. With no arguments ClickBadge opens the main window.

| Switch | Use |
| --- | --- |
| -check | Check 11 local requirements without taking a screenshot or changing preferences. The OCR language check reports the engine in use and warns if the selected language is unavailable. |
| -help | Show command-line help in your selected language. |
| -version | Print the version number. |

| Exit code | Meaning |
| --- | --- |
| 0 | Success. |
| 1 | Warning. Review optional features such as OCR, shortcuts and the local guide. |
| 2 | A required component is unavailable. Check Windows 11 x64, .NET Framework and graphics capture support. |
| 3 | Invalid arguments or diagnostic error. Use one switch and try again. |

- If a shortcut conflicts with the target, assign another one before starting. Watch the foreground window and leave time between clicks.
- For black or incomplete previews, restore the window, check the graphics driver and respect application capture restrictions.
- For unavailable OCR, install a Windows OCR language or draw manual areas. For inaccessible profiles, check the Windows account and local folder permissions.
- Open the complete ZIP contents from a writable local drive. Missing guide images usually mean the archive was only partly extracted.

### View the license

Open **Settings → About → GPL v3 license**. The full GNU GPL version 3 text is embedded and available offline. Report bugs using fictional data and use the private security reporting channel for vulnerabilities.

[![View the license](en-US-Licence.png)](en-US-Licence.png)

_View the license. Open the image for a larger view._

---

ClickBadge 1.51.0 · © 2026 lambda-it-mu · Windows 11 x64 · Local processing
