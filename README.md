# <img src="ClickBadge.svg" width="48" height="48" align="middle" alt=""> ClickBadge

[English (United States)](README-en-US.md) · [Español (España)](README-es-ES.md) · [Deutsch (Deutschland)](README-de-DE.md) · [Português (Portugal)](README-pt-PT.md)

ClickBadge est un outil Windows x64 de capture de zones d’écran, d’onglets et de fenêtres, y compris les fenêtres Citrix et RDP. Il enregistre les images originales, des copies avec les clics entourés et numérotés et un fichier CSV chronologique. Les captures peuvent être triées, recadrées et masquées avant diffusion.

**Prérequis** — Windows 11 x64 et .NET Framework 4.8 ou compatible. La détection OCR nécessite une langue de reconnaissance installée dans Windows. Le traitement des fichiers locaux fonctionne hors ligne.

[Télécharger la version Windows x64](https://github.com/lambda-it-mu/ClickBadge/releases/latest) · [Guide utilisateur illustré](Guide.md) · [Historique des versions](CHANGELOG.md) · [Signaler un bug](CONTRIBUTING.md) · [Sécurité](SECURITY.md) · [Licence GPL v3](LICENSE) · [Ligne de commande](#ligne-de-commande) · [Raccourcis](#raccourcis-clavier) · [Profils OCR](#ocr-par-capture) · [Dépendances](#dépendances-et-fonctionnement-hors-ligne) · [Compilation et tests](#compilation-et-tests)

## Langue de l’application

Dans **Paramètres → Langue de l’application**, choisissez **Utiliser la langue de Windows**, **Français**, **English (United States)**, **Español (España)**, **Deutsch (Deutschland)** ou **Português (Portugal)**. La fenêtre principale se rouvre dans la langue choisie. Vérifiez à nouveau l’aperçu avant de démarrer. Pour changer de langue pendant une session, terminez d’abord la session.

Sans préférence enregistrée, un dossier de réglages déjà renseigné conserve le français. Une installation sans réglages suit Windows. Les variantes régionales du français, de l’anglais, de l’espagnol, de l’allemand et du portugais utilisent respectivement les éditions fr-FR, en-US, es-ES, de-DE et pt-PT. Pour les autres langues, l’interface utilise l’anglais américain.

Le fichier local `language.txt` mémorise le choix du compte Windows avec la valeur `Windows`, `fr-FR`, `en-US`, `es-ES`, `de-DE` ou `pt-PT`. Ce réglage s’applique aussi à l’aide en ligne de commande et au choix du guide contrôlé par `-check`. La reconnaissance OCR utilise les langues disponibles dans Windows, indépendamment de ce choix. Les sessions, profils, règles et styles gardent leurs noms et leur format.

[Language.cs](src/Language.cs) résout la langue au démarrage. Les textes français passés à `I18n.T` servent de clés aux dictionnaires intégrés [anglais](src/English.cs), [espagnol](src/Spanish.cs), [allemand](src/German.cs) et [portugais](src/Portuguese.cs). Conservez les espaces et les paramètres de format dans chaque traduction. Les valeurs enregistrées restent indépendantes des libellés affichés.

## Annotations textuelles

Dans « Modifier les captures », activez une ligne à garder puis choisissez « Texte… ». Saisissez une légende sur une ligne, ajustez la police, la taille et les couleurs, puis déplacez le texte à la souris. Vous pouvez choisir une bordure, un fond transparent et une flèche. Cliquez sur sa cible ou faites glisser sa pointe. « Ajouter » permet de placer jusqu’à 32 légendes par capture. Sélectionnez une légende pour la modifier ou la supprimer. Validez puis créez une copie triée. Seuls les PNG du dossier Annotes affichent le texte. Conservez Annotations.txt avec la session pour le modifier. Il contient les légendes en clair. Utilisez un masque pour les données sensibles. Si un recadrage coupe le texte ou la pointe, déplacez-les ou élargissez le cadre.

Pour rouvrir une session avec titres, utilisez ClickBadge 1.45 ou ultérieur. Pour modifier des légendes, utilisez au moins la version 1.46 et les mêmes polices. Si le rendu diffère du PNG enregistré, le tri est bloqué afin de préserver les retouches.

### Réutiliser un style d’annotation

Dans « Texte… », sélectionnez une légende, réglez son apparence et cliquez sur « Enregistrer sous… ». Donnez un nom au style, par exemple « Conseil », puis cliquez sur « Créer ». Dans une autre session, sélectionnez la légende à modifier et choisissez « Conseil » dans la liste « Style ». Vérifiez le cadrage et cliquez sur « Appliquer ». Le style reprend la police, la taille, les couleurs du texte et du fond, la transparence, la bordure et la présence de la flèche. Le texte et les positions restent propres à la légende. « Réglages à l’ouverture » restaure son apparence initiale. « Gérer » permet de mettre à jour, renommer ou supprimer un style. Ces opérations sont immédiates et préservent les sessions enregistrées. Les styles sont conservés dans le fichier local styles-textes.txt du compte Windows.

### Exporter des styles de texte

Dans « Texte… », ouvrez « Gérer → Exporter des styles… ». Cochez les styles enregistrés à partager, vérifiez l’aperçu puis cliquez sur « Exporter… ». Choisissez un nouveau nom de fichier `.cbtextstyles`. Ce fichier contient en clair uniquement les noms et la mise en forme des styles cochés. Vérifiez les noms avant de le transmettre. Les légendes, leurs positions, les captures et les profils OCR restent sur votre poste. [Partager des styles de texte](Guide.md#text-styles)

### Importer des styles de texte

Dans ClickBadge 1.48.0 ou version ultérieure, ouvrez « Texte… → Gérer → Importer des styles… » et choisissez le fichier `.cbtextstyles`. Cochez les styles à importer. Les styles identiques de même nom sont ignorés. Si le contenu diffère, comparez les aperçus et choisissez « Créer une copie » (choix initial), « Conserver » ou « Remplacer ». « Tous les conflits » permet un choix commun que vous pouvez ajuster ligne par ligne. Confirmez l’import pour enregistrer immédiatement les styles dans votre bibliothèque. Pour appliquer un style à une légende, sélectionnez-le dans la liste « Style ».

### Choisir l’action par défaut pour les styles de texte

Dans « Paramètres → Actions par défaut en cas de conflit à l’import », réglez « Styles d’annotations textuelles » sur « Créer une copie », « Conserver » ou « Remplacer ». Le choix est enregistré immédiatement pour votre compte Windows, indépendamment des repères. Il concerne les styles de même nom dont la mise en forme diffère. Par défaut, ClickBadge propose une copie numérotée ou conserve la copie identique déjà présente. Vous pouvez ajuster chaque ligne avant de confirmer l’import sans changer votre préférence. La préférence des textes est conservée dans `conflits-styles-textes.txt`. Si le fichier est absent ou invalide, le choix initial s’applique.

### Annuler un ou plusieurs imports de styles de texte

Ouvrez « Texte… → Gérer → Historique des imports… ». Dans « Imports à annuler », gardez « Dernier import » ou choisissez plusieurs imports successifs en partant du plus récent. La date et le premier nom de style indiquent le plus ancien import de la sélection. Vérifiez le résultat global puis confirmez, par exemple avec « Annuler 3 imports ». « Retour » ferme l’aperçu sans rien modifier. Les styles remplacés sont restaurés et les ajouts, copies comprises, sont supprimés. Les légendes existantes gardent leur apparence. L’historique conserve les 20 derniers imports ayant modifié la bibliothèque, même après redémarrage. Modifier, renommer ou supprimer un style retire de l’historique les imports qui en dépendent. Les autres restent disponibles.

Le fichier local `annulation-styles-textes.txt` contient en clair les dates des imports, les noms concernés et les réglages à restaurer. Il est conservé à côté de `styles-textes.txt`. Consultez le [guide illustré](Guide.md#text-undo).

## Titre de la capture

Dans « Modifier les captures », sélectionnez une ou plusieurs lignes à garder avec Ctrl ou Maj puis cliquez sur « Titre… ». Saisissez jusqu’à 200 caractères et cliquez sur « Appliquer ». Le titre accompagne la capture lors du tri et du recadrage. « Créer une copie triée » enregistre la colonne Titre dans Etapes.csv et la métadonnée Title dans les PNG des deux dossiers, sans écrire sur l’image. Pour partager une copie sans titres, cochez le retrait des métadonnées dans « Titre… ». Cette option retire aussi les champs texte, EXIF et date des PNG. Vérifiez séparément le contenu visible et les autres fichiers. Les sessions sans titre utilisent sept colonnes.

## Langue de reconnaissance OCR

**Paramètres → Langue de reconnaissance OCR** · Choisissez une langue parmi les moteurs OCR installés dans Windows. Vous pouvez, par exemple, conserver l’interface française et lire des captures en anglais britannique (en-GB). Le choix est enregistré pour votre compte et s’applique à la prochaine analyse, sans redémarrage. (`ocr-language.txt`)

Le mode **Automatique** privilégie le français, puis l’anglais, puis la première autre langue disponible. Si la langue choisie devient indisponible, ClickBadge conserve votre préférence et signale le repli. La fenêtre de détection et `-check` indiquent la langue utilisée. Sans moteur OCR, utilisez les zones manuelles.

### Langue de reconnaissance par profil

Dans **Profils et règles OCR…**, sélectionnez un profil. Choisissez une **Langue de reconnaissance OCR** installée dans Windows puis cliquez sur **Enregistrer le profil**. Sélectionnez **Réglage général** pour suivre les paramètres de l’application, comme le font les profils sans langue associée.

ClickBadge détermine le profil de chaque capture avant de lire son texte. Par exemple, un profil peut utiliser le français et un autre l’anglais britannique dans la même session. Un changement de profil relance la lecture des seules images dont la langue change. Sans profil, le réglage général s’applique.

Si la langue manque sur ce poste, ClickBadge signale le repli et utilise le réglage général sans modifier le profil. La langue suit les renommages, les copies et les échanges chiffrés. Une fusion conserve celle du profil de départ. Utilisez ClickBadge 1.44.0 ou une version ultérieure pour ouvrir un profil comportant une langue explicite.

## Consulter le guide

- **Sur GitHub**, ouvrez le [guide utilisateur](Guide.md). Le sommaire donne accès aux rubriques et chaque illustration peut être agrandie.
- **Hors ligne**, décompressez l’archive complète puis ouvrez [Guide.html](Guide.html) dans un navigateur. Conservez les images à côté du fichier. Ouvrez [Essai.html](Essai.html) pour vous exercer avec des données fictives.

## Données locales

ClickBadge utilise par défaut `%LOCALAPPDATA%\ClickBadge`. Si seul le dossier `%LOCALAPPDATA%\CaptureGuide` existe, ClickBadge utilise directement ce dossier pour les réglages, les dispositions des fenêtres et les profils OCR. Si les deux existent, le dossier `ClickBadge` est prioritaire. Les chemins indiqués dans ce guide correspondent au dossier par défaut.

## Démarrage rapide

- **Archive Windows** — Dans les fichiers de la version, choisissez le ZIP dont le nom contient `Windows-x64-Portable`. Les archives de code source ne contiennent pas l’exécutable. Décompressez l’archive dans un dossier local accessible en écriture et lancez `ClickBadge.exe`.
- **Dépôt source** — Depuis la racine du projet, exécutez les commandes suivantes dans PowerShell. Le [script de compilation](src/Compiler.cmd) utilise le compilateur .NET Framework 64 bits, les bibliothèques WPF et les métadonnées Windows du poste.

```powershell
.\src\Compiler.cmd
if ($LASTEXITCODE) { throw 'Échec de compilation de ClickBadge' }
.\ClickBadge.exe
```

1. Ouvrez `Essai.html` dans un navigateur.
2. Dans ClickBadge, cliquez sur **Actualiser**, choisissez la fenêtre d’essai, puis **Fenêtre entière** ou **Onglet actif uniquement**. Pour un rectangle fixe, choisissez **Zone de l’écran** puis **Délimiter…**.
3. Vérifiez l’aperçu et cliquez sur **Démarrer**. Revenez dans la fenêtre cible et utilisez **Alt + Q** pour prendre une image ou **Alt + Z** pour marquer la position de la souris.
4. Appuyez sur **Alt + F** pour terminer la session. Dans **Modifier les captures…**, contrôlez les images et produisez une copie triée.

> **Confidentialité** — Les PNG, le CSV et les sauvegardes restent en clair. En mode zone, toute fenêtre ou notification visible dans le rectangle peut apparaître sur l’image. Vérifiez chaque capture avant diffusion, même après traitement OCR.

![Sélection de la source, aperçu et commandes de ClickBadge](Interface.png)

## Ligne de commande

Dans l’invite de commandes Windows (`cmd.exe`), placez-vous dans le dossier décompressé de ClickBadge. Exécutez les lignes séparément. La commande `start` avec `/b /wait` conserve la console et attend la fin de l’application graphique. Les guillemets vides représentent le titre de la fenêtre.

```bat
start "" /b /wait ".\ClickBadge.exe" -check
echo %ERRORLEVEL%
```

| Commutateur | Fonction |
| --- | --- |
| `-check` | Affiche la version, les 11 contrôles, les actions conseillées et le bilan. |
| `-version` | Affiche le nom et la version de ClickBadge. |
| `-help` | Affiche la syntaxe et les codes de retour. |

Utilisez un seul commutateur. Sans argument, ClickBadge ouvre la fenêtre principale. Les trois commandes fonctionnent hors ligne, sans interface graphique ni élévation de privilèges.

| Code | Signification |
| --- | --- |
| `0` | Tous les contrôles sont satisfaits, ou la version ou l’aide a été affichée. |
| `1` | Avertissement. Certaines fonctions peuvent être indisponibles. |
| `2` | Au moins un prérequis obligatoire manque. |
| `3` | Commande incorrecte, erreur interne du diagnostic ou échec de la sortie texte. |

Le code le plus élevé prévaut. Lisez `%ERRORLEVEL%` immédiatement après la commande. Pour conserver le résultat dans un fichier UTF-8 depuis un script `.cmd`, utilisez par exemple ces lignes.

```bat
ClickBadge.exe -check > diagnostic.txt
set "code=%ERRORLEVEL%"
exit /b %code%
```

**Prérequis obligatoires** — Windows 11 x64, architecture 64 bits du système et du processus, .NET Framework 4.8 ou supérieur, Windows Graphics Capture avec Direct3D 11.

**Fonctions complémentaires** — Moteur OCR Windows et langue de reconnaissance choisie, protection des données du compte (DPAPI), droits sur les dossiers des préférences et des captures par défaut, lecture du guide HTML de la langue choisie et disponibilité des raccourcis configurés. Le contrôle des raccourcis les réserve brièvement puis les libère. Une session en cours peut les occuper.

Le diagnostic ne prend aucune capture et ne modifie aucun réglage. Il vérifie les droits sur les dossiers sans écrire de fichier. Si un dossier manque, il vérifie le droit de le créer dans le dossier parent. Le contrôle ne garantit ni l’espace disponible ni la capture d’une fenêtre protégée. Si Windows ou .NET empêche le démarrage du binaire, ClickBadge ne peut pas produire son diagnostic ni ses codes de retour.

## Licence et participation

Copyright © 2026 lambda-it-mu. ClickBadge est un logiciel libre sous [GNU General Public License, version 3 uniquement](LICENSE) (`GPL-3.0-only`). Cette licence couvre le code et la documentation originale du projet. Les éléments tiers conservent leurs droits respectifs. Le logiciel est fourni sans garantie dans les limites prévues par la loi. Le texte complet est accessible dans **Paramètres → À propos → Licence GPL v3**.

Vous pouvez créer un fork, modifier et redistribuer le logiciel selon les conditions de la licence. Le dépôt officiel est maintenu par **lambda-it-mu**. Les [signalements de bugs](CONTRIBUTING.md) sont les bienvenus. Le projet n’accepte pas les contributions extérieures. Pour une vulnérabilité présumée, utilisez le [canal de signalement privé](SECURITY.md).

## Fichiers et sessions

Par défaut, l’application enregistre les nouvelles sessions dans `Captures` à côté de l’exécutable. Pour reprendre une session existante, choisir **Modifier les captures…** et sélectionner le dossier de la session contenant `Etapes.csv`.

Les profils OCR sont enregistrés séparément dans `%LOCALAPPDATA%\ClickBadge\ProfilsOCR` sous le compte Windows de l’utilisateur. Le guide décrit la gestion des règles, les associations aux applications et aux sites, le profil par défaut, l’export protégé par mot de passe, l’import et la fusion.

### Fenêtres, menus et onglets

**Explorateur de fichiers de Windows 11.** Le mode **Onglet actif uniquement** cadre la liste des fichiers du dossier affiché. Les autres onglets, les barres, le chemin et le volet de navigation restent hors champ. Les noms et les colonnes affichés restent visibles. Pour inclure les barres ou changer d’onglet sans pause, choisissez **Fenêtre entière**.

Dans [Target.cs](src/Target.cs), la sélection de l’onglet est contrôlée par UI Automation. Plusieurs panneaux peuvent être déclarés visibles simultanément. ClickBadge vérifie aussi le premier panneau ShellTabWindowClass dans l’ordre de superposition et limite le cadrage au contrôle DUIListView. Le code ne parcourt pas les éléments de la liste. Une vue spéciale ou une autre structure de contrôles peut empêcher la reconnaissance. Aucun basculement automatique en fenêtre entière n’est effectué.

**Redimensionnement.** En mode fenêtre ou onglet, attendez que la taille se stabilise et répétez la dernière action si nécessaire. Pour un onglet, [Recorder.cs](src/Recorder.cs) abandonne le tampon précédent puis redemande les limites à UI Automation en conservant l’identité de l’onglet initial. Les images gardent leurs dimensions réelles et les repères sont relatifs au nouveau cadre. Le passage à un autre onglet ou la perte de son identification peut suspendre la capture. Il n’y a pas de repli sur la fenêtre entière.

**Paramètres Windows.** La sélection d’une fenêtre ApplicationFrameHost ou SystemSettings active le mode fenêtre entière à la place du mode onglet. La capture utilise directement la surface de la fenêtre, sans ajout de menus externes. Le mode zone reste disponible.

**Zone de l’écran.** Dans [ScreenArea.cs](src/ScreenArea.cs), le sélecteur explicite définit le rectangle en pixels du bureau virtuel. La lecture par Graphics.CopyFromScreen est réservée à ce mode. L’aperçu est obligatoire. Tout élément affiché dans la zone peut être enregistré, notamment une notification, une autre fenêtre ou une partie de menu. La sélection est fixe, même si les fenêtres bougent. Les clics à l’extérieur sont ignorés et un changement de disposition des écrans impose de refaire la sélection. Les associations automatiques par site et application ne sont pas utilisées. Le profil par défaut et les choix manuels restent disponibles.

**Notepad++ et Windows Terminal.** Pour isoler le contenu de l’onglet sélectionné, gardez la barre d’onglets visible et une seule zone de contenu. Les contrôles Windows identifient l’onglet et les limites visibles de l’éditeur Scintilla ou du contrôle TermControl. Une sélection ambiguë ou plusieurs zones de contenu bloquent ce mode. La vérification utilise les identifiants d’accessibilité et, pour Notepad++, le libellé de l’onglet en mémoire. Aucun texte du document ou de la console n’est demandé au contrôle. Les pixels visibles restent inclus dans l’image. Un changement d’onglet détecté entraîne une pause. Dans Windows Terminal, vérifiez l’aperçu avec un seul volet et utilisez **Fenêtre entière** si le contenu ne peut pas être isolé.

**Menu contextuel.** [WindowMenus.cs](src/WindowMenus.cs) attend brièvement le menu après le clic droit. Les menus Windows classiques sont associés par leur propriétaire, leur processus et leur thread. L’Explorateur peut aussi afficher un menu WinUI dans une fenêtre secondaire dont le propriétaire est vérifié. Chaque surface reconnue est lue par Windows Graphics Capture, sans lecture des pixels du bureau. Le cadre s’étend si nécessaire sur un fond neutre. Les coordonnées du repère sont décalées en conséquence. Une capture avant ouverture reste possible lorsque le menu disparaît, est protégé ou n’est pas reconnu. Voir le [guide](Guide.md#menus).

### Raccourcis clavier

Survolez une combinaison de touches ou le libellé de la commande dans le volet latéral. L’infobulle explique son action sans qu’il soit nécessaire de cliquer ni de quitter la fenêtre capturée. Elle reprend la combinaison enregistrée, y compris après personnalisation ou retour aux valeurs par défaut. Si la liste est masquée, agrandissez la fenêtre de ClickBadge.

En mode fenêtre ou onglet, gardez la fenêtre à capturer au premier plan. En mode zone, les raccourcis sont globaux pendant la session. Les quatre raccourcis par défaut fonctionnent, que l’option **Capturer les clics gauche et droit** soit activée ou désactivée.

- **Alt + Q** pour capturer la zone (fenêtre, onglet ou rectangle à l’écran).
- **Alt + Z** pour capturer la zone (fenêtre, onglet ou rectangle à l’écran) en marquant l’emplacement de la souris.
- **Alt + D** pour suspendre les captures pendant une saisie confidentielle.
- **Alt + F** pour terminer la session.

**Alt + Q** produit une image sans repère. Pour **Alt + Z**, survolez l’élément à montrer sans cliquer. En mode **Onglet actif uniquement**, la capture se limite à la partie visible du contenu de l’onglet et le pointeur doit se trouver dans cette zone pour ajouter un repère.

Avant toute saisie confidentielle, vérifiez que ClickBadge affiche **En pause**. Lorsque les données confidentielles ne sont plus visibles, remettez la fenêtre à capturer au premier plan et appuyez de nouveau sur **Alt + D** pour reprendre les captures.

Dans **Paramètres → Raccourcis clavier…**, cliquez sur la combinaison à modifier et appuyez sur **Ctrl**, **Alt** ou **Alt Gr** avec une lettre de A à Z. Les raccourcis avec Maj sont refusés. **Échap** annule la saisie en cours. Cliquez sur **Enregistrer** pour valider l’ensemble. La commande **Rétablir les raccourcis par défaut** nécessite aussi une validation. Voir le [guide illustré](Guide.md#touches).

Les raccourcis enregistrés restent prioritaires. Pour utiliser les valeurs par défaut, choisissez **Rétablir les raccourcis par défaut** puis **Enregistrer**.

Les raccourcis prennent la priorité dans la fenêtre capturée au premier plan. Dans un navigateur, Alt + D et Alt + F peuvent alors remplacer l’accès à la barre d’adresse et au menu. La touche Alt Gr est représentée par Ctrl + Alt et peut servir à saisir certains caractères. Si le parcours nécessite ces commandes, personnalisez les raccourcis avant la session.

[Shortcuts.cs](src/Shortcuts.cs) vérifie les doublons et interroge Windows à la validation et au démarrage. Si Windows refuse une réservation, la commande concernée est indiquée. Cela ne détecte pas les commandes internes des applications. La disponibilité peut changer après ce contrôle. Pendant une session, le minuteur de capture actualise les réservations globales de Windows selon le premier plan. La transition peut prendre un court instant. La pause libère les deux commandes de prise de vue. L’arrêt libère les quatre commandes. En mode fenêtre ou onglet, la perte du premier plan les libère aussi. Les boutons de pause et d’arrêt restent disponibles dans ClickBadge.

Le fichier local `%LOCALAPPDATA%\ClickBadge\raccourcis.txt` contient uniquement quatre paires de caractères ASCII, chacune formée du modificateur (C, A ou G) puis de la lettre. Les valeurs par défaut donnent `AQAZADAF`. Un fichier absent, invalide ou contenant un doublon rétablit ces quatre valeurs en mémoire. Les raccourcis sont indépendants des placements de fenêtres et des profils OCR.

## Repères et numéros

Dans **Paramètres → Annotations et masquage…**, réglez les couleurs du cercle, du fond et du numéro, l’épaisseur du cercle (1 à 10 px) et la taille du badge (75 à 200 %). Le contraste automatique choisit du texte blanc ou noir. Désactivez-le pour choisir la couleur du numéro. L’aperçu suit la saisie. **Rétablir les valeurs par défaut** puis **Enregistrer** restaure le style standard. Les préférences du compte sont stockées dans `annotations.txt` et `masque.txt`.

Dans **Modifier les captures…**, cliquez sur les numéros avec **Ctrl** pour sélectionner plusieurs captures ou avec **Maj** pour une plage. Les cases **Garder** déterminent les lignes conservées. **Repères…** cible par défaut les lignes sélectionnées à conserver. Le symbole ◆ indique un style individuel. **Reprendre le style de la session** rétablit le style commun pour les lignes choisies. **Toute la session** uniformise les repères après confirmation si des styles individuels existent. Enregistrez par copie ou en appliquant le tri. Voir le [guide illustré](Guide.md#selection).

Les repères suivent les captures lors du recadrage et de la renumérotation. Pour la personnalisation d’une sélection, les autres images sans clic gardent leur numéro ou son absence, sauf modification explicite de la case de numérotation. Conservez `Reperes.txt` avec les images. Il contient le style commun et les éventuelles exceptions par numéro. La réédition des styles individuels exige ClickBadge 1.31.0 ou supérieur. Le format à style commun est lisible en 1.30.0. Une session standard fonctionne sans ce fichier.

### Styles de repères enregistrés

Dans **Paramètres → Annotations et masquage…** ou **Modifier les captures… → Repères…**, choisissez **Enregistrer sous…**, donnez un nom au style puis cliquez sur **Créer**. Un style contient les couleurs du cercle, du fond et du numéro, le choix du contraste automatique, l’épaisseur et la taille du badge. Le masque et la portée de la sélection restent indépendants. Voir le [guide illustré](Guide.md#styles).

Choisissez un style dans la liste pour charger ses valeurs. **Appliquer** prépare leur utilisation dans la session et **Enregistrer** dans les paramètres les définit pour les prochaines captures. **Gérer** permet de mettre à jour, renommer ou supprimer un style. Les noms comportent de 1 à 48 caractères et doivent être distincts sans tenir compte de la casse.

La bibliothèque `styles-reperes.txt` est enregistrée en UTF-8 dans le dossier local des préférences du compte Windows. Sa taille maximale est de 256 Kio. Les sessions conservent les valeurs appliquées et restent autonomes. Si la bibliothèque est indisponible, les réglages manuels restent accessibles. Si une autre fenêtre a modifié la bibliothèque, rouvrez l’éditeur pour la recharger.

### Échange de styles entre utilisateurs

Dans **Annotations et masquage…** ou **Repères…**, ouvrez **Gérer → Exporter des styles…**. Cochez les styles enregistrés à partager, vérifiez l’aperçu puis choisissez un nom de fichier `.cbstyles` disponible. Ce fichier UTF-8 contient en clair les noms et les réglages sélectionnés. Il exclut les images, les profils OCR et les préférences. Vérifiez les noms avant de le transmettre.

Sur le poste destinataire, choisissez **Gérer → Importer des styles…**. Les fichiers sont compatibles avec ClickBadge 1.33.0 ou supérieur. La résolution des conflits nécessite la version 1.34.0 ou supérieure à l’import. Les styles identiques de même nom sont ignorés.

Si deux styles de même nom diffèrent, comparez les aperçus et choisissez une **Action** pour chaque ligne.

- **Conserver** ignore le style reçu.
- **Remplacer** applique les réglages reçus sous le nom local.
- **Créer une copie** ajoute un style sous un nom numéroté disponible.

Avec ClickBadge 1.35.0 ou supérieur, le menu **Tous les conflits** apparaît dès que deux styles ou plus sont en conflit. Choisissez une action commune, puis ajustez les exceptions dans la colonne **Action**. Chaque utilisation du menu s’applique à tous les conflits, y compris les lignes décochées et les exceptions. Les nouveaux styles et les doublons identiques gardent leur état. Vous pouvez annuler sans modifier la bibliothèque.

Dans **Paramètres → Actions par défaut en cas de conflit à l’import → Styles de repères**, choisissez **Conserver**, **Remplacer** ou **Créer une copie** comme action par défaut. La préférence est enregistrée immédiatement dans `conflits-styles.txt` pour le compte Windows. Le choix initial est **Créer une copie**. Il s’applique aussi si le fichier est absent, illisible ou invalide. Avec ce choix, ClickBadge propose **Conserver** si une copie numérotée identique existe déjà.

Les choix individuels et collectifs dans l’aperçu restent limités à l’import en cours. Avant de confirmer, vérifiez le nombre de remplacements indiqué sur le bouton. L’import enregistre le lot en une seule écriture. Les sessions et les réglages par défaut restent inchangés. Voir le [guide illustré](Guide.md#styles-partage).

### Historique des imports de styles

Dans **Annotations et masquage…** ou **Repères…**, ouvrez **Gérer → Historique des imports…**. Dans **Imports à annuler**, sélectionnez le dernier import ou plusieurs imports successifs, du plus récent au plus ancien. L’aperçu regroupe les changements par style et montre le résultat final. **Retour** ferme l’aperçu sans modification.

ClickBadge conserve jusqu’à 20 imports confirmés par compte Windows. L’annulation retire les imports sélectionnés de l’historique et rétablit les réglages précédents. Les ajouts et les copies sont supprimés. Les sessions, les préférences et les fichiers .cbstyles restent inchangés.

Une retouche manuelle retire de l’historique les imports du style concerné et les imports antérieurs dont ils dépendent. Les imports indépendants restent disponibles. Les imports refusés ou abandonnés ne modifient pas l’historique.

Le fichier local `annulation-styles.txt` contient en clair les dates, les noms des styles concernés et les réglages à restaurer. Son empreinte lie ces données à la version de la bibliothèque. Il reste sur le poste, à côté de `styles-reperes.txt`, et permet l’annulation après redémarrage. Une annulation compatible sans date apparaît sous **Date inconnue**. Si ClickBadge ne peut pas enregistrer l’historique, il refuse l’import. Consultez le [guide illustré](Guide.md#annuler-import).

## Couleur des masques

Choisissez **Paramètres** puis **Annotations et masquage…** pour régler la couleur des masques manuels et OCR du compte Windows. Le noir est utilisé par défaut. Dans **Masquer ou remplacer…**, choisissez une couleur opaque par zone, par capture ou pour les masques en attente de la session. La pipette lit les pixels de l’image d’origine. Le fond d’un texte fictif reste indépendant. Les masques enregistrés font partie des pixels des deux PNG.

## Options des recherches OCR

**Mot entier uniquement** s’applique aux recherches complémentaires et à chaque règle littérale. Cette option est décochée par défaut. Avec cette option, `DUPONT` correspond à `(DUPONT)` et à `DUPONT-sud`, mais exclut `DUPONT2` et `DUPONT_test`. Les lettres accentuées, marques combinatoires, chiffres et caractères de liaison font partie du mot. Les colonnes **Mot entier** et **Casse** indiquent les choix enregistrés. À longueur et casse identiques, la règle de mot entier est prioritaire.

Dans **Détection OCR…**, la case **Respecter la casse** est décochée par défaut. Elle s’applique aux expressions de la recherche complémentaire. Cliquez sur **Rechercher** après toute modification. La recherche de `DUPONT` avec cette option ne trouve ni `Dupont` ni `dupont`. Vérifiez les aperçus, car une erreur de casse de l’OCR peut empêcher un masquage.

Dans **Profils et règles OCR…**, la colonne **Casse** indique le choix enregistré pour chaque recherche littérale. Les règles **Texte (Aa)** conservent les majuscules et minuscules de la source dans le profil chiffré. La duplication, le partage et la fusion préservent ce choix. Une règle sensible à la casse a priorité sur une règle générale pour le même texte. Les catégories automatiques gardent leur fonctionnement propre.

## OCR par capture

Configurez les associations de sites avant l’enregistrement. À l’ouverture de **Détection OCR…**, le mode **Automatique • par capture** apparaît quand les empreintes des sites varient. **Profils par capture…** indique le profil et le motif du choix de chaque image. La priorité s’applique séparément à chaque capture, dans l’ordre site exact, application locale, profil par défaut, puis sans profil.

Une valeur reconnue peut recevoir deux remplacements différents dans deux profils. Le contrôle des correspondances entre textes fictifs et valeurs détectées reste commun à la session. Les modifications du tableau multisite sont limitées à l’analyse en cours. Utilisez le gestionnaire depuis l’accueil pour enregistrer des modifications durables. Un choix manuel reste possible pour toute la session.

La sélection par site nécessite une session contenant les empreintes des sites. Le tri conserve les empreintes des lignes retenues. Un site non associé lors de la capture ne peut pas être retrouvé a posteriori. Le fichier `Source.cgsrc` est protégé pour le compte Windows local. Les noms des profils et les URL ne sont pas ajoutés au CSV. La reconnaissance du navigateur ne distingue pas les sites affichés à l’intérieur de Citrix ou de RDP.

### Choix manuels et sauvegarde

Dans **Profils par capture…**, sélectionnez une ou plusieurs captures avec Ctrl ou Maj. Choisissez un profil ou **Sans profil**, cliquez sur **Affecter à la sélection** puis sur **Valider les choix**. **Rétablir l’automatique** retire le choix manuel des seules lignes sélectionnées. Ces commandes restent disponibles sans association et sans fichier de source.

La validation recalcule les propositions. ClickBadge réutilise le texte déjà lu si la langue reste la même et relit les autres images. Les corrections restent groupées par profil et valeur reconnue. **Préparer les remplacements** transmet les choix et les zones à l’éditeur. Seul le tri les enregistre sur disque. Un profil global choisi pour une analyse laisse les affectations individuelles intactes.

- Le fichier `Profils.cgsel` est indépendant de `Source.cgsrc`, des associations et des préférences. Il est créé dans la sortie du tri uniquement pour les captures conservées ayant au moins un choix manuel.
- Il contient une empreinte du CSV et, pour chaque ligne, le choix automatique, le choix explicite sans profil ou deux empreintes identifiant le profil. Le compte Windows protège ces données avec DPAPI. Le fichier ne contient ni texte lu, ni nom de profil en clair, ni règle.
- La réouverture reprend les règles actuelles du profil. Un profil supprimé, remplacé, ambigu ou inaccessible entraîne un avertissement et un retour au choix automatique pour les seules captures concernées. Sélectionnez de nouveau le profil si nécessaire.
- Un fichier illisible ou ne correspondant plus au CSV est ignoré et interdit le remplacement sur place. Vérifiez le choix des profils avant de créer une copie.

### Renommage des profils

Dans **Profils et règles OCR…**, sélectionnez le profil et utilisez **Renommer…**. Les affectations enregistrées suivent son nouveau nom, y compris après plusieurs renommages ou une modification de ses règles. Les sessions fermées restent intactes. Dupliquer un profil ou importer un fichier crée une identité indépendante.

- Le profil local chiffré contient un identifiant stable propre à cette copie. Pour les profils sans identifiant stable, ClickBadge conserve l’identifiant associé au nom initial lors de la première modification ou du premier renommage. Le fichier de session reste inchangé. Si un lien est rompu, sélectionnez de nouveau le profil et enregistrez le tri.
- ClickBadge lit les profils existants sans conversion préalable. Un profil avec langue explicite nécessite ClickBadge 1.44.0 ou supérieur (format local v9, échange v8). Avec **Réglage général**, le format dépend des règles. Une règle de mot entier exige ClickBadge 1.28.0 ou supérieur (v7 et v6). Sans mot entier, une règle sensible à la casse exige ClickBadge 1.27.0 ou supérieur (v5 et v4). Sinon, les formats sont v3 en local et v2 pour le contenu du fichier d’échange protégé `.cgocrx`. Le fichier d’échange exclut l’identifiant local. Les choix manuels restent propres au compte Windows et au poste.
- Un profil dont le fichier a été copié à l’identique en dehors du gestionnaire peut devenir ambigu. Dans ce cas, le logiciel signale le choix comme indisponible. Utilisez **Dupliquer…** pour créer une copie indépendante.

## Accueil et navigation

Le volet latéral se réduit à des icônes avec infobulles lorsque la fenêtre devient étroite. Il donne accès aux profils, aux associations et au partage.

Au premier démarrage, la zone utile de la fenêtre principale mesure 820 × 550 pixels logiques. La taille minimale est de 610 × 484 hors bordures. La mise en page s’adapte à la zone disponible. Sous 778 pixels de largeur, le volet passe en mode compact. À partir de 1 170 pixels, les options d’enregistrement apparaissent à côté de la source. L’aperçu s’agrandit en conservant ses proportions. Sur un bureau plus petit que la taille minimale, le défilement reste disponible.

### Taille, position et écrans

À la fermeture effective de la fenêtre principale, ClickBadge enregistre la dernière disposition dans `%LOCALAPPDATA%\ClickBadge\fenetre.txt`. La préférence est propre au compte Windows et indépendante du thème et des profils. Elle contient une empreinte de l’écran, la zone de travail, la taille et la position relatives de la fenêtre normale, l’échelle et l’état maximisé. Un fichier absent, illisible ou invalide laisse la disposition initiale en vigueur. En cas d’échec d’écriture, la fenêtre se ferme sans pouvoir retenir sa nouvelle position.

La fenêtre est replacée avant l’affichage. La surface disponible exclut la barre des tâches. Si la disposition des écrans change, la position reste relative à l’écran reconnu. Les coordonnées négatives sont acceptées. ClickBadge ajuste les dimensions pour l’échelle et limite la fenêtre à un seul écran. Le logiciel privilégie le moniteur identifié par Windows et se rabat sur le principal si l’identifiant est introuvable. En cas de fermeture en mode réduit, la fenêtre redevient visible. Le mode maximisé conserve les dimensions de restauration.

La dernière fermeture remplace la disposition précédente. Pour réinitialiser seulement l’accueil, fermez ClickBadge et renommez uniquement `fenetre.txt`. Le mode de démonstration `--test` ignore cette préférence.

### Fenêtres secondaires

Les 20 fenêtres secondaires de ClickBadge suivent les mêmes règles que l’accueil. Chaque usage possède un identifiant fixe défini dans [WindowMemory.cs](src/WindowMemory.cs). Le nom de fichier dépend uniquement de cet identifiant. Les noms de profils, les chemins de sessions, le contenu des champs et les mots de passe ne sont pas enregistrés dans la disposition.

Les fichiers se trouvent dans `%LOCALAPPDATA%\ClickBadge`. Pour réinitialiser une seule fenêtre, fermez ClickBadge puis renommez son fichier.

| Fenêtres | Fichiers dans le même ordre |
| --- | --- |
| Partage des styles de repères | `fenetre-partagestyles.txt` |
| Annotations et masquage | `fenetre-annotations.txt` |
| Tri, recadrage, masquage | `fenetre-tri.txt`, `fenetre-recadrage.txt`, `fenetre-masquage.txt` |
| Détection, choix par capture, création depuis l’analyse | `fenetre-detection.txt`, `fenetre-choixcaptures.txt`, `fenetre-creationdepuisocr.txt` |
| Gestionnaire, associations, ajout et modification de règle | `fenetre-profils.txt`, `fenetre-associations.txt`, `fenetre-ajoutregle.txt`, `fenetre-modificationregle.txt` |
| Création depuis le gestionnaire, renommage, duplication, suppression | `fenetre-creationprofil.txt`, `fenetre-renommage.txt`, `fenetre-duplication.txt`, `fenetre-suppression.txt` |
| Partage, comparaison lors de la fusion | `fenetre-partage.txt`, `fenetre-fusion.txt` |

Une fermeture effective, même par annulation du formulaire, mémorise la disposition. Une fermeture bloquée pendant une opération en cours ne la remplace pas. Au premier affichage, les fenêtres secondaires se centrent sur leur parent dans la limite de la zone disponible. Seules les fenêtres propres à l’application sont concernées. Les messages et les sélecteurs natifs restent gérés par Windows.

### Réinitialisation de toutes les fenêtres

Dans **Paramètres → Fenêtres**, cliquez sur **Réinitialiser…**, puis sur **Confirmer**. **Annuler**, **Échap** ou la sortie de la page abandonnent la confirmation. L’accueil reprend sa taille initiale de 820 × 550 pixels logiques hors bordures, limitée à l’espace disponible sur l’écran principal. Il reste sur la page des paramètres. Les 20 fenêtres secondaires utilisent leur disposition par défaut à la prochaine ouverture.

La commande cible exclusivement les 21 noms définis par `WindowMemory.FileFor`. Elle ignore les fichiers absents et signale les échecs sans interrompre les autres réinitialisations. Elle ne parcourt pas le contenu du dossier. Les liens, les dossiers, les autres fichiers, le thème, les profils et les sessions sont préservés. Un nouvel essai peut compléter une réinitialisation partielle.

La mémorisation des déplacements reste active. Une simple fermeture de l’accueil à sa position réinitialisée ne réécrit pas sa préférence. Une autre instance encore ouverte peut réenregistrer sa propre disposition à sa fermeture.

### Paramètres et apparence

Depuis le bas du volet latéral, choisissez **Paramètres** puis **Windows**, **Clair** ou **Sombre**. L’affichage change immédiatement, sans réinitialiser l’aperçu. Le choix **Windows**, actif par défaut, suit le thème des applications du système à l’ouverture et lors des changements signalés par Windows. Les deux autres choix sont indépendants du système. La page est accessible hors enregistrement. **Échap** ramène à la capture.

Le fichier local `%LOCALAPPDATA%\ClickBadge\theme.txt` ne contient que le choix du thème. Un fichier absent ou invalide entraîne un retour au choix Windows. Si l’enregistrement échoue, un avertissement indique que le choix sera temporaire. Cette préférence est indépendante des profils OCR et des sessions.

## Dépendances et fonctionnement hors ligne

L’[inventaire des dépendances directes](lambda-it-mu_Dependances_ClickBadge_v1.51.0.json) est produit à partir des métadonnées de l’exécutable, des références du compilateur et des ressources HTML. Il ne recense pas les dépendances internes de Windows. Les numéros des références WinRT et .NET sont ceux des contrats du binaire. Les mises à jour des composants sont gérées sur le poste.

| Composant | Usage |
| --- | --- |
| Windows 11 x64 et .NET Framework 4.8 ou compatible | Interface WinForms, GDI+, lecture du rectangle d’écran, images, accès aux fichiers, protection locale des profils |
| Segoe UI, Segoe UI Semibold, Segoe Fluent Icons et DWM | Polices et icônes locales, barre de titre adaptée au thème de Windows |
| Windows Graphics Capture, Direct3D 11, DWM et User32 | Fenêtre cible, images, clics, raccourcis, identification du moniteur et échelle des fenêtres |
| Kernel32 | Sortie console, redirection et contrôle des droits sur les dossiers |
| UI Automation et WindowsBase | Onglet actif, zone Web, liste de fichiers de l’Explorateur, éditeur Notepad++, contrôle de Windows Terminal et lecture du site quand une association Web existe |
| Windows.Media.Ocr et une langue OCR déjà installée | Détection facultative. En mode automatique, priorité au français puis à l’anglais. Les fonctions manuelles restent utilisables sans langue OCR. |
| Windows.Security.Cryptography et DPAPI | Échanges protégés, profils, préférences et métadonnées locales |
| Navigateur local et police Segoe UI | Consultation facultative du guide et de la page d’exercice |
| Compilateur C# du Framework x64, WPF et WinMetadata | Compilation locale sans restauration NuGet |
| PowerShell 7.2 ou ultérieur | Contrôle de l’inventaire, génération du guide Markdown et de l’icône Windows avec WPF |

L’application ne télécharge ni moteur OCR, ni modèle, ni bibliothèque. L’installation initiale des composants Windows doit être prévue sur le poste. Les adresses de sites sont analysées localement. Le guide et l’exercice n’utilisent aucun CDN. Aucune connexion Internet n’est nécessaire au fonctionnement de ClickBadge avec des fichiers locaux. La connexion de l’application capturée, les emplacements de partage choisis par l’utilisateur, les services Windows et la synchronisation éventuelle des dossiers sont indépendants de ce contrôle.

## Contrôles de sécurité

- Exécution avec les droits de l’utilisateur. Les imports natifs directs sont limités à System32. L’exécutable n’est pas signé.
- Sessions sur disque local, sans liens ni jonctions. Contrôle du CSV (16 Mio), des types d’action et des coordonnées. Contrôle de l’en-tête et des dimensions des PNG avant décodage (256 Mio et 64 millions de pixels par fichier).
- Les règles des profils sont isolées pendant l’analyse. Les fichiers d’échange sont authentifiés avant interprétation. L’import limite la taille et contrôle le format. Les règles littérales peuvent contenir des informations sensibles accessibles aux destinataires.
- Les PNG initiaux, le CSV et les sauvegardes restent en clair. Conservez-les dans un emplacement protégé. Vérifiez les images avant diffusion, particulièrement lors d’un changement de page rapide. Le navigateur peut indiquer une autre page pendant la prise d’image et l’OCR peut manquer du texte.

## Compilation et tests

Les sources C# sont dans [src](src/). Le script [Compiler.cmd](src/Compiler.cmd) utilise le compilateur .NET Framework 64 bits, les bibliothèques WPF et les métadonnées Windows disponibles sur la machine. Depuis la racine du projet, la commande suivante reconstruit et remplace l’exécutable local. Fermer cette copie de l’application avant de compiler.

```powershell
.\src\Compiler.cmd
```

Les tests de [tri et d’édition](tests/SortTests.cs) et les [tests OCR](tests/OcrTests.cs) génèrent des données fictives dans leur répertoire de travail. Pour les exécuter depuis PowerShell, à la racine du projet, utiliser un sous-dossier de travail dédié.

```powershell
.\src\Compiler.cmd test
if ($LASTEXITCODE) { throw 'Échec de compilation des tests' }
$tests = (Resolve-Path -LiteralPath '.\tests\SortTests.exe').Path
$dossier = New-Item -ItemType Directory -Path (Join-Path 'tmp' ([guid]::NewGuid().ToString('N'))) -Force
Push-Location -LiteralPath $dossier.FullName
try {
    & $tests
    if ($LASTEXITCODE) { throw 'Échec des tests de tri' }
    & $tests ocr
    if ($LASTEXITCODE) { throw 'Échec des tests OCR' }
} finally {
    Pop-Location
}
```

Dans des dossiers vierges distincts, `& $tests en-US` et `& $tests en-US ocr` exécutent les contrôles en anglais américain. Remplacez `en-US` par `es-ES`, `de-DE` ou `pt-PT` pour les autres traductions. `& $tests language` vérifie la sélection de langue, sa mémorisation et le changement de langue depuis les paramètres. `& $tests ocrlanguage` vérifie les moteurs OCR installés, le choix régional et le repli. `& $tests profileui` contrôle l’association d’une langue à un profil et la reconnaissance multisite sur un bureau interactif. `.\tests\Verifier-Langues.ps1` contrôle les traductions et les paramètres de format.

`textundoui` vérifie la sélection, l’aperçu et l’annulation de plusieurs imports de styles de texte. Pour vérifier la persistance entre processus, lancez successivement `textundo save`, `textundo extend`, `textundo history` puis `textundo open` dans un même dossier de test initialement vide.

Les options `noteui`, `titleui`, `stylenoteui` et `textshareui` couvrent les légendes, les titres, les styles de texte et leur partage. Dans un dossier de test vierge contenant uniquement un export `styles.cbtextstyles`, `textfile` importe les styles puis les réexporte dans `copy.cbtextstyles` pour comparer les deux fichiers. Pour vérifier la persistance des styles entre deux processus, lancez `notestyles save` puis `notestyles open` dans le même dossier de test vierge.

Les options `zoneui` et `triui` testent respectivement la capture de deux fenêtres de démonstration superposées et l’éditeur de tri. Utilisez un répertoire vierge pour chaque série.

Pour les tests graphiques, lancez `& $tests allui` depuis le même type de dossier temporaire, dans une session de bureau disposant de Windows Graphics Capture. Vérifiez le code de sortie et le contenu de `tri-test.txt`. L’option `mixedui` limite le test graphique au scénario multisite. L’option `homeui` vérifie l’accueil, le redimensionnement et les paramètres, y compris les raccourcis. Pour les essais de disponibilité, laissez libres les raccourcis par défaut, Alt + J, Alt Gr + K et Ctrl + B. Pour forcer le thème dans le binaire de test, définissez la variable d’environnement `CLICKBADGE_TEST_THEME` à `light` ou `dark` avant son lancement. Les tests isolent la préférence dans le dossier `demo-apparence` de leur répertoire de travail. Pour vérifier le survol des quatre touches et des quatre libellés, définissez aussi `CLICKBADGE_TEST_HOVER` à `1` avant de lancer `homeui`. Cet essai déplace temporairement le pointeur sur le volet latéral et contrôle l’ouverture des infobulles pendant que la fenêtre de démonstration garde le focus. Le binaire distribué ignore ces variables de test.

Pour vérifier le placement, lancez `& $tests placement`. Les fenêtres de démonstration parcourent les écrans disponibles. Pour contrôler un redémarrage complet, exécutez successivement `& $tests restart save` et `& $tests restart open` dans le même dossier de test. L’état est isolé dans `demo-apparence`.

Pour les fenêtres secondaires, lancez `& $tests savewindows` puis `& $tests openwindows` dans le même dossier de test avec la même configuration d’écrans. Chaque processus utilise des profils et des sessions fictifs. L’ordre des moniteurs est inversé entre les thèmes des essais. Utilisez un répertoire temporaire différent pour chaque thème.

Pour tester la réinitialisation, lancez `& $tests resetui` dans un dossier de test vierge. Cette commande crée puis réinitialise des dispositions de démonstration sous `demo-apparence` et vérifie que les autres données de test sont conservées.

### Maintenir la liste des dépendances

Avec PowerShell 7.2 ou supérieur, compilez l’exécutable puis lancez ce contrôle depuis la racine du projet.

```powershell
.\tests\Verifier-Dependances.ps1
```

Le contrôle lit les métadonnées PE sans charger le programme, compare les références et les imports, vérifie les liens et les ressources des dix pages HTML et signale les usages réseau courants à examiner. Il ne trace pas les paquets réseau. Pour régénérer le JSON après examen des dépendances, utilisez `-Actualiser`, relisez les différences puis relancez le contrôle sans option.

### Logo et icône Windows

Le README et le guide utilisent le [logo vectoriel](ClickBadge.svg). La compilation intègre [ClickBadge.ico](src/ClickBadge.ico) dans l’exécutable pour l’Explorateur, les fenêtres et la barre des tâches. Aucune image externe n’est nécessaire au lancement.

Le [générateur d’icône](tools/Generer-Icone.ps1) lit les quatre tracés du SVG et produit dix tailles de 16 à 256 pixels. Pour régénérer l’icône après modification du logo, utilisez PowerShell 7.2 ou supérieur sous Windows, puis recompilez l’application.

```powershell
.\tools\Generer-Icone.ps1
.\src\Compiler.cmd
```

La commande `.\tools\Generer-Icone.ps1 -Verifier` compare le rendu local au fichier ICO sans le modifier.

### Synchroniser les deux formats du guide

Le [générateur du guide](tools/Generer-Guide.ps1) convertit `Guide.html` en `Guide.md` et, avec `-English`, `Guide-en-US.html` en `Guide-en-US.md` avec les mêmes illustrations. L’option `-Langue` accepte les cinq codes de langue. Avec PowerShell 7.2 ou supérieur, exécutez les commandes suivantes à la racine du projet après modification du fichier HTML.

```powershell
.\tools\Generer-Guide.ps1
.\tools\Generer-Guide.ps1 -Verifier
.\tools\Generer-Guide.ps1 -English
.\tools\Generer-Guide.ps1 -English -Verifier
foreach ($lang in "es-ES","de-DE","pt-PT") { .\tools\Generer-Guide.ps1 -Langue $lang }
.\tests\Verifier-Langues.ps1
```

L’option `-Verifier` compare le rendu attendu au fichier Markdown sans écrire de fichier.
