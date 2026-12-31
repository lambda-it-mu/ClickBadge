# <img src="ClickBadge.svg" width="48" height="48" align="middle" alt=""> ClickBadge

[Français](README.md) · [Español (España)](README-es-ES.md) · [Deutsch (Deutschland)](README-de-DE.md) · [Português (Portugal)](README-pt-PT.md) · [Illustrated user guide](Guide-en-US.md) · [Windows x64 releases](https://github.com/lambda-it-mu/ClickBadge/releases/latest) · [Release history](CHANGELOG.md)

ClickBadge records steps on Windows 11 x64. Capture a window, an active tab or a fixed screen area. Sort the screenshots, crop them, mark clicks and remove sensitive information before sharing a procedure.

## Get started

1. Extract the complete ZIP to a writable local folder. Keep the executable, HTML files and images together. ClickBadge uses .NET Framework 4.8 or later and Windows graphics capture.
2. Open the [practice page](Essai-en-US.html) in a browser. Run `ClickBadge.exe`, select the browser window, choose **Entire window** and check the preview.
3. Start recording. Use the shortcuts or the automatic left- and right-click option. Pause before entering sensitive information and resume only once it is out of view.
4. Stop the session and choose **Edit screenshots…**. Check the original and annotated PNGs and the chronological CSV. Review each screenshot in a separate sorted copy before sharing.

[![ClickBadge main window](en-US-Interface.png)](Guide-en-US.md)

See the [offline user guide](Guide-en-US.html) for capture modes, cropping, marker styles, OCR rules, profile exchange and troubleshooting. A screen area records everything visible inside its rectangle, including other windows and notifications. Protected applications and remote sessions may prevent capture.

## Text annotations

In Edit screenshots, activate a row to keep and choose Text…. Enter a single line, set the font, size and colors, then drag the text. You can add a border, a transparent background and an arrow. Click the target or drag the arrow tip. Use Add for up to 32 annotations per screenshot. Select an annotation to edit or delete it. Apply and create a sorted copy. Only PNGs in Annotes display the text. Keep Annotations.txt with the session for editing. It contains the labels in plain text. Use a mask for sensitive data. If cropping cuts off the text or arrow tip, move them or enlarge the frame.

Open sessions with titles in ClickBadge 1.45 or later. To edit annotations, use version 1.46 or later with the same fonts. Sorting is blocked if the rendered image differs from the saved PNG, to preserve manual edits.

### Reuse a text annotation style

In Text…, select a label, adjust its appearance and click Save as…. Name the style, for example “Tip”, then click Create. In another session, select a label and choose “Tip” from the Style list. Check the fit and click Apply. The style includes the font, size, text and background colors, transparency, border and arrow setting. The label keeps its text and positions. Initial settings restores its original appearance. Use Manage to update, rename or delete a style. Changes take effect immediately and preserve saved sessions. Styles are stored locally in styles-textes.txt for your Windows account.

### Export text styles

In “Text…”, choose “Manage → Export styles…”. Check the saved styles you want to share, review the preview, and click “Export…”. Choose a new `.cbtextstyles` file name. The file contains only the selected style names and formatting in plain text. Review the names before sharing. Captions, positions, screenshots, and OCR profiles stay on your computer. [Share text styles](Guide-en-US.md#text-styles)

### Import text styles

In ClickBadge 1.48.0 or later, choose “Text… → Manage → Import styles…” and open the `.cbtextstyles` file. Check the styles to import. Identical styles with the same name are skipped. If the formatting differs, compare previews and select “Create a copy” (default), “Keep”, or “Replace”. Use “All conflicts” to set a common action and adjust individual rows. Confirm to save the styles to your library immediately. To apply a style to a caption, select it in the “Style” list.

### Choose a default action for text styles

In “Settings → Default actions for import conflicts”, set “Text annotation styles” to “Create a copy”, “Keep”, or “Replace”. ClickBadge saves the choice immediately for your Windows account, independently of marker styles. It applies to same-name styles with different formatting. By default, ClickBadge suggests a numbered copy or keeps an identical copy if one already exists. You can adjust individual rows before confirming the import without changing your preference.

### Undo one or more text style imports

Choose “Text… → Manage → Import history…”. Under “Imports to undo”, keep “Latest import” or choose several consecutive imports starting with the most recent one. The date and first style name identify the oldest import in the selection. Review the combined result, then confirm with a button such as “Undo 3 imports”. “Back” closes the preview without making changes. Replaced styles are restored and additions, including copies, are removed. Existing captions keep their formatting. The history keeps the last 20 imports that changed the library, even after a restart. Editing, renaming, or deleting a style removes dependent imports from the history. Other imports remain available.

## Screenshot title

In Edit screenshots, select rows to keep with Ctrl or Shift and click Title…. Enter up to 200 characters and click Apply. Titles follow screenshots when sorted or cropped. Create a sorted copy saves the Titre column in Etapes.csv and Title metadata in both PNGs without drawing on the image. To share a copy without titles, select the removal option in Title…. It also removes PNG text, EXIF and time fields. Review visible content and other files separately. Sessions without titles use seven columns.

## Display language

Open **Settings → App language** or **Paramètres → Langue de l’application**. Choose **Use Windows display language**, **Français**, **English (United States)**, **Español (España)**, **Deutsch (Deutschland)** or **Português (Portugal)**. Stop recording first. The main window reopens automatically. Check the preview again before recording.

Windows mode maps French, English, Spanish, German and Portuguese variants to fr-FR, en-US, es-ES, de-DE and pt-PT respectively. Other languages use US English. ClickBadge follows Windows on a fresh setup. A populated settings folder without a language preference starts in French. The preference is saved per Windows account in `language.txt`. Windows dialogs may use the system language.

[Language.cs](src/Language.cs) resolves the preference. French source strings passed to `I18n.T` are keys in the embedded [English](src/English.cs), [Spanish](src/Spanish.cs), [German](src/German.cs) and [Portuguese](src/Portuguese.cs) dictionaries. Stored identifiers, filenames, keyboard shortcuts and OCR recognition are independent of the display language.

## OCR language

**Settings → OCR language** · Choose an OCR language installed in Windows. For example, you can keep the interface in English and read screenshots in French. The setting is saved for your account and takes effect on the next scan without a restart. (`ocr-language.txt`)

**Automatic** prefers French, then English, then the first other available language. If your choice becomes unavailable, ClickBadge keeps your preference and warns you about the fallback. The detection window and `-check` show the language in use. Without an OCR engine, draw masks manually.

### OCR language by profile

Open **OCR profiles and rules…** and select a profile. Choose an **OCR language** installed in Windows and click **Save profile**. Choose **General setting** to follow the app preference, as profiles without an assigned language do.

ClickBadge selects the profile for each screenshot before reading its text. For example, one profile can use French and another British English in the same session. Switching profiles only rescans screenshots whose recognition language changes. Screenshots without a profile use the general setting.

If the language is unavailable, ClickBadge warns you and uses the general setting without changing the profile. Renaming, copying and encrypted sharing preserve the language. Merging keeps the starting profile’s choice. Use ClickBadge 1.44.0 or later to open profiles with an explicit language.

## Default shortcuts

| Keys | Action |
| --- | --- |
| Alt + Q | Capture the selected window, tab or area. |
| Alt + Z | Capture it with a marker at the pointer. |
| Alt + D | Pause or resume capture. |
| Alt + F | Stop recording. |

Use **Settings → Shortcuts…** to assign Ctrl, Alt or Alt Gr with a letter. Check for conflicts with the target application.

## Local data and OCR

Settings and profiles are stored in `%LOCALAPPDATA%\ClickBadge`. If only `%LOCALAPPDATA%\CaptureGuide` exists, ClickBadge uses that folder. Session folders contain `Originaux`, `Annotes` and `Etapes.csv`. Preserve these names when moving a session.

Check the suggested replacements, especially when text moves or is hard to read. A screenshot-specific profile overrides automatic selection by website, application or default profile.

Protect the originals and backups. They may retain unmasked data. Local profiles use Windows account protection. A password-protected export can include sensitive search terms. Send its password separately. Marker style files and import history are separate from OCR profiles.

The [dependency inventory](lambda-it-mu_Dependances_ClickBadge_v1.51.0.json) lists direct references, native imports and local resources. The application, translations, practice pages and guides work offline.

## Command line

From cmd.exe, run `start "" /b /wait ".\ClickBadge.exe" -check`, then `echo %ERRORLEVEL%`. Use one switch at a time. `-check` reports local requirements, `-version` prints the version and `-help` shows usage. Exit codes are 0 for success, 1 for a warning, 2 for a missing requirement and 3 for invalid arguments or a diagnostic error.

## Build and verify

Close the local executable. Run these commands in PowerShell 7.2 or later from the project root on Windows 11 x64. The compiler uses the local .NET Framework tools and Windows metadata.

```powershell
.\src\Compiler.cmd
if ($LASTEXITCODE) { throw 'Application build failed' }
.\src\Compiler.cmd test
if ($LASTEXITCODE) { throw 'Test build failed' }
.\tests\Verifier-Dependances.ps1
.\tests\Verifier-Langues.ps1
```

Run `tests\SortTests.exe` from a new temporary working directory for each suite. Use no arguments for the French editing suite or `ocr` for OCR. Prefix the arguments with `en-US`, `es-ES`, `de-DE` or `pt-PT` to test a translation. The `language` suite exercises the language selector on an interactive desktop. Run `.\tools\Generer-Guide.ps1 -English` to generate the English Markdown guide from the English HTML file. Omit `-English` for French. Use `-Langue es-ES`, `-Langue de-DE` or `-Langue pt-PT` for the other guides.

## License and reporting

Copyright © 2026 lambda-it-mu. [GNU GPL version 3](LICENSE). Forks are welcome. The official repository accepts [bug reports](https://github.com/lambda-it-mu/ClickBadge/issues/new/choose) and does not accept external patches. Use fictional data in public issues. Report vulnerabilities through [private security reporting](https://github.com/lambda-it-mu/ClickBadge/security/advisories/new).
