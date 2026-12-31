# ClickBadge — Historique des versions

## 1.51.0

- « Texte… → Gérer → Historique des imports… » permet de prévisualiser et d’annuler jusqu’à 20 imports successifs de styles d’annotations textuelles. L’annulation disponible dans la version 1.50.0 est reprise à l’ouverture.
- L’aperçu regroupe les changements par style. Les légendes existantes gardent leur apparence et les imports indépendants d’une retouche manuelle restent disponibles.

## 1.50.0

- Dans « Texte… → Gérer », vous pouvez prévisualiser puis annuler le dernier import de styles d’annotations textuelles, même après redémarrage. Les styles remplacés sont restaurés et les ajouts, copies comprises, sont supprimés.
- Les légendes existantes gardent leur apparence. Modifier, renommer ou supprimer un style concerné désactive l’annulation de cet import.

## 1.49.0

- Dans les paramètres, vous pouvez définir séparément l’action proposée en cas de conflit à l’import de styles d’annotations textuelles et de styles de repères.
- Pour les textes, le choix initial reste « Créer une copie ». Vous pouvez aussi choisir « Conserver » ou « Remplacer ». Les exceptions choisies dans l’aperçu restent limitées à l’import en cours.

## 1.48.0

- L’éditeur de texte permet de partager une sélection de styles d’annotations dans un fichier `.cbtextstyles`. Seuls les noms et la mise en forme y figurent.
- L’import affiche les styles côte à côte en cas de conflit. Il propose de créer une copie, de conserver le style local ou de le remplacer. Un choix commun reste modifiable par ligne.
- Les styles importés sont disponibles pour les prochaines sessions sans changer les légendes existantes.

## 1.47.0

- L’éditeur de texte permet d’enregistrer des styles d’annotations et de les réutiliser d’une session à l’autre.
- La mise en forme s’applique uniquement à la légende active. Son texte et ses positions sont préservés.
- Les styles peuvent être mis à jour, renommés ou supprimés sans modifier les sessions enregistrées.
- La cible d’une flèche désactivée reste mémorisée dans la session tant qu’elle se trouve dans le cadre.

## 1.46.0

- Chaque capture peut porter plusieurs légendes avec police, taille, couleurs, fond, bordure et flèche personnalisables.
- Le texte apparaît uniquement dans les PNG annotés. Les légendes restent modifiables dans la session et suivent le tri et le recadrage.
- Un avertissement signale un recadrage qui exclut une légende ou la pointe d’une flèche.

## 1.45.0

- Un titre facultatif peut être affecté à une ou plusieurs captures et conservé dans les deux PNG et dans Etapes.csv.
- Le retrait des titres et des champs texte, EXIF et date des PNG s’applique à toute la session de sortie.

## 1.44.0

- Chaque profil OCR peut choisir une langue de reconnaissance Windows ou suivre le réglage général.
- Les sessions multisites utilisent la langue du profil de chaque capture. Après un changement de profil, seules les images dont la langue change sont relues.
- La langue est conservée à la duplication et au partage. Si elle est indisponible sur le poste, ClickBadge signale le repli vers le réglage général.

## 1.43.0

- Dans les paramètres, choisissez la langue de reconnaissance OCR parmi celles installées dans Windows, indépendamment de la langue de l’interface.
- Le mode automatique privilégie le français, puis l’anglais, puis une autre langue disponible. Si la langue choisie devient indisponible, ClickBadge signale le repli et conserve la préférence.
- La fenêtre de détection et `-check` indiquent la langue utilisée.

## 1.42.0

- L’interface, l’aide et le diagnostic sont disponibles en espagnol d’Espagne, en allemand d’Allemagne et en portugais du Portugal.
- Le mode Windows reconnaît les variantes régionales des cinq langues. Le choix manuel reste prioritaire.
- Les guides illustrés, les pages d’exercice hors ligne et les README permettent de passer d’une langue à l’autre.

## 1.41.0

- Dans les paramètres, choisissez la langue de Windows, le français ou l’anglais américain. Le choix reste associé au compte Windows et s’applique aussi à l’aide et au diagnostic en ligne de commande.
- Les guides illustrés et les pages d’exercice sont disponibles hors ligne dans les deux langues.
- La langue de l’interface est indépendante de la reconnaissance OCR. Les profils, les styles et les sessions restent utilisables dans les deux langues.

## 1.40.0

- Le logo de ClickBadge apparaît dans l’Explorateur de fichiers, les barres de titre et la barre des tâches Windows. L’icône s’adapte à dix tailles, de 16 à 256 pixels.
- Le README et le guide utilisateur affichent le même logo, y compris hors ligne.

## 1.39.0

- La commande `ClickBadge.exe -check` vérifie onze prérequis locaux et propose des actions correctives. Son code de retour indique la gravité des anomalies.
- Les commandes `-version` et `-help` affichent la version et l’aide sans ouvrir l’interface graphique.

## 1.38.0

- L’historique permet d’annuler plusieurs imports successifs de styles de repères, du plus récent au plus ancien. Il conserve jusqu’à 20 imports après redémarrage.
- L’aperçu indique les styles concernés avant confirmation de l’annulation.

## 1.37.0

- L’annulation du dernier import de styles restaure les styles remplacés et supprime les styles ajoutés.

## 1.36.0

- Les paramètres permettent de choisir la décision proposée par défaut en cas de conflit à l’import de styles de repères.

## 1.35.0

- Une même décision peut s’appliquer à tous les conflits d’un import. Chaque choix reste modifiable individuellement avant validation.

## 1.34.0

- Lorsque deux styles portent le même nom, l’aperçu permet de les comparer et de conserver le style existant, de le remplacer ou de créer une copie.

## 1.33.0

- L’export et l’import de fichiers `.cbstyles` permettent de partager les styles de repères sélectionnés, sans inclure les captures ni les profils OCR.

## 1.32.0

- Les styles de repères peuvent être enregistrés dans une bibliothèque locale et réutilisés d’une session à l’autre.

## 1.31.0

- Le style des repères peut être personnalisé sur une ou plusieurs captures sans modifier les autres images de la session.

## 1.30.0

- Le cercle, la pastille et le numéro des repères sont personnalisables. La couleur du numéro peut être choisie automatiquement pour faciliter la lecture.

## 1.29.0

- La couleur des masques opaques est personnalisable. Une même couleur peut être appliquée aux zones masquées de toute une session.

## 1.28.0

- L’option « Mot entier uniquement » limite les recherches OCR aux mots complets. Elle peut être combinée avec « Respecter la casse ».

## 1.27.0

- L’option « Respecter la casse » distingue les majuscules des minuscules dans les recherches et les règles OCR littérales. Elle est désactivée par défaut.

## 1.26.0

- ClickBadge permet de capturer une fenêtre, un onglet ou une zone de l’écran, de numéroter les clics, de trier les captures et de les recadrer.
- Les masques, les textes fictifs et les profils OCR locaux permettent de préparer les images avant diffusion.
- Les sessions, les réglages et les profils OCR de Capture Guide restent utilisables.
