# <img src="ClickBadge.svg" width="48" height="48" align="middle" alt=""> ClickBadge — Guide utilisateur

WINDOWS 64 BITS / VERSION 1.51.0

Créez une série de captures pour illustrer une procédure. Chaque clic détecté donne une image originale et une copie avec un cercle numéroté.

Pour utiliser la page d’exercice, décompressez l’archive et ouvrez Essai.html dans un navigateur. Le fichier [Guide.html](Guide.html) permet de consulter ce guide hors ligne avec ses illustrations.

[English (United States)](Guide-en-US.md) · [Español (España)](Guide-es-ES.md) · [Deutsch (Deutschland)](Guide-de-DE.md) · [Português (Portugal)](Guide-pt-PT.md) · [Langue](#langue) · [Premier essai](#debut) · [Ligne de commande](#commandes) · [Paramètres et affichage](#parametres) · [Fenêtres secondaires](#secondaires) · [Réinitialiser les fenêtres](#reinitialisation) · [Repères et couleurs](#annotations) · [Styles enregistrés](#styles) · [Partager des styles](#styles-partage) · [Repères par capture](#selection) · [Trier et renuméroter](#tri) · [Partager des styles de texte](#text-styles) · [Recadrer](#recadrer) · [Détection OCR](#ocr) · [Profils OCR](#profils) · [Sites et applications](#associations) · [Session multisite](#multisite) · [Choix par capture](#choix) · [Profil par défaut](#defaut) · [Gérer les profils](#gestion) · [Gérer les règles](#regles) · [Partager un profil](#partage) · [Fusionner](#fusion) · [Masquer](#masquer) · [Texte fictif](#remplacer) · [Choisir la source](#source) · [Zone de l’écran](#zone) · [Raccourcis](#touches) · [Fichiers](#sortie) · [Dépannage](#aide) · [Licence](#licence)

> **Avant de commencer** Connectez-vous d’abord à l’application. Préférez un compte de démonstration. Les images conservent les informations affichées, y compris les identifiants visibles, les noms de machines et les notifications. La détection OCR se lance après l’arrêt de la session. Les captures initiales restent en clair.

<a name="debut"></a>

## Premier essai en deux minutes

Au premier démarrage, ClickBadge suit le thème de Windows. Vous pouvez choisir votre [thème dans les paramètres](#parametres). La barre latérale regroupe les commandes de session et les réglages OCR. Quand la fenêtre est étroite, survolez une icône pour lire son libellé. Pendant la session, les [quatre raccourcis clavier](#touches) fonctionnent sur la fenêtre cible au premier plan, même si leur liste est masquée ou si la capture automatique des clics est désactivée.

1. Si vous avez reçu un ZIP, extrayez-le dans un dossier local accessible en écriture. Ouvrez [la page d’exercice](Essai.html) dans Chrome ou Edge, dans une fenêtre séparée. Laissez-la visible.
2. Lancez **ClickBadge.exe**. Cliquez sur **Actualiser**, choisissez la fenêtre « Essai local ClickBadge » et sélectionnez **Onglet actif uniquement**.
3. Cliquez sur **Vérifier l’aperçu**. Contrôlez le contenu et le cadrage. L’aperçu ne crée aucun fichier.
4. Laissez **Capturer les clics gauche et droit** activé. Activez **Ajouter le résultat après 1 seconde** puis cliquez sur **Démarrer**.
5. Revenez à la page avec <kbd>Alt + Tab</kbd>. Attendez une seconde puis cliquez sur **Afficher l’étape suivante**. Attendez deux secondes sans changer de fenêtre.
6. Arrêtez avec <kbd>Alt + F</kbd> ou le raccourci d’arrêt que vous avez choisi. Revenez dans ClickBadge et choisissez **Ouvrir**. Vérifiez la présence de l’image du clic et de celle du résultat.

[![Fenêtre de ClickBadge avec un aperçu de démonstration et les options de session](Interface.png)](Interface.png)

_Interface en mode fenêtre sur une cible de démonstration. Cliquez sur l’image pour l’agrandir ou consultez la [version en thème clair](Interface-claire.png)._

<a name="commandes"></a>

## Ligne de commande

Pour vérifier le poste avant une session, ouvrez le dossier décompressé de ClickBadge dans l’Explorateur. Saisissez `cmd` dans la barre d’adresse et appuyez sur <kbd>Entrée</kbd>.

1. Exécutez `start "" /b /wait ".\ClickBadge.exe" -check`. Gardez les guillemets vides. Les options `/b /wait` permettent de rester dans la console et d’attendre la fin du diagnostic.
2. Lisez les résultats et les actions proposées. Pour obtenir le code de retour, tapez immédiatement `echo %ERRORLEVEL%` sur la ligne suivante.
3. Pour transmettre le bilan à une personne qui vous aide, utilisez `start "" /b /wait ".\ClickBadge.exe" -check > diagnostic.txt`. Cette commande crée ou remplace le fichier `diagnostic.txt` en UTF-8 dans le dossier courant.

Utilisez un seul commutateur à la fois. Sans argument, ClickBadge ouvre sa fenêtre principale.

- `-check` vérifie 11 points hors ligne, sans ouvrir l’interface, prendre de capture ni modifier les paramètres.
- `-version` affiche la version installée. Exécutez `start "" /b /wait ".\ClickBadge.exe" -version`.
- `-help` affiche l’aide et les codes de retour. Exécutez `start "" /b /wait ".\ClickBadge.exe" -help`.

### Interpréter le résultat

| Code | Résultat | Que faire ? |
| --- | --- | --- |
| 0 | Succès | Les prérequis sont satisfaits ou la commande d’aide ou de version a réussi. |
| 1 | Avertissement | Vérifiez les fonctions concernées. Par exemple, sans langue OCR, utilisez les zones manuelles. |
| 2 | Prérequis obligatoire absent | Suivez les indications du diagnostic puis relancez-le. |
| 3 | Commande incorrecte ou erreur | Vérifiez la syntaxe et la sortie texte. Relancez la commande depuis le dossier local. |

En cas de plusieurs anomalies, le code le plus élevé prévaut. ClickBadge vérifie Windows 11 x64, l’architecture 64 bits, .NET Framework 4.8 ou supérieur et la capture de fenêtres avec Direct3D 11. Si le système empêche le démarrage de ClickBadge, le diagnostic ne peut pas s’exécuter.

Les autres contrôles portent sur le moteur OCR et la langue de reconnaissance choisie, la protection des données du compte Windows, les droits sur les dossiers de préférences et de captures par défaut, le guide HTML correspondant à la langue affichée et les raccourcis. Les raccourcis sont brièvement réservés puis libérés. En cas de conflit, terminez toute session en cours avant de réessayer.

Les droits sur les dossiers sont vérifiés sans créer de fichier. Utilisez ensuite l’aperçu pour vérifier que la fenêtre choisie autorise la capture.

<a name="parametres"></a>

## Paramètres et affichage

<a name="langue"></a>

### Choisir la langue de l’application

Avant la capture ou après son arrêt, ouvrez **Paramètres → Langue de l’application**. Choisissez **Utiliser la langue de Windows**, **Français**, **English (United States)**, **Español (España)**, **Deutsch (Deutschland)** ou **Português (Portugal)**. En anglais, le sélecteur se trouve dans **Settings → App language**.

La fenêtre principale se rouvre sur les paramètres dans la langue choisie. Le mode, la cible disponible, le dossier et les options sont conservés. Refaites l’aperçu avant de démarrer. Le choix reste enregistré pour votre compte Windows et s’applique aux prochains appels de la ligne de commande.

Sur un compte sans préférences, ClickBadge suit la langue d’affichage de Windows. Les variantes régionales du français, de l’anglais, de l’espagnol, de l’allemand et du portugais utilisent respectivement les éditions fr-FR, en-US, es-ES, de-DE et pt-PT. Pour les autres langues, ClickBadge utilise l’anglais américain. Les comptes disposant déjà de réglages sans préférence linguistique conservent le français. Le mode Windows réévalue la langue au démarrage.

> La langue de l’interface ne change ni le moteur OCR ni les données enregistrées. Les noms des profils, des règles, des dossiers et des fichiers de session restent identiques. Les boîtes de dialogue système peuvent suivre la langue de Windows. Pour changer la langue du guide, utilisez les liens en haut de cette page.

### Langue de reconnaissance OCR

**Paramètres → Langue de reconnaissance OCR** · Choisissez une langue parmi les moteurs OCR installés dans Windows. Vous pouvez, par exemple, conserver l’interface française et lire des captures en anglais britannique (en-GB). Le choix est enregistré pour votre compte et s’applique à la prochaine analyse, sans redémarrage.

Le mode **Automatique** privilégie le français, puis l’anglais, puis la première autre langue disponible. Si la langue choisie devient indisponible, ClickBadge conserve votre préférence et signale le repli. La fenêtre de détection et `-check` indiquent la langue utilisée. Sans moteur OCR, utilisez les zones manuelles.

### Choisir le thème

Avant de démarrer une capture ou après son arrêt, cliquez sur **Paramètres** (roue dentée en bas à gauche). Dans **Apparence**, choisissez une vignette.

- **Windows** suit le thème des applications Windows. C’est le choix initial.
- **Clair** conserve des fonds clairs.
- **Sombre** conserve des fonds sombres.

Le changement est immédiat. Le choix reste enregistré pour votre compte. Il ne modifie ni Windows, ni les images. Pour retrouver votre aperçu, cliquez sur **Nouvelle capture** ou appuyez sur <kbd>Échap</kbd>.

[![Page Paramètres avec trois vignettes Windows, Clair et Sombre](Parametres.png)](Parametres.png)

_Le contour bleu repère le choix actif. [Voir la page en thème clair](Parametres-clairs.png)._

<a name="conflits-styles"></a>

### Choisir l’action par défaut à l’import de styles de repères

Dans **Paramètres → Actions par défaut en cas de conflit à l’import → Styles de repères**, choisissez **Conserver**, **Remplacer** ou **Créer une copie**. ClickBadge enregistre immédiatement le choix pour votre compte Windows. Il reste actif après redémarrage.

Ce réglage prépare les lignes où deux styles portent le même nom avec des réglages différents. Vous pouvez ajuster les choix dans [l’aperçu d’import](#styles-partage), sans modifier votre préférence. Même avec **Remplacer**, la bibliothèque reste intacte tant que vous n’avez pas confirmé.

<a name="fenetre"></a>

### Retrouver la fenêtre sur le bon écran

Déplacez la fenêtre principale sur l’écran de votre choix, ajustez ses dimensions puis fermez ClickBadge. Au prochain lancement, la fenêtre reprend sa taille et sa position. Il n’y a rien à activer dans les paramètres.

- Si vous fermez la fenêtre maximisée, elle s’ouvre maximisée sur cet écran. Le bouton de restauration permet de retrouver ses dimensions normales.
- Une fenêtre réduite dans la barre des tâches se rouvre visible.
- En cas de modification de la résolution ou de l’échelle, ClickBadge adapte les dimensions à la zone disponible. Une fenêtre à cheval sur deux écrans est ramenée sur un seul écran.
- Si l’écran manque ou n’est plus reconnu, la fenêtre s’ouvre sur l’écran principal. Replacez-la sur l’écran souhaité une fois celui-ci reconnecté.

<a name="secondaires"></a>

### Mémoriser les fenêtres secondaires

Chaque fenêtre de ClickBadge retrouve son dernier emplacement, ses dimensions et son état indépendamment de l’accueil. La mémorisation est automatique à la fermeture de chaque fenêtre, même si vous cliquez sur **Annuler**. L’annulation conserve son rôle habituel pour les données du formulaire.

Par exemple, laissez l’accueil sur l’écran principal. Ouvrez **Modifier les captures…**, déplacez l’éditeur sur le second écran et agrandissez-le. Ouvrez **Détection OCR…** sur le premier écran. À la prochaine utilisation, les deux fenêtres reprennent leurs places respectives, même après un redémarrage de l’application.

| Activité | Fenêtres mémorisées séparément |
| --- | --- |
| Édition des captures | Tri, recadrage, masquage ou remplacement. |
| Analyse OCR | Détection, choix du profil par capture, création d’un profil depuis l’analyse. |
| Gestion OCR | Profils et règles, associations, ajout d’une règle, modification d’une règle. |
| Profils | Création depuis le gestionnaire, renommage, duplication, suppression. |
| Partage | Partage des profils, comparaison des règles pour la fusion. |

Les modes d’export, d’import et de préparation de la fusion partagent la fenêtre de partage. Les sélecteurs de fichiers ou de dossiers et les messages standard restent gérés par Windows. Les emplacements sont propres à votre compte et ne sont pas inclus dans les profils partagés.

<a name="reinitialisation"></a>

### Réinitialiser la taille et la position de toutes les fenêtres

1. Hors enregistrement, ouvrez **Paramètres** dans le volet latéral.
2. Dans la rubrique **Fenêtres**, cliquez sur **Réinitialiser…**.
3. Cliquez sur **Confirmer**. Pour abandonner, cliquez sur **Annuler** ou appuyez sur <kbd>Échap</kbd>.

L’accueil quitte le mode maximisé et se recentre sur l’écran principal. Les 20 fenêtres secondaires retrouvent leur taille initiale et se centrent sur leur fenêtre parente à la prochaine ouverture.

[![Confirmation de la réinitialisation des 21 fenêtres dans les paramètres de ClickBadge](Reinitialisation.png)](Reinitialisation.png)

_La commande conserve le thème, les profils OCR, les associations et les captures._

La mémorisation reste active. Si vous déplacez ou redimensionnez une fenêtre, sa nouvelle disposition sera enregistrée à la fermeture. En cas de réinitialisation incomplète, vérifiez les fichiers ouverts et les droits d’accès, puis réessayez.

### Redimensionner la fenêtre

Faites glisser un bord ou un coin de la fenêtre. La barre latérale se réduit à des icônes lorsque la largeur diminue. En agrandissant la fenêtre, vous donnez plus de place à l’aperçu. Sur un écran assez large, les réglages passent à côté du choix de la source. L’image conserve ses proportions et la résolution de la capture reste inchangée.

[![Fenêtre à sa taille minimale avec volet réduit et commandes visibles](Interface-compacte.png)](Interface-compacte.png)

_Fenêtre réduite. Survolez les icônes pour lire leur libellé._

[![Fenêtre agrandie avec deux groupes de commandes côte à côte et un grand aperçu](Interface-agrandie.png)](Interface-agrandie.png)

_Fenêtre agrandie. Cliquez sur l’illustration pour la voir en taille réelle._

<a name="annotations"></a>

## Personnaliser les repères et les masques

1. Dans **Paramètres**, ouvrez **Annotations et masquage…**. L’aperçu montre un numéro sans clic, un clic numéroté et un masque opaque.
2. Cliquez sur une couleur ou saisissez son code hexadécimal. Réglez séparément le cercle et le fond du numéro. Ajustez l’épaisseur du cercle de 1 à 10 pixels et la taille du badge de 75 à 200 %.
3. Le **Contraste automatique** choisit le blanc ou le noir selon le fond. Décochez cette option pour personnaliser le numéro. Vérifiez sa lisibilité dans l’aperçu.
4. Réglez **Masque par défaut** pour les prochaines zones manuelles et OCR. Cliquez sur **Enregistrer**. Pour revenir au cercle et au badge rouges, au numéro blanc et au masque noir, cliquez sur **Rétablir les valeurs par défaut** puis enregistrez.

[![Couleurs, dimensions et aperçu des annotations et du masque](Annotations.png)](Annotations.png)

_Exemple avec un cercle bleu de 5 pixels et un badge à 140 %._

<a name="styles"></a>

## Enregistrer et réutiliser un style de repère

1. Dans **Paramètres → Annotations et masquage…** ou **Modifier les captures… → Repères…**, réglez le cercle, le fond du badge, le numéro, le contraste, l’épaisseur et la taille. La couleur du masque reste indépendante.
2. Cliquez sur **Enregistrer sous…**. Saisissez un nom distinct, par exemple **Guide bleu**, puis cliquez sur **Créer**. La bibliothèque du compte Windows conserve le style même si vous fermez ensuite la fenêtre sans appliquer les réglages.
3. Pour le réutiliser dans une autre session, sélectionnez les captures, ouvrez **Repères…**, puis choisissez le style dans la liste. Vérifiez l’aperçu et le champ **Appliquer à**. Cliquez sur **Appliquer** puis enregistrez le tri.
4. Pour en faire votre réglage de départ pour les prochaines captures, sélectionnez ce style dans les paramètres puis cliquez sur **Enregistrer**.

[![Création du style de repère Guide bleu](Style-repere.png)](Style-repere.png)

_Créer ajoute le style à la bibliothèque du compte. Le choix du style pour les prochaines sessions reste indépendant._

Vous pouvez ajuster ponctuellement le style chargé. La mention **Style modifié** indique que les réglages affichés diffèrent de ceux chargés. Pour conserver une variante, utilisez **Enregistrer sous…**. Pour modifier le style enregistré, choisissez **Gérer → Mettre à jour…** et confirmez. Le menu **Gérer** permet aussi de renommer ou de supprimer un style.

Les sessions conservent leurs propres réglages. La modification ou la suppression d’un style dans la bibliothèque laisse les captures existantes et les préférences du compte intactes. Les sessions enregistrent les réglages sans le nom du style.

<a name="styles-partage"></a>

## Partager des styles de repères

Le partage de fichiers est disponible à partir de ClickBadge 1.33.0. Pour choisir comment résoudre les conflits, utilisez la version 1.34.0 ou supérieure sur le poste destinataire. Les commandes de partage se trouvent dans **Paramètres → Annotations et masquage… → Gérer** et dans **Modifier les captures… → Repères… → Gérer**.

### Exporter un ou plusieurs styles

1. Enregistrez vos réglages sous un nom ou mettez à jour le style choisi. L’export utilise les valeurs enregistrées dans la bibliothèque.
2. Choisissez **Gérer → Exporter des styles…**. Cochez uniquement les styles à transmettre. Cliquez sur une ligne pour voir son aperçu.
3. Cliquez sur **Exporter…**. Choisissez un nom de fichier disponible avec l’extension `.cbstyles`. Un fichier existant est préservé.
4. Transmettez le fichier aux destinataires de votre choix. ClickBadge ne réalise aucun envoi.

[![Sélection de trois styles à exporter avec aperçu du style Guide bleu](Styles-export.png)](Styles-export.png)

_Le style Usage personnel est décoché et reste sur ce poste._

> **Avant le partage** Les noms et les réglages des styles sont en clair. Vérifiez les noms avant de transmettre le fichier. L’export exclut les captures, les profils et règles OCR, les masques et les préférences du compte.

### Importer les styles reçus

1. Choisissez **Gérer → Importer des styles…** et ouvrez le fichier `.cbstyles`. Cette commande fonctionne aussi avec une bibliothèque vide.
2. Sélectionnez une ligne pour comparer les rendus **Existant** et **Reçu** si deux styles de même nom diffèrent. Les styles identiques de même nom sont ignorés.
3. Dans la colonne **Action**, choisissez **Conserver**, **Remplacer** ou **Créer une copie** pour chaque conflit. Vérifiez le **Nom local**.
4. Décochez les styles à écarter. Validez avec **Importer** ou **Importer et remplacer**. Le nombre entre parenthèses indique combien de styles seront remplacés. **Annuler** abandonne toutes les décisions.
5. Choisissez le style importé dans la liste. Pour l’appliquer, utilisez **Appliquer** dans la session ou **Enregistrer** dans les paramètres.

[![Import de Guide bleu sous un nouveau nom, doublon ignoré et style Validation disponible](Styles-import.png)](Styles-import.png)

_Guide bleu (2) et Validation sont ajoutés. Le style Guide bleu existant et le doublon Repère rouge sont conservés._

### Choisir une action pour chaque conflit

- **Conserver** laisse le style local intact et décoche la ligne. Le style reçu est ignoré.
- **Remplacer** applique les réglages reçus au style existant en conservant son nom. Les autres styles restent inchangés.
- **Créer une copie** conserve le style local et ajoute le style reçu sous un nom disponible, par exemple **Guide bleu (2)**.

La [préférence du compte](#conflits-styles) détermine le choix proposé à chaque import. Le réglage initial est **Créer une copie**. Avec ce réglage, si une copie numérotée identique existe déjà, ClickBadge propose **Conserver** pour éviter de multiplier les copies. Décochez puis recochez un conflit pour préparer une copie. Les décisions prises dans cet aperçu sont limitées à l’import en cours.

### Appliquer un choix à tous les conflits

1. À partir de deux conflits, ouvrez **Tous les conflits** sous la liste. Le nombre entre parenthèses indique combien de lignes sont concernées.
2. Choisissez **Conserver**, **Remplacer** ou **Créer une copie**. Ce choix s’applique à tous les conflits, même décochés. Les nouveaux styles et les doublons identiques gardent leur état.
3. Pour faire une exception, modifiez la colonne **Action** sur la ligne concernée. Si vous réutilisez **Tous les conflits**, le nouveau choix s’applique aussi aux exceptions.
4. Contrôlez le nombre de remplacements avant de confirmer l’import. Vous pouvez encore tout annuler.

[![Trois conflits avec un remplacement, une conservation et une copie](Styles-conflits.png)](Styles-conflits.png)

_Après avoir choisi Remplacer pour les trois conflits, on conserve Guide et on crée une copie de Navigation. Seul Contrôle est remplacé._

L’import ne change ni les préférences ni les sessions. Un fichier illisible ou incompatible est refusé en entier. Si la bibliothèque a changé dans une autre fenêtre, rouvrez l’éditeur pour actualiser les styles.

<a name="annuler-import"></a>

### Annuler un ou plusieurs imports de styles de repères

1. Ouvrez **Paramètres → Annotations et masquage…** ou **Modifier les captures… → Repères…**.
2. Choisissez **Gérer → Historique des imports…**. Le titre indique le nombre d’imports disponibles.
3. Dans **Imports à annuler**, laissez **Dernier import** ou choisissez plusieurs imports successifs. Chaque ligne inclut les imports plus récents. La date et le premier nom de style identifient le plus ancien import de la sélection.
4. Vérifiez le résultat final. Cliquez sur un style à restaurer pour comparer les rendus. Un style modifié plusieurs fois ne figure qu’une fois dans la liste.
5. Confirmez avec **Annuler cet import** ou le bouton indiquant le nombre d’imports. **Retour** ferme l’aperçu sans rien modifier.

[![Annulation de trois imports avec restauration de Contrôle et suppression de Navigation (2) et Validation](Styles-annulation.png)](Styles-annulation.png)

_Après trois imports, Contrôle retrouve sa taille de 115 %. La copie Navigation (2) et le style Validation disparaissent. Navigation reste disponible._

ClickBadge conserve les **20 derniers imports** du compte Windows, même après redémarrage. Un import refusé ou abandonné ne compte pas. Si la limite est atteinte, seul le plus ancien import sort de l’historique. Ses styles restent dans la bibliothèque.

Vous pouvez annuler les imports un par un en rouvrant l’historique. Chaque annulation retire les imports sélectionnés de la liste. Si plusieurs changements se compensent, seul l’historique est modifié.

Modifier, renommer ou supprimer manuellement un style retire de l’historique les imports qui l’ont modifié et les imports antérieurs dont ils dépendent. Les imports indépendants restent disponibles. Les captures déjà annotées et les préférences restent inchangées.

<a name="selection"></a>

## Personnaliser les repères d’une ou plusieurs captures

1. Ouvrez **Modifier les captures…**. Cliquez sur le numéro d’une capture. Pour en sélectionner plusieurs, maintenez <kbd>Ctrl</kbd> et cliquez sur chaque numéro. Pour une série continue, cliquez sur le premier numéro puis maintenez <kbd>Maj</kbd> et cliquez sur le dernier.
2. Vérifiez le nombre de captures indiqué près du bouton **Repères…**. Les cases **Garder** servent au tri. Seules les lignes sélectionnées et cochées sont comptées.
3. Cliquez sur **Repères…**. Le champ **Appliquer à** affiche **Cette capture** ou le nombre de captures sélectionnées. Si la sélection comprend plusieurs styles, vérifiez le style proposé avant de l’appliquer au groupe.
4. Réglez les couleurs, l’épaisseur et la taille. Cliquez sur **Appliquer**. Le symbole ◆ dans la colonne **Action** signale les repères différents du style de la session.

[![Réglages de repères limités à trois captures sélectionnées](Reperes.png)](Reperes.png)

_Vérifiez le champ Appliquer à avant de valider._

[![Les captures 1, 3 et 5 utilisent un repère personnalisé. Les autres lignes sont conservées.](Reperes-selection.png)](Reperes-selection.png)

_Les lignes 1, 3 et 5 ont un repère bleu. Les douze captures restent cochées._

Pour annuler la personnalisation de certaines captures, sélectionnez-les, cliquez sur **Repères…** puis sur **Reprendre le style de la session** et **Appliquer**. Pour uniformiser tous les repères, choisissez **Toute la session**. Cette action remplace aussi les styles individuels après confirmation. Les préférences du compte restent inchangées.

Vérifiez l’aperçu puis cliquez sur **Créer une copie triée** ou **Appliquer le tri**. Les repères suivent leurs captures lors de la renumérotation. Quand vous personnalisez une sélection, les autres images sans clic conservent la présence ou l’absence de numéro. Modifier la case **Numéroter aussi les images sans clic** applique votre choix à toutes ces images.

Conservez `Reperes.txt` avec la session lorsqu’il est présent. Les styles individuels nécessitent ClickBadge 1.31.0 ou supérieur pour la réédition. Un style commun reste lisible par ClickBadge 1.30.0. Les sessions sans ce fichier utilisent le style standard.

<a name="tri"></a>

## Trier et renuméroter les captures

Une fois la session arrêtée, vous pouvez trier et recadrer les captures, masquer des zones ou y inscrire du texte fictif. Conservez le fichier `Etapes.csv` et les dossiers `Originaux` et `Annotes` ensemble.

1. Cliquez sur **Modifier les captures…**. La dernière session enregistrée dans cette fenêtre s’ouvre directement. Pour en choisir une autre, cliquez sur **Autre session…**. Sélectionnez le dossier contenant `Etapes.csv` ou son sous-dossier `Annotes` ou `Originaux`.
2. Sélectionnez une ligne pour voir la capture. Décochez **Garder** ou appuyez sur <kbd>Suppr</kbd> pour la retirer. Utilisez les flèches pour naviguer et <kbd>Espace</kbd> pour cocher ou décocher la ligne active. Vous pouvez recocher une ligne avant de valider.
3. Contrôlez la colonne **Après** et le nouveau repère dans l’aperçu. Les lignes en rose seront retirées. **Retirer les résultats** décoche toutes les captures complémentaires prises après les clics. **Tout garder** rétablit les paires complètes.
4. Laissez **Numéroter aussi les images sans clic** coché pour ajouter un numéro dans le coin supérieur gauche des vues manuelles et des résultats. Décochez cette option si vous préférez ces vues sans repère. Elles conservent leur numéro de fichier.
5. Pour les données qui changent de place, utilisez la [détection OCR](#ocr). Si nécessaire, [recadrez les images](#recadrer) et [masquez les informations sensibles](#masquer) ou [remplacez-les par du texte fictif](#remplacer). Choisissez l’un des deux modes ci-dessous et confirmez. Le bouton **Ouvrir** de la fenêtre principale affiche le dossier obtenu.

[![Tri des captures avec trois lignes retirées et aperçu de la capture 5 devenue 3](Tri.png)](Tri.png)

_Les captures 2, 4 et 8 sont retirées. La capture 5 devient la troisième étape et son repère porte le numéro 3._

| Commande | Effet sur les fichiers |
| --- | --- |
| Créer une copie triée | Le dossier initial reste intact. Un dossier voisin `Session_triee_…` contient uniquement les captures conservées et le CSV mis à jour. |
| Appliquer le tri | Le dossier initial contient désormais la sélection renumérotée. Le dossier voisin `Sauvegarde_…` conserve toute la session précédente. Son chemin est indiqué à la fin du tri. Pour récupérer des images retirées, ouvrez cette sauvegarde avec **Autre session…** puis créez une copie triée. |

Les fichiers des deux sous-dossiers et les lignes du CSV suivent le même ordre de 0001 jusqu’à la dernière capture conservée. L’heure de chaque prise et le type d’action sont conservés. Les originaux restent sans repère.

> **Protection des données** La session de départ ou sa sauvegarde contient les images avant masquage, y compris les captures écartées. Conservez ces fichiers à part et vérifiez les images de sortie avant toute diffusion.

### Cas particuliers

- Si un fichier manque dans l’un des deux sous-dossiers, la ligne correspondante apparaît comme **Incomplète** et reste exclue. Conservez au moins une paire complète.
- Un recadrage sans perte de la copie annotée est reproduit dans les deux images de sortie lorsque la zone correspond exactement à l’original avec son repère et contient le point du clic. Les coordonnées et dimensions du CSV sont ajustées.
- Une retouche, un redimensionnement ou une différence de rendu du repère peut empêcher cette vérification. Pour préserver les masquages, le tri s’interrompt si la ligne est conservée. Triez de préférence avant toute retouche.
- Si le dossier contient des fichiers supplémentaires, seule la création d’une copie triée est proposée. Fermez les fichiers ouverts dans d’autres applications avant le tri. Pour démarrer une nouvelle sélection sur une autre session, validez d’abord le tri en cours si vous souhaitez le conserver.

### Titre de la capture

Dans « Modifier les captures », sélectionnez une ou plusieurs lignes à garder avec Ctrl ou Maj puis cliquez sur « Titre… ». Saisissez jusqu’à 200 caractères et cliquez sur « Appliquer ». Le titre accompagne la capture lors du tri et du recadrage. « Créer une copie triée » enregistre la colonne Titre dans Etapes.csv et la métadonnée Title dans les PNG des deux dossiers, sans écrire sur l’image. Pour partager une copie sans titres, cochez le retrait des métadonnées dans « Titre… ». Cette option retire aussi les champs texte, EXIF et date des PNG. Vérifiez séparément le contenu visible et les autres fichiers. Les sessions sans titre utilisent sept colonnes.

[![Titre de la capture](Titre.png)](Titre.png)

_Titre de la capture_

### Annotations textuelles

Dans « Modifier les captures », activez une ligne à garder puis choisissez « Texte… ». Saisissez une légende sur une ligne, ajustez la police, la taille et les couleurs, puis déplacez le texte à la souris. Vous pouvez choisir une bordure, un fond transparent et une flèche. Cliquez sur sa cible ou faites glisser sa pointe. « Ajouter » permet de placer jusqu’à 32 légendes par capture. Sélectionnez une légende pour la modifier ou la supprimer. Validez puis créez une copie triée. Seuls les PNG du dossier Annotes affichent le texte. Conservez Annotations.txt avec la session pour le modifier. Il contient les légendes en clair. Utilisez un masque pour les données sensibles. Si un recadrage coupe le texte ou la pointe, déplacez-les ou élargissez le cadre.

Pour rouvrir une session avec titres, utilisez ClickBadge 1.45 ou ultérieur. Pour modifier des légendes, utilisez au moins la version 1.46 et les mêmes polices. Si le rendu diffère du PNG enregistré, le tri est bloqué afin de préserver les retouches.

[![Annotations textuelles](Texte.png)](Texte.png)

_Annotations textuelles_

### Réutiliser un style d’annotation

Dans « Texte… », sélectionnez une légende, réglez son apparence et cliquez sur « Enregistrer sous… ». Donnez un nom au style, par exemple « Conseil », puis cliquez sur « Créer ». Dans une autre session, sélectionnez la légende à modifier et choisissez « Conseil » dans la liste « Style ». Vérifiez le cadrage et cliquez sur « Appliquer ». Le style reprend la police, la taille, les couleurs du texte et du fond, la transparence, la bordure et la présence de la flèche. Le texte et les positions restent propres à la légende. « Réglages à l’ouverture » restaure son apparence initiale. « Gérer » permet de mettre à jour, renommer ou supprimer un style. Ces opérations sont immédiates et préservent les sessions enregistrées. Les styles sont conservés dans le fichier local styles-textes.txt du compte Windows.

[![Réutiliser un style d’annotation](Style-texte.png)](Style-texte.png)

_Réutiliser un style d’annotation_

<a name="text-styles"></a>

### Exporter des styles de texte

Dans « Texte… », ouvrez « Gérer → Exporter des styles… ». Cochez les styles enregistrés à partager, vérifiez l’aperçu puis cliquez sur « Exporter… ». Choisissez un nouveau nom de fichier `.cbtextstyles`. Ce fichier contient en clair uniquement les noms et la mise en forme des styles cochés. Vérifiez les noms avant de le transmettre. Les légendes, leurs positions, les captures et les profils OCR restent sur votre poste.

[![Exporter des styles de texte](Partage-texte.png)](Partage-texte.png)

_Exporter des styles de texte_

### Importer des styles de texte

Dans ClickBadge 1.48.0 ou version ultérieure, ouvrez « Texte… → Gérer → Importer des styles… » et choisissez le fichier `.cbtextstyles`. Cochez les styles à importer. Les styles identiques de même nom sont ignorés. Si le contenu diffère, comparez les aperçus et choisissez « Créer une copie » (choix initial), « Conserver » ou « Remplacer ». « Tous les conflits » permet un choix commun que vous pouvez ajuster ligne par ligne. Confirmez l’import pour enregistrer immédiatement les styles dans votre bibliothèque. Pour appliquer un style à une légende, sélectionnez-le dans la liste « Style ».

[![Importer des styles de texte](Import-texte.png)](Import-texte.png)

_Importer des styles de texte_

<a name="text-default"></a>

### Choisir l’action par défaut pour les styles de texte

Dans « Paramètres → Actions par défaut en cas de conflit à l’import », réglez « Styles d’annotations textuelles » sur « Créer une copie », « Conserver » ou « Remplacer ». Le choix est enregistré immédiatement pour votre compte Windows, indépendamment des repères. Il concerne les styles de même nom dont la mise en forme diffère. Par défaut, ClickBadge propose une copie numérotée ou conserve la copie identique déjà présente. Vous pouvez ajuster chaque ligne avant de confirmer l’import sans changer votre préférence.

<a name="text-undo"></a>

### Annuler un ou plusieurs imports de styles de texte

Ouvrez « Texte… → Gérer → Historique des imports… ». Dans « Imports à annuler », gardez « Dernier import » ou choisissez plusieurs imports successifs en partant du plus récent. La date et le premier nom de style indiquent le plus ancien import de la sélection. Vérifiez le résultat global puis confirmez, par exemple avec « Annuler 3 imports ». « Retour » ferme l’aperçu sans rien modifier. Les styles remplacés sont restaurés et les ajouts, copies comprises, sont supprimés. Les légendes existantes gardent leur apparence. L’historique conserve les 20 derniers imports ayant modifié la bibliothèque, même après redémarrage. Modifier, renommer ou supprimer un style retire de l’historique les imports qui en dépendent. Les autres restent disponibles.

[![Annuler un ou plusieurs imports de styles de texte](Annulation-texte.png)](Annulation-texte.png)

_Annuler un ou plusieurs imports de styles de texte_

<a name="recadrer"></a>

## Recadrer une image ou toute la session

Pour retirer, par exemple, les barres du navigateur sur toutes vos captures, définissez le cadre une seule fois après la démonstration.

1. Ouvrez **Modifier les captures…**, choisissez une capture cochée et cliquez sur **Recadrer…**. Vous pouvez aussi double-cliquer sur son aperçu.
2. Tracez un rectangle autour de la zone à garder. Ajustez un bord ou un coin avec la souris. Maintenez <kbd>Maj</kbd> et faites glisser l’intérieur du cadre pour le déplacer. Les quatre champs indiquent les marges à retirer en pixels. Vous pouvez les modifier directement.
3. Vérifiez les dimensions finales et la position du repère sous l’aperçu. Le point rouge indique le clic. Conservez son centre dans le cadre. Pour garder les repères lisibles, prévoyez au moins 120 × 64 pixels.
4. Cliquez sur **Toute la session** pour reprendre les marges sur chaque capture complète. Choisissez **Cette capture** pour modifier uniquement la ligne sélectionnée. Tout nouveau cadre commun remplace les réglages individuels précédents.
5. Parcourez les lignes pour contrôler le résultat. Puis sélectionnez **Créer une copie triée** pour conserver le dossier de départ, ou **Appliquer le tri** pour le remplacer avec sauvegarde. Ces deux commandes enregistrent le tri, les recadrages, les masques et les textes fictifs en attente.

[![Sélection du cadre et réglage des quatre marges en pixels](Recadrage.png)](Recadrage.png)

_La zone assombrie sera retirée. Ici, en retirant 45 px à gauche et 34 px en haut, le clic passe de (225, 287) à (180, 253)._

> **Images de tailles différentes** Par défaut, l’outil retire les mêmes marges en pixels sur chaque bord. Pour conserver les mêmes proportions, cochez **Adapter les marges en proportion** avant de choisir **Toute la session**. Aucune image n’est étirée. Le cadre s’applique à la partie visible si la capture avait déjà été recadrée.

### Corriger une exception

Si le cadre exclut un clic ou laisse trop peu de place, la colonne **Après** affiche **!** et l’enregistrement reste bloqué. Sélectionnez la ligne, cliquez sur **Recadrer…**, élargissez le cadre puis choisissez **Cette capture**. Pour garder cette vue entière, utilisez **Pleine image** puis **Cette capture**. Vous pouvez aussi décocher une étape inutile.

**Annuler les recadrages** retire tous les cadres en attente sans changer la sélection des lignes. Aucun fichier ne change avant la validation finale. Les captures déjà modifiées manuellement restent soumises au contrôle des retouches.

[![Aperçu de la capture 5 recadrée et renumérotée 3 dans la liste](Apercu-recadrage.png)](Apercu-recadrage.png)

_L’aperçu montre le nouveau numéro et le repère à sa position recalculée. La sortie contient la même zone dans les deux dossiers PNG. Le CSV reprend ses dimensions et les nouvelles coordonnées._

<a name="ocr"></a>

## Retrouver les données qui changent de place

La **Détection OCR** lit le texte de chaque capture avec le moteur Windows installé sur le poste. Une même valeur reconnue reçoit un seul texte fictif par profil. Dans une [session multisite](#multisite), les règles peuvent varier selon la capture. Chaque occurrence conserve ses propres coordonnées, même après un défilement ou un déplacement de fenêtre. Pour réutiliser les valeurs fictives dans une autre session, [enregistrez un profil OCR](#profils).

1. Arrêtez l’enregistrement puis ouvrez **Modifier les captures…**. Choisissez la session et cliquez sur **Détection OCR…** en haut à droite.
2. Attendez la fin de la lecture des captures complètes. L’outil analyse les images avant les recadrages en attente et sans les repères. Il inclut les lignes décochées pour pouvoir les réactiver ensuite. Seules les lignes conservées seront enregistrées.
3. La liste regroupe les adresses e-mail, les IPv4, certains identifiants tels que `12345-jdoe`, les téléphones français usuels et les codes de récupération possibles. Vérifiez le nombre d’occurrences et les numéros des captures d’origine.
4. Pour ajouter un nom ou une référence, saisissez le texte à rechercher puis cliquez sur **Rechercher**. Séparez plusieurs expressions par un point-virgule. La recherche porte sur une même ligne. Par défaut, **Respecter la casse** est décoché. Pour trouver uniquement `DUPONT` et ignorer `Dupont` ou `dupont`, cochez cette option puis cliquez sur **Rechercher**. Le choix vaut pour toutes les expressions saisies dans ce champ.

[![Table de contrôle OCR avec cinq valeurs fictives trouvées sur trois images de démonstration](OCR.png)](OCR.png)

_Données de démonstration. Quatre valeurs sont reconnues automatiquement et le nom est ajouté à la recherche. Les valeurs lues sont cachées par défaut._

Cochez **Mot entier uniquement** pour trouver `DUPONT` dans `(DUPONT)` ou `DUPONT-sud` et exclure `DUPONT2` et `DUPONT_test`. Les lettres accentuées et les chiffres font partie du mot. Le trait d’union et l’apostrophe séparent les mots. Cette option est décochée par défaut et se combine avec **Respecter la casse**. Cliquez sur **Rechercher** et contrôlez les zones détectées.

Les lignes **Texte (Aa)** distinguent les majuscules des minuscules. Après un changement de casse, relancez la recherche et vérifiez les remplacements. Si l’OCR se trompe sur une majuscule, la recherche peut manquer la donnée. Les règles des profils et les catégories automatiques restent actives indépendamment de cette case.

### Contrôler les propositions

Si vous pouvez consulter les informations sensibles à l’abri des regards, cochez **Afficher les valeurs lues**. Dans la colonne **Texte fictif**, corrigez une valeur pour toutes les occurrences de la ligne. Si l’OCR a lu la même donnée de deux façons, donnez aux deux lignes le même texte fictif.

Videz une cellule pour créer un masque opaque, par exemple pour une clé de récupération. Décochez **Traiter** pour ignorer un faux positif. Cliquez sur **Préparer les remplacements**. Aucun fichier n’a encore été modifié.

Parcourez les aperçus. Pour une correction locale, ouvrez **Masquer ou remplacer…**, ajustez le texte ou retracez la zone puis choisissez **Cette capture**. Les zones manuelles restent prioritaires en cas de chevauchement. Leur propagation aux autres captures conserve les positions propres à l’OCR.

[![Aperçu de la deuxième capture après remplacement des cinq valeurs](Apercu-OCR.png)](Apercu-OCR.png)

_Les textes de substitution suivent leur champ sur chaque image. Les repères sont redessinés après les remplacements._

Pour enregistrer, choisissez **Créer une copie triée** ou **Appliquer le tri**. Les deux dossiers `Originaux` et `Annotes` de la sortie contiennent les remplacements. ClickBadge ne sauvegarde ni la transcription OCR ni la table de correspondance dans la session. À chaque nouvelle analyse, vérifiez le profil proposé. Vous pouvez [définir un profil par défaut](#defaut). L’outil demande confirmation avant de remplacer les zones OCR en attente, y compris les corrections individuelles.

> **Avant diffusion** Une lecture incomplète peut laisser des caractères visibles ou regrouper des valeurs différentes. Vérifiez chaque PNG, notamment les petits caractères, les codes, les champs en plusieurs lignes et les images sans résultat. Les noms et les références libres nécessitent une recherche complémentaire ou une sélection manuelle. Protégez la session initiale ou sa sauvegarde, qui conserve les données avant traitement.

**Si l’OCR est indisponible** Vérifiez que la reconnaissance optique de caractères est installée dans les options linguistiques Windows. Le détecteur automatique de numéros de téléphone cible les formats français, quelle que soit la langue de l’interface. Vous pouvez toujours utiliser les zones manuelles.

<a name="profils"></a>

## Réutiliser les règles OCR d’une session à l’autre

### Langue de reconnaissance par profil

Dans **Profils et règles OCR…**, sélectionnez un profil. Choisissez une **Langue de reconnaissance OCR** installée dans Windows puis cliquez sur **Enregistrer le profil**. Sélectionnez **Réglage général** pour suivre les paramètres de l’application, comme le font les profils sans langue associée.

ClickBadge détermine le profil de chaque capture avant de lire son texte. Par exemple, un profil peut utiliser le français et un autre l’anglais britannique dans la même session. Un changement de profil relance la lecture des seules images dont la langue change. Sans profil, le réglage général s’applique.

[![Langue de reconnaissance par profil](Langue-profil.png)](Langue-profil.png)

_Langue de reconnaissance par profil_

Si la langue manque sur ce poste, ClickBadge signale le repli et utilise le réglage général sans modifier le profil. La langue suit les renommages, les copies et les échanges chiffrés. Une fusion conserve celle du profil de départ. Utilisez ClickBadge 1.44.0 ou une version ultérieure pour ouvrir un profil comportant une langue explicite.

Un profil permet de conserver la même identité fictive dans plusieurs procédures. Par exemple, si un nom est remplacé par « Contact 01 », le profil propose de nouveau « Contact 01 » quand l’OCR retrouve ce nom, même dans une autre fenêtre ou à une position différente.

### Créer un profil

1. Ouvrez **Modifier les captures…** puis **Détection OCR…**. Attendez la fin de la lecture.
2. Ajoutez les noms ou références utiles dans la recherche complémentaire. Cliquez sur **Rechercher**. Vérifiez les résultats, corrigez les valeurs fictives et décochez les lignes à exclure. Une cellule de remplacement vide donne un masque opaque.
3. Cliquez sur **Nouveau profil…**, choisissez un nom sans information sensible et cliquez sur **Enregistrer**. Le nouveau profil reprend uniquement les lignes cochées du tableau, y compris les recherches libres qui ont donné un résultat.

[![Enregistrement des cinq règles cochées sous le nom Présentation interne](Profil-creation.png)](Profil-creation.png)

_L’enregistrement du profil est immédiat. Les captures restent inchangées. Fermer la fenêtre OCR ne supprime pas le profil._

### Réutiliser les règles

1. Dans la session suivante, relancez **Détection OCR…**. La liste **Profil OCR** affiche **Automatique • par capture** pour les sessions multisites reconnues, le profil [associé à la source](#associations), le profil par défaut ou **Sans profil**. Vérifiez votre sélection avant de corriger les propositions.
2. Les recherches libres enregistrées sont relancées sur le texte lu. La colonne **Profil** indique **Reprise** pour chaque règle retrouvée et **Nouvelle** pour une nouvelle donnée. Les valeurs fictives déjà réservées ne sont pas proposées automatiquement pour d’autres données.
3. Contrôlez les résultats puis cliquez sur **Préparer les remplacements**. Vérifiez chaque aperçu et enregistrez les images avec **Créer une copie triée** ou **Appliquer le tri**.

[![Profil Présentation interne chargé dans une autre session, avec cinq règles reprises dont un masque opaque](Profil-OCR.png)](Profil-OCR.png)

_La recherche du nom est rejouée sans le ressaisir. La cellule vide de la ligne « Code possible » réapplique un masque opaque._

### Modifier ou supprimer un profil

- Pour une correction limitée à la session, modifiez le tableau et préparez les remplacements. Pour conserver les changements, cliquez sur **Mettre à jour** avant de préparer les remplacements. Confirmez après avoir vérifié les lignes marquées **Modifiée** ou **À retirer**.
- La mise à jour ajoute ou modifie les règles cochées et retire celles que vous avez décochées dans le tableau. Les règles absentes de la session restent enregistrées. Pour créer un ensemble distinct avec les seules lignes cochées, choisissez **Nouveau profil…**.
- Si une valeur fictive du profil correspond à une donnée reconnue dans la nouvelle session, **Conflit** signale la ligne. L’outil propose un masque opaque. Saisissez une autre valeur si nécessaire.
- Pour revenir aux propositions automatiques, sélectionnez **Sans profil**. Pour effacer un profil, sélectionnez-le puis cliquez sur **Supprimer…** et confirmez. Les PNG déjà produits restent inchangés.

> **Stockage local** Les profils sont enregistrés séparément des captures, dans `%LOCALAPPDATA%\ClickBadge\ProfilsOCR`. Si seul le dossier `%LOCALAPPDATA%\CaptureGuide` existe, ClickBadge y retrouve les profils et les réglages et continue de les utiliser sur place. Les fichiers `.cgocr` sont chiffrés avec la protection des données de votre compte Windows. Utilisez le même compte sur ce poste. Le nom du profil reste visible. Pour les détections automatiques, l’outil utilise une empreinte de la valeur reconnue. Les termes des recherches libres sont conservés dans le fichier chiffré afin de pouvoir les rechercher. Conservez ces fichiers sur votre poste. Pour transmettre les règles à un collègue, utilisez le [fichier d’échange protégé](#partage).

Les profils mémorisent les règles du tableau OCR et celles que vous ajoutez [hors session](#regles). Les zones dessinées manuellement, les recadrages et les retouches propres à une capture restent dans leur session. Une erreur de lecture peut empêcher la reprise d’une règle. Vérifiez les nouvelles lignes et chaque image avant diffusion.

<a name="associations"></a>

## Associer un profil OCR à un site ou à une application

Configurez les associations **avant de commencer la capture**. Le bouton **Associations…** du volet latéral donne directement accès à la liste. Vous pouvez utiliser le même profil pour plusieurs sources. Chaque source est associée à un seul profil à la fois.

### Créer une association

1. Depuis l’accueil, ouvrez **Profils et règles OCR…**. Sélectionnez un profil enregistré, puis cliquez sur **Associations…**. Si des changements sont en attente, enregistrez-les ou annulez-les.
2. Choisissez **Site Web** ou **Application**. Saisissez l’hôte exact ou le nom du processus Windows.
3. Vérifiez la source affichée sous la saisie et le **Profil OCR**. Cliquez sur **Associer**. La ligne apparaît dans le tableau.
4. Fermez le gestionnaire. Choisissez la fenêtre ou l’onglet à capturer et cliquez sur **Vérifier l’aperçu** pour contrôler l’association proposée avant de démarrer.

[![Tableau des associations avec un site, un navigateur et le client Bureau à distance](Associations-OCR.png)](Associations-OCR.png)

_Exemple avec trois associations. Vous pouvez ajouter plusieurs sites au profil « Documentation équipe »._

### Quelle source saisir ?

| Source | Exemple | Correspondance |
| --- | --- | --- |
| Site Web | `portail.example.org` | Saisissez de préférence le nom d’hôte seul. Vous pouvez aussi coller une URL HTTP ou HTTPS. Le chemin, le port, les paramètres et le fragment sont ignorés. Ajoutez une association distincte pour chaque sous-domaine. |
| Application Windows | `msedge.exe` | Reprenez le nom affiché avant le séparateur « • » dans la liste des fenêtres. L’extension .exe est facultative. Toutes les fenêtres du même processus sont concernées. |
| Explorateur de fichiers | `explorer.exe` | Le même profil sert pour tous les dossiers. Le choix du dossier ou de l’onglet ne change pas cette association. |
| Citrix ou RDP | `mstsc.exe` pour le client Bureau à distance classique | Utilisez le nom du client local affiché dans la liste. Une application ou une page Web située à l’intérieur d’un bureau distant ne peut pas être distinguée par cette méthode. |

### Vérifier le profil sélectionné

Dans **Modifier les captures…**, ouvrez **Détection OCR…**. La ligne sous le profil indique le motif du choix et le nombre de règles reprises. ClickBadge donne la priorité aux sources dans cet ordre.

1. Le site exact associé à la capture.
2. L’application Windows associée, y compris le navigateur.
3. Le [profil par défaut](#defaut), ou **Sans profil** si aucun choix ne s’applique.

Pour cette analyse uniquement, vous pouvez sélectionner un autre profil ou **Sans profil**. Contrôlez les propositions et les aperçus avant d’enregistrer les images.

[![Fenêtre de détection avec le profil Documentation équipe et le motif Site associé](OCR-associe.png)](OCR-associe.png)

_Le profil du site est prioritaire sur celui du navigateur. Cinq règles sont reprises sur les trois captures de démonstration._

<a name="multisite"></a>

### Appliquer un profil différent à chaque capture

1. Associez chaque site à son profil avant l’enregistrement. En mode **Fenêtre entière**, vous pouvez changer d’onglet. En mode **Onglet actif uniquement**, naviguez entre les sites dans l’onglet choisi.
2. Après l’arrêt, ouvrez **Modifier les captures…** puis **Détection OCR…**. Si les informations de site varient, la liste propose automatiquement **Automatique • par capture**. Cliquez sur **Profils par capture…** pour vérifier le profil et le motif du choix de chaque image, même sans texte détecté.
3. Vérifiez les colonnes **Profil OCR**, **Captures** et **Règle**. Les recherches du profil et les masques opaques restent propres au profil. Une recherche saisie dans la fenêtre s’applique à toute la session.
4. Corrigez les lignes nécessaires et cliquez sur **Préparer les remplacements**. Vérifiez chaque aperçu puis créez une copie triée. Le tri conserve le lien entre chaque image et sa source.

[![La même adresse reçoit deux textes fictifs selon le profil, Portail pour les captures 1 et 3, Support pour la capture 2](OCR-multisite.png)](OCR-multisite.png)

_La même adresse devient portail@example.org sur les captures 1 et 3 et aide@example.org sur la capture 2. La cellule vide du profil Support masque l’adresse IPv4 en noir._

Pour cette analyse, vous pouvez imposer un profil unique ou choisir **Sans profil**, puis revenir à **Automatique • par capture**. Un changement de mode recalcule les propositions. En mode automatique par capture, les corrections restent limitées à la session. Pour modifier durablement un profil, utilisez **Profils et règles OCR…** depuis l’accueil.

> **Site non identifié** Si la barre d’adresse est en cours de saisie, si la page change ou si le navigateur ne fournit pas son adresse, vérifiez l’image et le profil proposé. En l’absence de correspondance, seule cette capture utilise le profil de l’application, le profil par défaut ou **Sans profil**. Après une navigation rapide, contrôlez en particulier l’image du clic et celle du résultat.

<a name="choix"></a>

### Modifier le profil OCR d’une ou de plusieurs captures

Ce réglage est disponible pour toutes les sessions, même si elles concernent un seul site ou ne possèdent aucune information de source. Il ne modifie ni les associations aux sites et aux applications, ni le profil par défaut, ni les règles des profils.

1. Ouvrez **Modifier les captures…**, choisissez la session puis cliquez sur **Détection OCR…**. Après la lecture des images, cliquez sur **Profils par capture…**. Si vous aviez imposé un profil global, cliquez sur **Revenir aux profils par capture…**.
2. Sélectionnez une ligne ou maintenez <kbd>Ctrl</kbd> pour sélectionner plusieurs captures. Utilisez <kbd>Maj</kbd> pour une plage ou <kbd>Ctrl</kbd> + <kbd>A</kbd> pour toutes les lignes. Les captures incomplètes sont ignorées.
3. Choisissez le profil dans la liste puis cliquez sur **Affecter à la sélection**. Pour conserver uniquement les détections standard et les recherches saisies dans la fenêtre, choisissez **Sans profil**.
4. Comparez les colonnes **Profil retenu** et **Profil automatique**. Vous pouvez affecter un autre profil à un deuxième groupe. Pour retirer un choix manuel, sélectionnez les lignes concernées puis cliquez sur **Rétablir l’automatique**.
5. Cliquez sur **Valider les choix** pour recalculer les propositions. ClickBadge relit uniquement les images dont la langue de reconnaissance change. **Annuler** abandonne les changements de cette fenêtre.

[![Les captures 0001 et 0003 sont sélectionnées et utilisent le profil Formation. La capture 0002 conserve le profil Support.](OCR-choix.png)](OCR-choix.png)

_Le profil Formation est affecté aux captures 0001 et 0003. Le profil automatique Portail reste visible. La capture 0002 conserve son profil Support._

La liste **Profil OCR** affiche **Personnalisé • par capture**. Vérifiez les lignes de chaque profil et les numéros des captures. Les occurrences d’une même valeur sous un même profil partagent une ligne de correction. Un choix global dans cette liste s’applique uniquement à l’analyse en cours.

> **Enregistrer les choix** Cliquez sur **Préparer les remplacements**, contrôlez les aperçus puis choisissez **Créer une copie triée** ou **Appliquer le tri**. Les choix suivent les captures conservées après renumérotation. Pour conserver les images initiales, privilégiez la copie triée. Changer de profil lors d’une analyse ultérieure ne restitue pas les pixels déjà remplacés.

Après un [renommage dans ClickBadge à partir de la version 1.15](#gestion), les captures conservent le profil manuel sous son nouveau nom. Si le profil est supprimé, remplacé ou inaccessible, la colonne **À vérifier** signale son indisponibilité. Le profil automatique prend le relais. Sélectionnez de nouveau le profil souhaité ou rétablissez l’automatique.

### Modifier ou retirer une association

Dans **Associations…**, cliquez sur une ligne. Pour changer le profil, sélectionnez-en un autre et cliquez sur **Réassocier**. Pour retirer uniquement le lien, cliquez sur **Dissocier**. La modification est immédiate. Pour remplacer un nom de site ou d’application, dissociez l’ancienne source et ajoutez la nouvelle.

Les associations suivent le renommage du profil. Une duplication les laisse sur l’original. La suppression du profil retire ses associations. Elles sont chiffrées pour le compte Windows local et ne sont pas incluses dans les exports de profils.

La reconnaissance du site nécessite une session contenant les empreintes des sites associés. Une association créée après la capture ne permet pas de retrouver un site dont l’empreinte n’a pas été enregistrée. En l’absence d’information de source et de choix manuel, le profil par défaut reste applicable. Les métadonnées de sélection ne contiennent ni titre de fenêtre, ni URL complète, ni nom de profil. Ces informations peuvent néanmoins être visibles dans les images.

<a name="defaut"></a>

## Sélectionner automatiquement un profil OCR

### Définir le profil par défaut

1. Depuis l’accueil, ouvrez **Profils et règles OCR…**. Vous pouvez le faire sans ouvrir de session.
2. Sélectionnez un profil dans la liste **Profil OCR**. Si vous venez d’ajouter ou de modifier des règles, enregistrez le profil.
3. Cliquez sur **Définir par défaut**. Vérifiez le nom sur la ligne **Par défaut**, puis fermez la fenêtre. La préférence est enregistrée immédiatement pour votre compte Windows sur ce poste.

[![Profil Présentation interne défini par défaut depuis le gestionnaire](Profil-defaut.png)](Profil-defaut.png)

_Pour changer de profil par défaut, sélectionnez un autre profil puis cliquez sur « Définir par défaut »._

### Vérifier la prochaine analyse

En l’absence d’association applicable, **Détection OCR…** sélectionne ce profil et reprend ses règles, y compris les recherches libres et les masques opaques. La ligne sous le profil indique le nombre de règles reprises. Vérifiez les résultats avant de préparer les remplacements.

Pour cette analyse seulement, choisissez un autre profil ou **Sans profil**. La prochaine analyse reprendra la sélection automatique. Les captures déjà enregistrées restent inchangées.

[![Détection OCR avec un profil par défaut et cinq règles reprises](OCR-defaut.png)](OCR-defaut.png)

_La sélection automatique prépare les propositions. Vous gardez la main sur leur validation et l’enregistrement des images._

### Retirer le profil par défaut

Dans **Profils et règles OCR…**, cliquez sur **Retirer le choix par défaut**. Le profil et ses règles restent disponibles. Les associations restent actives. Sans association applicable, les prochaines analyses démarrent sur **Sans profil**.

Le choix suit un renommage et reste sur l’original lors d’une duplication. Supprimer le profil choisi efface la préférence. Les fichiers d’échange ne contiennent pas cette préférence.

> **Profil par défaut indisponible** Si le profil manque ou ne peut pas être lu, l’analyse continue sans profil. Contrôlez les remplacements, en particulier les recherches libres. Dans le gestionnaire, rechargez la liste puis choisissez un profil disponible ou retirez le choix par défaut.

<a name="gestion"></a>

## Renommer, dupliquer ou supprimer un profil hors session

Depuis l’accueil, cliquez sur **Profils et règles OCR…**. Choisissez le profil dans la liste **Profil OCR**. Les commandes en haut de la fenêtre s’appliquent au profil entier, même si vous avez filtré le tableau.

[![Gestionnaire affichant le profil Documentation équipe et les commandes de gestion du profil au-dessus de la liste des règles](Gestion-profils.png)](Gestion-profils.png)

_Les boutons du haut concernent le profil. Le bouton « Supprimer la règle » sous le tableau retire uniquement la ligne sélectionnée._

### Renommer un profil

Choisissez **Renommer…**, saisissez le nouveau nom et cliquez sur **Renommer**. Le profil conserve toutes ses règles. Les captures auxquelles vous l’avez affecté manuellement, les associations aux sites et aux applications et le choix par défaut suivent le nouveau nom. Vous pouvez renommer le profil plusieurs fois, même si les sessions sont fermées.

Rouvrez une session et choisissez **Détection OCR…** puis **Profils par capture…**. Vérifiez le nouveau nom dans **Profil retenu** et la mention **Manuel** dans **Origine du choix**. Les images déjà produites restent inchangées.

[![Renommage du profil Documentation formation en Atelier formation](Renommage-profil.png)](Renommage-profil.png)

_Le nouveau nom s’applique aussi aux choix enregistrés en version 1.14 si le profil était encore associé._

> **Compatibilité** Si un renommage effectué avant la version 1.15 a déjà rompu un lien, réaffectez le profil et enregistrez le tri une fois. Les profils créés, modifiés ou renommés depuis la version 1.15 nécessitent au moins cette version pour être relus localement. Le format d’échange protégé par mot de passe reste inchangé.

### Dupliquer un profil

Pour préparer une variante, cliquez sur **Dupliquer…**, donnez un nom à la copie puis cliquez sur **Dupliquer**. La copie est sélectionnée automatiquement. Elle reprend les valeurs fictives, les masques opaques et les recherches libres. Vous pouvez ensuite la modifier indépendamment de l’original. Les captures déjà associées restent liées à l’original, même si la copie reprend son ancien nom.

Choisissez un nom disponible de 64 caractères au maximum, sans donnée sensible. Le nom reste visible sur le disque.

[![Duplication du profil Documentation équipe sous le nom Documentation formation](Duplication-profil.png)](Duplication-profil.png)

_Une copie permet d’adapter les remplacements pour une formation en conservant le profil de référence._

### Supprimer un profil local

Cliquez sur **Supprimer le profil…**. Vérifiez le nom du profil et le nombre de règles affichés avant de confirmer avec **Supprimer le profil**. Le bouton **Annuler** est sélectionné par défaut.

> **La suppression est définitive.** Elle laisse intacts les autres profils, les copies, les fichiers exportés et les captures. Pour conserver une sauvegarde réimportable d’un profil contenant des règles, [exportez-le avec un mot de passe](#partage) avant de le supprimer.

Ces trois opérations prennent effet immédiatement après validation. Si leurs boutons sont grisés, sélectionnez un profil enregistré. Si des modifications de règles sont en attente, cliquez sur **Enregistrer le profil** ou annulez-les. Si le profil a changé dans une autre fenêtre, cliquez sur **Recharger** et vérifiez à nouveau la sélection.

<a name="regles"></a>

## Gérer les règles OCR sans ouvrir de session

Sur l’écran d’accueil, cliquez sur **Profils et règles OCR…**. Vous pouvez préparer un profil avant la première capture ou modifier un profil existant sans lancer l’analyse OCR. Si un enregistrement est en cours, arrêtez-le d’abord.

### Ajouter une règle

1. Choisissez un **Profil OCR** ou cliquez sur **Nouveau profil…**. Donnez-lui un nom sans information sensible et cliquez sur **Continuer**.
2. Cliquez sur **Ajouter…**. Dans **Source à rechercher**, saisissez la valeur complète. La saisie est masquée par défaut. Le type détecté s’affiche sous le champ.
3. Pour enregistrer une recherche sur des mots complets, cochez **Mot entier uniquement**. La colonne **Mot entier** indique le choix. À longueur et casse identiques, cette règle passe avant la recherche partielle.
4. Pour limiter la règle à la graphie saisie, cochez **Respecter la casse**. Cette option active aussi **Forcer la recherche littérale**. Le profil chiffré conserve alors la source en toutes lettres.
5. Saisissez le **Texte fictif** ou cochez **Masque opaque**. Cliquez sur **Ajouter**. Répétez ces étapes pour les autres règles.
6. Vérifiez les lignes du tableau puis cliquez sur **Enregistrer le profil**. Un nouveau profil est créé sur le disque au premier enregistrement de ses règles.

[![Règle sensible à la casse pour remplacer Durand DUPONT par Contact 01](Regle-ajout.png)](Regle-ajout.png)

_Exemple avec des données de démonstration. La source est affichée ici pour illustrer la saisie._

### Retrouver une règle et la modifier

Filtrez les lignes par type ou par remplacement. Si vous connaissez la donnée initiale, cochez **Source exacte** puis saisissez-la en entier. La recherche utilise les mêmes conventions que l’OCR, notamment pour la casse des adresses e-mail et les espaces dans les numéros de téléphone.

- **Empreinte uniquement** signifie que le texte original n’a pas été conservé. Vous pouvez retrouver sa règle et modifier la valeur fictive sans afficher l’original.
- La colonne **Casse** indique **Oui** pour une règle sensible à la casse, **Non** pour une recherche littérale sans distinction de casse et **—** pour une catégorie automatique. Pour modifier ce choix, ouvrez la règle et changez la case **Respecter la casse**. Si seule une empreinte est disponible, cochez **Changer la source** et ressaisissez le texte.
- Les recherches libres restent masquées jusqu’à ce que vous cochiez **Afficher les recherches libres**. Vous pouvez alors les filtrer par leur contenu.
- Double-cliquez sur une règle ou choisissez **Modifier…**. Changez le texte fictif ou le masque opaque. Pour remplacer aussi la valeur à rechercher, cochez **Changer la source**. Cliquez sur **Valider**.

[![Gestionnaire de règles avec une adresse modifiée, une recherche ajoutée et une suppression en attente](Regles-OCR.png)](Regles-OCR.png)

_Le tableau indique les règles ajoutées ou modifiées. Le compteur sous le tableau récapitule les suppressions en attente._

### Supprimer ou annuler

Sélectionnez une ligne puis cliquez sur **Supprimer la règle** ou appuyez sur <kbd>Suppr</kbd>. **Annuler le geste** revient sur le dernier ajout, la dernière modification ou la dernière suppression. Cliquez sur **Enregistrer le profil** pour valider l’ensemble. Si vous retirez la dernière règle, une confirmation permet de conserver un profil vide. Ajoutez une règle avant de l’exporter.

Pour abandonner les changements en attente, cliquez sur **Recharger** et confirmez. Si une autre fenêtre a modifié le profil entre-temps, l’enregistrement est bloqué pour préserver cette version. Rechargez-la puis reprenez vos modifications.

> **Recherches littérales et confidentialité** Les noms et les références sans format reconnu sont enregistrés comme recherches littérales. Vous pouvez également cocher **Forcer la recherche littérale**. Le texte est alors conservé dans le profil chiffré et inclus dans tout export partagé. Pour les formats reconnus automatiquement, laissez cette case décochée afin de conserver uniquement une empreinte de la source.

À la prochaine [détection OCR](#ocr), vérifiez le profil sélectionné puis les aperçus. La suppression d’une règle retire le remplacement mémorisé. Si la donnée présente un format reconnu automatiquement, l’OCR peut toujours la détecter et proposer une nouvelle valeur. Les PNG déjà enregistrés restent inchangés.

<a name="partage"></a>

## Partager un profil OCR avec un collègue

Le partage utilise un fichier `.cgocrx` protégé par mot de passe. Il est accessible depuis l’accueil, sans ouvrir de session. Utilisez ClickBadge sur les deux postes. Les fichiers d’échange de Capture Guide 1.7 à 1.26 et de ClickBadge 1.26.0 restent compatibles. Un profil avec une langue explicite nécessite ClickBadge 1.44.0 ou supérieur. Avec **Réglage général**, la version minimale est 1.28.0 pour une règle de mot entier ou 1.27.0 pour une règle sensible à la casse sans option de mot entier. Le bouton **Partager…** de la fenêtre **Détection OCR** donne accès aux mêmes commandes.

### Exporter un profil

1. Si vous venez de modifier des règles, enregistrez-les avec **Nouveau profil…** ou **Mettre à jour**. L’export utilise la dernière version enregistrée du profil entier, y compris les règles absentes de la session en cours.
2. Cliquez sur **Partager un profil OCR…** puis **Exporter un profil**. Choisissez le profil et vérifiez le nombre de règles et de recherches libres.
3. Cliquez sur **Parcourir…**. Choisissez un dossier et un nom de fichier disponible, sans information sensible. Le nom du fichier reste visible.
4. Saisissez et confirmez une phrase de passe unique de 15 à 256 caractères, puis cliquez sur **Exporter**. Transmettez le fichier aux seuls destinataires autorisés. Communiquez le mot de passe par un canal distinct.

[![Fenêtre d’export avec profil enregistré, destination et confirmation du mot de passe](Partage-export.png)](Partage-export.png)

_L’export crée un fichier protégé. ClickBadge n’envoie rien à vos collègues et ne conserve pas le mot de passe dans le profil._

### Importer le profil reçu

1. Vérifiez la provenance du fichier. Ouvrez **Partager un profil OCR…** puis choisissez **Importer un profil**. Ce mode s’ouvre directement si vous n’avez aucun profil.
2. Donnez à la copie locale un nom disponible, puis sélectionnez le fichier `.cgocrx` avec **Parcourir…**.
3. Saisissez le mot de passe reçu et cliquez sur **Importer**. La copie est protégée par votre compte Windows. Les profils existants restent intacts.
4. Dans **Détection OCR…**, choisissez le profil importé dans la liste **Profil OCR**. Vérifiez les règles reprises et les aperçus avant d’enregistrer vos captures.

[![Import d’un profil sous un nouveau nom local et saisie du mot de passe](Partage-import.png)](Partage-import.png)

_Chaque membre de l’équipe dispose de sa propre copie. Les modifications et les suppressions locales ne se propagent pas aux autres postes._

> **Contenu sensible** Le partage inclut les valeurs fictives, les masques opaques, les éléments nécessaires à la reconnaissance des règles et les termes des recherches libres. Le destinataire peut accéder à ces termes. Les captures, le CSV et la transcription complète de l’OCR restent exclus. Si seules certaines règles doivent être transmises, créez un nouveau profil à partir des lignes cochées. Ne joignez pas le fichier d’échange aux guides diffusés.

**En cas de difficulté** Vérifiez l’extension `.cgocrx`. Le fichier local `.cgocr` reste lié au compte Windows. Un mot de passe incorrect ou un fichier endommagé bloque l’import. Si le mot de passe est perdu, la personne qui détient le profil local peut refaire un export avec une nouvelle phrase de passe.

<a name="fusion"></a>

## Fusionner deux profils OCR

Utilisez la fusion pour réunir les règles de votre équipe et les vôtres. ClickBadge enregistre le résultat dans un nouveau profil. Les profils de départ, le fichier reçu et les captures restent intacts.

### Choisir les sources

1. Enregistrez les modifications en attente dans chaque profil à utiliser. Depuis l’accueil, cliquez sur **Partager un profil OCR…** puis **Fusionner**. Vous pouvez aussi ouvrir **Partager…** depuis la fenêtre de détection OCR.
2. Choisissez le **Profil de départ**. Dans **Ajouter depuis**, sélectionnez un profil déjà importé sur ce poste ou **Fichier protégé (.cgocrx)**.
3. Pour un fichier reçu, cliquez sur **Parcourir…** et saisissez le mot de passe transmis séparément. Vous pouvez comparer les règles sans importer le fichier au préalable.
4. Cliquez sur **Comparer…**. La fenêtre récapitule les ajouts, les doublons, les conflits et le nombre de règles après fusion.

[![Choix du profil de départ et du fichier protégé à comparer](Fusion-source.png)](Fusion-source.png)

_Pour deux profils locaux, sélectionnez le second dans la liste. Aucun mot de passe d’échange n’est demandé dans ce cas._

### Choisir les valeurs à conserver

Deux graphies distinctes avec **Respecter la casse** restent deux règles après fusion. Pour le même texte, la règle qui respecte la casse est prioritaire. Si elle ne correspond pas, une règle sans distinction de casse peut s’appliquer. Par exemple, la règle stricte `DUPONT` peut masquer ce nom, tandis que la règle générale remplace `Dupont` et `dupont` par `Contact 01`.

| État | Résultat |
| --- | --- |
| Locale ou Ajout | La règle figure dans un seul profil. Elle est conservée. |
| Doublon | Les deux profils associent la même donnée au même texte ou au même masque opaque. Une seule règle est conservée. |
| Conflit | Les deux profils proposent des remplacements différents pour la même donnée. Cliquez sur la valeur locale ou importée pour la retenir. Un choix est aussi nécessaire si un profil propose un masque opaque et l’autre un texte. |
| Résolu | La colonne **Valeur retenue** indique le choix. Vous pouvez encore le modifier. |

Cochez **Conflits uniquement** pour filtrer le tableau. Vous pouvez aussi sélectionner une ligne et choisir **Masque opaque** ou saisir votre propre valeur puis cliquer sur **Retenir ce texte**. Si plusieurs données différentes produisent le même texte fictif, les cellules correspondantes sont signalées en orange. Ces règles restent distinctes.

[![Comparaison des valeurs locales et importées avec un conflit résolu, un conflit en attente et deux doublons](Fusion-OCR.png)](Fusion-OCR.png)

_Dans cet exemple, la valeur locale a été retenue pour l’adresse e-mail. Pour le code de récupération, il reste à choisir entre un texte fictif et un masque opaque. Le résultat contiendra six règles._

Vérifiez la colonne **Valeur retenue**, donnez un nom disponible au résultat et cliquez sur **Créer le profil fusionné**. Ce bouton reste désactivé tant qu’un conflit identifié attend une décision. **Annuler** abandonne la comparaison sans écrire de profil. Pour utiliser le résultat, sélectionnez le nouveau nom dans **Profil OCR** après la détection.

> **Profils provenant des versions 1.6 et 1.7** Les anciennes règles automatiques de deux profils créés séparément ne sont pas toujours comparables hors session. Pour en identifier davantage, lancez la comparaison depuis **Détection OCR…** après avoir analysé les captures concernées. Les règles incertaines sont conservées. Si une lecture suivante révèle un conflit, cliquez sur **Choisir…** dans la colonne **Profil**, sélectionnez le remplacement puis cliquez sur **Mettre à jour** pour mémoriser le choix. Vérifiez chaque aperçu avant diffusion.

Les profils enregistrés à partir de la version 1.8 contiennent une empreinte de comparaison des nouvelles règles dans les fichiers chiffrés. Le texte des recherches libres reste inclus dans le profil. Pour partager un résultat fusionné, vérifiez les règles avant de procéder à un [nouvel export protégé](#partage).

<a name="masquer"></a>

## Masquer des informations sensibles

Dans **Paramètres**, choisissez **Annotations et masquage…** pour régler la couleur des prochains masques manuels et OCR. Le noir est utilisé par défaut. Le réglage est local au compte Windows et indépendant des profils partagés.

Pour modifier une zone, sélectionnez-la et laissez **Texte fictif** vide. Choisissez une couleur dans **Palette**, cliquez sur l’échantillon ou saisissez un code comme `#135AAB`. Avec **Pipette**, cliquez sur un pixel de l’image d’origine. La couleur est toujours opaque.

**Tous les masques** applique la couleur aux zones en attente de la capture active. **Couleur sur la session…** conserve les positions individuelles, y compris celles de l’OCR. Les deux commandes laissent les textes fictifs intacts. Les masques déjà intégrés aux PNG ne peuvent plus être modifiés comme des zones.

Pour cacher un identifiant ou une adresse qui revient au même endroit, préparez les zones communes sur une seule capture. Ajustez ensuite les exceptions image par image.

1. Après l’arrêt de la session, cliquez sur **Modifier les captures…**. Sélectionnez une ligne cochée et cliquez sur **Masquer ou remplacer…**.
2. Maintenez le bouton gauche et tracez un rectangle autour de chaque information à cacher. Laissez une marge autour des caractères et gardez le champ **Texte fictif** vide pour obtenir un masque opaque. Agrandissez la fenêtre pour gagner en précision.
3. Un clic droit sur une zone la retire. <kbd>Ctrl + Z</kbd> annule le dernier geste. **Tout effacer** retire les rectangles de l’éditeur. **Annuler** ferme l’éditeur sans retenir les changements.
4. Choisissez **Toute la session** pour reporter ces zones sur toutes les captures, même celles que vous recocherez ensuite. Si des masques ou des textes fictifs existent déjà, l’outil demande confirmation avant de remplacer les ajustements individuels.

[![Deux rectangles opaques tracés dans l’éditeur de masquage](Masquage.png)](Masquage.png)

_Le contour bleu indique la zone active, le vert les autres zones. Ces contours ne figurent pas dans les PNG. Les marges assombries correspondent au recadrage en attente._

### Vérifier et enregistrer

Parcourez les lignes avec les flèches. Si un champ s’est déplacé, ouvrez **Masquer ou remplacer…**, retirez le rectangle concerné, retracez-le puis choisissez **Cette capture**. Pour annuler les zones manuelles d’une session sans OCR, ouvrez une image masquée, choisissez **Tout effacer** puis **Toute la session** et confirmez.

Choisissez **Créer une copie triée** pour enregistrer une nouvelle session, ou **Appliquer le tri** pour remplacer la session avec sauvegarde. Dans les deux cas, les zones sans texte sont recouvertes de la couleur opaque choisie dans `Originaux` et `Annotes`. Les repères sont ensuite redessinés sur les images annotées. Les masques et les textes enregistrés font partie des pixels de ces PNG.

[![Aperçu de la capture recadrée avec deux masques opaques et le repère numéro 3](Apercu-masquage.png)](Apercu-masquage.png)

_Le compteur « Zones sur 9 / 9 » indique que les neuf captures conservées ont des zones en attente. L’aperçu montre le résultat de la ligne sélectionnée._

> **Avant de partager** Les rectangles manuels suivent la position dans l’image avant recadrage. Si les dimensions changent, l’outil ajuste leur taille et leur position en proportion. Pour retrouver les données après un défilement, utilisez la [détection OCR](#ocr). Vérifiez chaque PNG à diffuser. La session initiale ou le dossier `Sauvegarde_…` conserve les données avant masquage.

<a name="remplacer"></a>

## Remplacer les données par du texte fictif

Pour conserver le même nom, la même adresse e-mail ou le même identifiant fictif d’une étape à l’autre, saisissez la valeur une fois et appliquez-la à toute la session. Le traitement se fait sur votre poste.

1. Après l’arrêt de la session, ouvrez **Modifier les captures…**, sélectionnez une capture cochée puis cliquez sur **Masquer ou remplacer…**.
2. Tracez un rectangle qui couvre toute la valeur sensible, marge comprise. Pour réutiliser un rectangle en attente, cliquez dessus ou choisissez son numéro dans la liste des zones. Le contour de la zone active est bleu.
3. Saisissez uniquement la valeur de substitution dans **Texte fictif**. Le menu **Exemples** propose des valeurs modifiables comme `durand.dupont@example.org` et `192.0.2.42`.
4. Choisissez un fond blanc, gris clair ou sombre. Le texte tient sur une ligne et sa taille s’ajuste au rectangle. S’il devient trop petit, raccourcissez-le ou retracez une zone plus large.

[![Éditeur avec deux valeurs de substitution et la première zone active](Remplacement.png)](Remplacement.png)

_Chaque zone possède son propre texte et son propre fond. Videz le champ pour revenir au masque opaque._

### Appliquer les mêmes valeurs à la session

Répétez l’opération pour chaque zone. Vous pouvez mélanger plusieurs textes et des masques opaques sur une même image. Choisissez **Toute la session** pour reporter l’ensemble des zones et de leurs valeurs. Cette commande remplace les réglages individuels après confirmation.

Vérifiez chaque aperçu. Pour corriger une exception, rouvrez la zone concernée, ajustez son texte puis choisissez **Cette capture**. Si le champ s’est déplacé, retirez sa zone par clic droit et retracez-la au bon endroit.

Terminez par **Créer une copie triée** ou **Appliquer le tri**. Les pixels de chaque zone sont recouverts d’un fond opaque avant le dessin du texte dans les deux dossiers PNG. Le CSV ne contient pas les textes saisis. Les repères sont redessinés en dernier dans `Annotes`.

[![Résultat avec deux textes fictifs, un repère et neuf captures conservées](Apercu-remplacement.png)](Apercu-remplacement.png)

_La ligne sélectionnée affiche deux textes fictifs. L’aperçu permet de vérifier qu’aucun caractère initial ne dépasse et que le repère reste lisible._

> **Contrôle avant diffusion** Le remplacement manuel utilise les coordonnées des zones, ajustées en proportion si la taille de l’image change. La [détection OCR](#ocr) permet de chercher les valeurs à différents endroits. Vérifiez les étapes après un défilement ou un changement de fenêtre. La session initiale ou sa sauvegarde conserve les données avant remplacement.

<a name="source"></a>

## Quelle source choisir ?

| Besoin | Choix dans ClickBadge |
| --- | --- |
| Zone de l’écran | Choisissez [Zone de l’écran](#zone) puis **Délimiter…**. Toutes les fenêtres visibles dans le rectangle participent à l’image. |
| Paramètres Windows | Ouvrez la page à documenter, cliquez sur **Actualiser** puis choisissez la fenêtre des Paramètres, qui peut apparaître sous `ApplicationFrameHost` ou `SystemSettings`. ClickBadge sélectionne **Fenêtre entière**. Vérifiez l’aperçu puis démarrez et revenez dans cette même fenêtre. |
| Onglet web | Activez l’onglet voulu dans son navigateur. Sélectionnez sa fenêtre puis **Onglet actif uniquement**. L’outil identifie l’onglet actif au moment de l’aperçu par l’accessibilité Windows et recadre la fenêtre sur la partie visible de la page. Pour choisir un autre onglet, arrêtez la session et refaites l’aperçu. Le changement d’onglet détecté met la capture en pause. |
| Navigateur entier | Choisissez **Fenêtre entière**. Les onglets, les favoris et la barre d’adresse visibles font partie de l’image. Vous pouvez passer d’un onglet à l’autre dans cette fenêtre. Les autres fenêtres du navigateur ne sont pas incluses. |
| Explorateur de fichiers de Windows 11 | Ouvrez le dossier souhaité. Sélectionnez sa fenêtre, choisissez **Onglet actif uniquement** puis cliquez sur **Vérifier l’aperçu**. La liste des fichiers doit apparaître seule. Pour montrer le chemin, les volets ou naviguer entre plusieurs onglets, choisissez **Fenêtre entière**. |
| Notepad++ | Pour ne montrer que l’éditeur, choisissez **Onglet actif uniquement** avec la barre d’onglets visible et une seule vue d’édition. Affichez le document avant de vérifier l’aperçu. Pour montrer les barres et passer d’un fichier à l’autre, choisissez **Fenêtre entière**. |
| Windows Terminal | Pour utiliser **Onglet actif uniquement**, affichez la barre d’onglets et ouvrez un onglet sans partage en volets. Vérifiez le cadrage sur un exemple sans information sensible. Si l’onglet ne peut pas être identifié, choisissez **Fenêtre entière** après avoir contrôlé les éléments visibles. Le cadrage dépend des contrôles d’accessibilité exposés par Windows Terminal. |
| Citrix ou RDP | Affichez la session en mode fenêtré sur un seul écran. Dans **Fenêtre entière**, sélectionnez le titre de la session connectée. Un bureau distant est enregistré comme une seule fenêtre locale. Une application Citrix publiée dans sa propre fenêtre peut être choisie séparément si elle apparaît dans la liste. |

<a name="explorateur"></a>

### Parcourir des dossiers dans un même onglet

Cliquez sur **Démarrer** puis revenez dans l’onglet choisi. Vous pouvez ouvrir un sous-dossier dans ce même onglet. Pour un repère ou un clic, placez le pointeur dans la liste des fichiers. Les clics dans le volet de navigation ou la barre d’adresse sont exclus.

La barre d’onglets, le chemin, le volet de navigation et la barre d’état restent hors champ. Les noms de fichiers et les colonnes affichées restent visibles. Vérifiez-les avant diffusion.

Si Windows ne permet pas d’identifier la liste ou l’onglet, ClickBadge bloque la capture. Essayez un dossier standard. Le passage à la fenêtre entière reste un choix manuel.

[![Liste de fichiers de démonstration et menu du clic droit dans l’Explorateur](Onglet-Explorateur.png)](Onglet-Explorateur.png)

_Onglet de l’Explorateur de Windows 11. Le repère 4 indique le clic droit dans la liste des fichiers._

### Que se passe-t-il si la fenêtre change de taille ?

En mode **Fenêtre entière**, la session continue. Attendez la fin du redimensionnement avant de cliquer. Si une action a eu lieu pendant le changement de taille, contrôlez la dernière image et répétez l’action au besoin.

En mode **Onglet actif uniquement**, ClickBadge mesure à nouveau le contenu du même onglet une fois la fenêtre stabilisée. La session et la numérotation continuent. Attendez la fin du redimensionnement avant un clic ou une capture. Si l’onglet change ou si le contenu ne peut plus être identifié, la capture se met en pause.

<a name="zone"></a>

### Capturer une zone de l’écran

1. Dans **Mode**, choisissez **Zone de l’écran** puis cliquez sur **Délimiter…**. ClickBadge se masque.
2. Maintenez le bouton gauche, tracez le rectangle puis relâchez. <kbd>Échap</kbd> ou un clic droit annule la sélection.
3. Vérifiez l’aperçu. Pour corriger le cadre, cliquez à nouveau sur **Délimiter…**. Pour actualiser l’image du même rectangle, cliquez sur **Vérifier l’aperçu**.
4. Cliquez sur **Démarrer**. ClickBadge se réduit. Les raccourcis fonctionnent quelle que soit la fenêtre active. Les clics automatiques et les repères sont limités au rectangle.
5. Terminez avec <kbd>Alt + F</kbd> ou votre raccourci d’arrêt.

[![Aperçu de la zone commune à deux fenêtres de démonstration turquoise et orange](Zone-ecran.png)](Zone-ecran.png)

_Le cadre fixe de 420 × 256 pixels montre uniquement la partie visible de chaque fenêtre dans la sélection._

> **Confidentialité** Le cadre reste fixe quand une fenêtre bouge. Notifications, menus et autres applications visibles à cet endroit peuvent apparaître sur l’image. Masquez les informations confidentielles avant de démarrer. Les associations automatiques par site et application ne sont pas utilisées dans ce mode. Contrôlez le profil OCR après la session.

Après un clic droit, laissez le menu ouvert un instant. Seule sa partie visible dans la zone est enregistrée. Si vous modifiez la disposition des écrans, arrêtez la session et redéfinissez la zone.

<a name="menus"></a>

### Clic droit et menus contextuels

Activez **Capturer les clics gauche et droit**. Dans Notepad++ ou l’Explorateur, cliquez avec le bouton droit et laissez le menu ouvert jusqu’à l’enregistrement de l’image. Le menu est ajouté à la capture du clic droit. L’option **Ajouter le résultat après 1 seconde** est facultative.

Si le menu dépasse du cadre, l’image peut s’agrandir. Un fond neutre remplit les zones autour du menu. Vérifiez le cadrage et les masques avant diffusion. Si le menu disparaît trop vite ou si Windows ne permet pas de le capturer, seule l’image du clic peut être disponible.

[![Onglet Notepad++ avec le repère 4 et son menu contextuel sur fond neutre](Menu-NotepadPlus.png)](Menu-NotepadPlus.png)

_Notepad++ en mode onglet. Le repère 4 marque la position du clic droit. Le menu dépasse de la zone d’édition._

En mode **Onglet actif uniquement**, un changement d’onglet détecté met la capture en pause. Revenez sur l’onglet initial et reprenez la session. Pour enregistrer un autre onglet, arrêtez la session et vérifiez le nouvel aperçu.

> **Conseil pour les données sensibles** Utilisez une fenêtre dédiée avec un seul onglet. Le mode onglet recadre une image de la fenêtre en mémoire. Il ne garantit pas une isolation entre onglets en cas de basculement très rapide. Évitez les vues scindées et fermez les panneaux latéraux.

<a name="touches"></a>

## Raccourcis pendant la démonstration

Dans le volet latéral, **survolez une combinaison de touches ou son libellé** sans cliquer. L’infobulle indique le raccourci enregistré et explique son action. Si la liste est masquée, agrandissez la fenêtre de ClickBadge pour la retrouver.

En mode fenêtre ou onglet, gardez la fenêtre à capturer au premier plan. En mode zone, les raccourcis sont actifs dans toutes les applications. Les quatre raccourcis par défaut fonctionnent, **que l’option « Capturer les clics gauche et droit » soit activée ou désactivée**.

- <kbd>Alt + Q</kbd> pour capturer la zone (fenêtre, onglet ou rectangle à l’écran).
- <kbd>Alt + Z</kbd> pour capturer la zone (fenêtre, onglet ou rectangle à l’écran) en marquant l’emplacement de la souris.
- <kbd>Alt + D</kbd> pour suspendre les captures pendant une saisie confidentielle.
- <kbd>Alt + F</kbd> pour terminer la session.

Avec <kbd>Alt + Q</kbd>, vous obtenez une image sans repère. Avec <kbd>Alt + Z</kbd>, placez d’abord la souris sur l’élément à montrer, par exemple le bouton **Valider mes coordonnées**, sans cliquer. Un cercle numéroté indique sa position dans la copie annotée.

En mode **Onglet actif uniquement**, ces deux raccourcis capturent la partie visible du contenu de l’onglet. Pour <kbd>Alt + Z</kbd>, gardez le pointeur dans cette zone.

> **Saisie confidentielle** Après avoir appuyé sur <kbd>Alt + D</kbd>, vérifiez que ClickBadge affiche **En pause** avant de saisir les données. Une fois les informations confidentielles hors de vue, remettez la fenêtre à capturer au premier plan et appuyez de nouveau sur <kbd>Alt + D</kbd> pour reprendre les captures.

> **Priorité aux commandes de capture** Lorsque la fenêtre choisie est au premier plan, les raccourcis de ClickBadge prennent la place des commandes habituelles. Dans un navigateur, <kbd>Alt + D</kbd> commande la pause au lieu de sélectionner la barre d’adresse. <kbd>Alt + F</kbd> arrête la session et peut donc empêcher l’ouverture du menu. Si votre parcours utilise ces commandes, modifiez les raccourcis avant de commencer.

En pause, seuls les raccourcis de reprise et d’arrêt restent actifs dans ClickBadge. Les images déjà enregistrées sont conservées après l’arrêt. En cas de doute, notamment en session distante, utilisez les boutons **Pause**, **Reprendre** ou **Arrêter** dans ClickBadge.

### Personnaliser les quatre commandes

1. Hors session, ouvrez **Paramètres** puis **Raccourcis clavier…**.
2. Cliquez sur la combinaison à modifier. Maintenez <kbd>Ctrl</kbd>, <kbd>Alt</kbd> ou <kbd>Alt Gr</kbd> et appuyez sur une lettre de A à Z. Les combinaisons avec Maj sont refusées. <kbd>Échap</kbd> annule la saisie.
3. En cas de doublon, modifiez une des deux lignes en rouge. Pour permuter deux commandes, terminez les deux modifications avant de valider.
4. Cliquez sur **Enregistrer**. Le volet latéral affiche les nouveaux choix. Ils sont conservés pour votre compte Windows.

La mise à jour conserve toute configuration déjà enregistrée. Pour adopter les quatre raccourcis par défaut, cliquez sur **Rétablir les raccourcis par défaut** puis sur **Enregistrer**.

[![Page des raccourcis clavier avec les quatre combinaisons par défaut](Raccourcis.png)](Raccourcis.png)

_Le crayon permet de saisir une nouvelle combinaison pour la commande correspondante._

ClickBadge vérifie la disponibilité des raccourcis auprès de Windows à l’enregistrement puis au démarrage de la session. Si une touche est indisponible, choisissez une autre combinaison. Ce contrôle ne détecte pas les commandes internes de chaque application. Windows traite <kbd>Alt Gr</kbd> comme <kbd>Ctrl + Alt</kbd> pour ces raccourcis. Évitez les touches qui vous servent à saisir un caractère spécial.

<a name="sortie"></a>

## Retrouver les fichiers

Par défaut, chaque session se trouve sous `Captures`, à côté de l’exécutable. Pour choisir un autre emplacement, cliquez sur **Dossier…** avant de démarrer. Privilégiez un dossier local hors synchronisation.

- **Originaux** conserve les PNG sans repère.
- **Annotes** contient les mêmes images avec un repère pour les clics et les captures avec repère. Les images de résultat et les captures manuelles restent sans repère.
- **Etapes.csv** indique le numéro, l’heure locale d’enregistrement, l’action, les coordonnées du repère en pixels depuis le coin supérieur gauche et la taille de l’image.
- **Source.cgsrc** apparaît lorsque des associations sont configurées pour cette application ou que la reconnaissance du site est activée. Ce fichier chiffré conserve des empreintes de la source pour la sélection OCR. Conservez-le dans la session pour retrouver cette sélection.
- **Profils.cgsel** est créé dans la session de sortie si une capture conservée comporte un choix manuel, y compris **Sans profil**. Ce fichier chiffré est lié au compte Windows et au contenu de `Etapes.csv`. Il ne contient pas les règles. Si le fichier est illisible ou si le CSV a été modifié, contrôlez les profils proposés avant de préparer les remplacements.

Le numéro du repère correspond au numéro du fichier. Après la prise de vues, le [tri](#tri) permet de supprimer les étapes superflues et de numéroter les images sans clic. Vérifiez et expurgez les copies avant toute diffusion. Protégez également les originaux.

<a name="aide"></a>

## Conseils et dépannage

- **Un clic manque ou le menu a déjà changé.** L’outil détecte les clics gauche et droit dans la fenêtre cible active ou dans le rectangle sélectionné en mode zone. Un clic très bref ou intervenant pendant le traitement d’une image peut être manqué. Espacez les actions de deux secondes. Pour un parcours précis, désactivez les clics automatiques et utilisez la capture avec repère avant l’action, puis la capture manuelle après.
- **Le résultat apparaît tard.** La capture complémentaire est programmée environ une seconde après l’enregistrement du clic. Un nouveau clic ou la perte du premier plan peut l’annuler. Utilisez la capture manuelle pour les chargements longs.
- **Onglet introuvable.** Réessayez sans panneau latéral. Si le navigateur n’expose pas l’onglet et les limites de la page, détachez cet onglet dans une fenêtre dédiée et sélectionnez **Fenêtre entière**. Vérifiez les informations visibles dans les barres du navigateur.
- **La source a changé.** En mode **Fenêtre entière**, la capture suit la même fenêtre après déplacement, agrandissement ou restauration. Après un changement de taille, attendez que la fenêtre soit stable avant de cliquer. En mode onglet, attendez que le cadrage se soit adapté avant de poursuivre. Si la fenêtre a été fermée puis rouverte, arrêtez la session, actualisez la liste et refaites l’aperçu.
- **Image noire, vide ou protégée.** Arrêtez la capture. Une politique Citrix ou de bureau distant peut l’interdire. Demandez à l’équipe compétente un environnement de démonstration autorisé. Respectez les protections en place.
- **Exécution bloquée.** L’application est portable et non signée. Si les règles du poste la bloquent, soumettez le code source du dossier `src` à votre équipe informatique pour validation.

### Fonctionnement hors ligne

ClickBadge, le guide et la page d’exercice utilisent les ressources locales du poste. L’OCR nécessite une langue de reconnaissance déjà installée dans Windows. Le site ou le bureau distant que vous choisissez de capturer peut demander sa propre connexion. Les captures et les sauvegardes restent lisibles sur disque. Utilisez un dossier local protégé, hors synchronisation.

Pour ouvrir une session, choisissez un dossier sans lien ni jonction. Le fichier `Etapes.csv` est limité à 16 Mio et chaque PNG à 256 Mio et 64 millions de pixels.

<a name="licence"></a>

### Consulter la licence

Dans **Paramètres → À propos**, choisissez **Licence GPL v3**. Le texte intégral est disponible hors ligne. Utilisez **Retour** ou <kbd>Échap</kbd> pour revenir aux paramètres.

ClickBadge est un logiciel libre distribué sous la licence publique générale GNU version 3 uniquement (`GPL-3.0-only`), sans garantie dans les limites prévues par la loi. Le fichier `LICENSE` accompagne les sources et l’exécutable.

[![Paramètres de ClickBadge affichant le texte de la licence GNU GPL v3](Licence.png)](Licence.png)

_Le texte de la licence est intégré à ClickBadge._

---

ClickBadge 1.51.0 · © 2026 lambda-it-mu · Windows 11 x64 avec .NET Framework 4.8 · Aucune installation ni extension requise. L’outil ne transmet pas les fichiers, n’enregistre pas les touches saisies et ne produit pas de vidéo. Le mode fenêtre utilise Windows Graphics Capture. Les captures sont enregistrées en clair.
