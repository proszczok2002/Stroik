# Stroik 1.32

- Stroik intègre un nouvel étalonnage d’usine du diapason couvrant les 88 notes de A0 à C8. Le volume et les harmoniques sont réglés pour chaque note. Les étalonnages personnalisés restent prioritaires.
- Lorsqu’une note forte ou une paire de notes dépasse la plage du signal, Stroik baisse le niveau de l’ensemble. L’équilibre des notes et de leurs harmoniques est préservé sans écrêtage des crêtes.
- Le paquet Windows comprend l’étalonneur 1.0.4 avec le même étalonnage d’usine et la même protection contre l’écrêtage.

## Stroik 1.31

- L’accordage du piano peut suivre l’ordre ascendant ou partir du centre par quintes ou avec un intervalle personnalisé de 1 à 87 demi-tons. Le parcours par quintes passe par tous les demi-tons, d’abord vers la gauche, puis vers la droite. Il commence à G4 pour 85 touches et à A4 pour 88 touches.
- Le contrôle de la consonance propose la désactivation, la quinte, l’octave, une suite de tierce majeure, quarte, quinte et octave, ou des notes séparées par des virgules. Le réglage par défaut depuis le centre est la quinte.
- Le curseur Volume de la parole règle les annonces de Stroik de 0 à 100 %. À 0 %, elles sont muettes et le mode hybride passe à la suite sans attendre la synthèse vocale.
- Le paquet Windows inclut l’étalonneur 1.0.3.

## Stroik 1.30

- Dans la vue débutant, appuyez sur **Tab** pour atteindre les conseils sur la méthode d’accordage ou l’instrument sélectionné. NVDA lit la ligne du curseur et la **flèche bas** passe à la ligne suivante. **Inser+A** lance la lecture continue dans la disposition « ordinateur portable » de NVDA.
- Stroik conserve la sélection manuelle lorsque vous revenez au champ de conseils. Le paquet Windows inclut l’étalonneur 1.0.3.

## Stroik 1.29

- Dans les **Paramètres**, choisissez **Ouvrir l’étalonneur**. Stroik lance `Stroik-Kalibrator.exe` depuis son propre dossier. Si le fichier est absent, Stroik propose de le télécharger.
- Lancé depuis Stroik, l’étalonneur charge l’étalonnage actif du diapason ou le préréglage d’usine intégré pour 71 notes. **Appliquer dans Stroik** transmet les modifications à l’accordeur et ferme la fenêtre de l’étalonneur. Pour conserver aussi un fichier JSON séparé, enregistrez-le d’abord avec **Ctrl+S**. **Ctrl+O** ouvre un fichier d’étalonnage.
- L’étalonneur 1.0.3 reprend l’apparence de Stroik. Choisissez **Comme dans Stroik**, **Clair** ou **Sombre**. Le thème est enregistré dans le dossier du programme, séparément des fichiers d’étalonnage.

## Stroik 1.28

- Dans la liste des notes, Ctrl+Haut descend d’une octave et Ctrl+Bas monte. I ou S choisit la note diésée suivante, avec Maj la précédente.
- La vue classique affiche un nom de note court et moins de commandes. La vue débutant garde la liste des octaves, la position des touches et les boutons Alt+N et Ctrl+Maj+N. Le champ de fréquence donne un exemple de saisie directe, 435.
- Le mode visuel affiche les cordes et mécaniques de l’ukulélé, de la guitare, de la basse et du violon. Les deux accords d’ukulélé indiquent le sens de rotation sur la tête représentée. La corde et sa mécanique reprennent les couleurs du clavier.
- L’aide explique aussi où trouver les chevilles du piano droit et du piano à queue et les mécaniques de l’ukulélé représenté.

## Stroik 1.27

- Les nouveaux profils démarrent en mode hybride avec haut-parleurs. Un plan de piano ascendant commence à A0. Stroik conserve les réglages précédents.
- Choisissez les cents, les hertz ou les deux dans l’ordre voulu. La quinte peut être vérifiée à chaque cinquième position du plan.
- Le diapason dispose d’un étalonnage d’usine pour 71 notes et d’harmoniques supérieures plus douces dans les graves. Deux coups brefs séparés par un silence font avancer en mode diapason.
- Le commutateur indique si le profil mesuré est actif. Le retour à l’accord standard conserve les mesures.
- L’étalonneur Windows 1.0.2 propose une lecture automatique et un réglage des harmoniques supérieures des graves. Ctrl+O ouvre le JSON et Ctrl+S enregistre dans le même fichier. Les deux éditions lisent les anciens et les nouveaux fichiers.
- Saisissez une note comme C4 dans la liste. Ctrl+Haut/Bas change d’octave. Alt+M commande le microphone.

- Pour un premier téléchargement, choisissez le ZIP Windows complet. Extrayez-le dans un dossier pour obtenir ensemble Stroik.exe, Stroik-Kalibrator.exe, les guides et les sommes de contrôle.
- Si le calibrateur manque ou doit être mis à jour, Stroik propose son téléchargement au démarrage. Après un refus, la même proposition ne revient pas. Dans les paramètres, vous pouvez désactiver la vérification au démarrage et la lancer manuellement.
- Après confirmation, Stroik contrôle la taille, le SHA-256 et la version, puis enregistre le calibrateur à côté de son EXE. Le calibrateur 1.0.1 affiche sa version dans le titre de la fenêtre.

- Stroik enregistre ses réglages dans `Stroik.settings.json`, à côté de `Stroik.exe`. Les journaux, les fichiers de mise à jour et la bibliothèque NVDA sont dans `Stroik-data`. Copiez tout le dossier pour déplacer le logiciel avec ses données.
- Au premier lancement, Stroik conserve le profil, le relevé de l’instrument et le calibrage du diapason. Il sauvegarde `%LOCALAPPDATA%\Stroik` dans `Stroik-data\migracja-*`. Les réglages présents à côté de l’EXE sont prioritaires. Une fois la copie vérifiée, Stroik supprime l’ancien dossier.
- Extrayez le ZIP dans un dossier accessible en écriture. Si un fichier est verrouillé ou que l’accès est refusé, Stroik conserve les données sources restantes et réessaie au prochain lancement.
- Si l’ancien fichier de réglages est temporairement verrouillé, Stroik attend avant de créer un profil. Une fois le fichier déverrouillé, les réglages existants sont repris au prochain lancement.

- En hybride haut-parleurs, activez l’option des deux frappes. Après un résultat juste, la référence reste silencieuse pour le geste. Sans geste, elle répète la même note. Si la note est fausse, la pause configurée de 0–60 secondes s’applique.
- La4 = 440 Hz est la référence habituelle des pianos d’après-guerre. Les instruments d’avant-guerre peuvent être conçus pour un diapason plus bas. Faites examiner un vieux piano avant de relever son diapason.
- Dans **Relevé de l’accord**, choisissez octave, note et 1–10 frappes. Lancez le relevé. Laissez chaque note s’éteindre et attendez le message. La fréquence moyenne en hertz est associée à la note choisie. Passez à la suivante par liste, bouton ou deux frappes après l’enregistrement. Terminer arrête le micro. Ctrl+S exporte le JSON. Activez le relevé pour la mesure et la référence. Les notes absentes gardent l’accord standard. Le fichier est commun aux deux plateformes.
- Le calibrateur Windows réunit 88 notes dans une liste, avec harmoniques 0–200 % et volume 0–150 % par note. 100 % correspond au réglage initial de Stroik. Alt+U joue, Ctrl+S exporte en JSON. Ouvrez ce fichier dans les paramètres Stroik sur les deux plateformes pour ajuster timbre et niveau.
- Volumes séparés du diapason et du retour micro dans les paramètres. Windows présente aussi deux sessions actives dans le mixeur système. La sortie audio par défaut est utilisée. Écoutez le retour micro au casque.

- Le la de contre-octave reçoit le même soutien harmonique que les notes inférieures. Les deux plateformes utilisent le même timbre sans transposition. L’audibilité du grave dépend des haut-parleurs.
- L’hybride classique démarre immédiatement sans tutoriel. En vue débutant, les conseils sont lus avant la référence. Le comportement Windows est conservé et ajouté à Android.
- La pause après résultat accepte 0–60 secondes, dont 1 et 2. À 0, la référence reprend dès la fin réelle de la parole. Nouvelle valeur par défaut : 0 ; les pauses Windows enregistrées sont conservées. Android propose un curseur et la saisie numérique.
- Android masque les positions dans la liste classique. Ajout des descriptions des méthodes pour débutants et du choix des touches noires avec gauche/droite. La synthèse de l’application lit résultats et tutoriels même avec TalkBack pour connaître la fin de parole ; TalkBack gère la navigation.

Accordeur Windows accessible aux musiciens aveugles, malvoyants et voyants.
Langue et thème sombre se choisissent dans les paramètres. Langues : Polski,
English, Deutsch, Русский, Français, Español. Le choix est conservé dans les profils JSON.

## Méthodes

- Diapason : référence pour accorder à l’oreille, manuelle ou automatique.
- Électronique : activez le microphone, jouez une note et étouffez-la.
  Le résultat indique le sens et l’écart.
- Hybride sur haut-parleurs : référence et microphone alternent. Après le résultat,
  le diapason attend la fin de la parole et une pause réglable de 0–60 secondes
  (0 par défaut). En vue débutant, les conseils sont lus avant la référence.
- Hybride au casque : référence et microphone simultanés. Activez le retour
  uniquement au casque pour éviter la rétroaction acoustique.

## Utilisation

Alt+N ou Ctrl+N sélectionne la note suivante du plan, avec Maj la précédente.
Dans la liste, haut/bas choisissent les touches blanches, gauche/droite uniquement
les noires. I/S sélectionnent les notes altérées. Alt+U frappe une fois en manuel
ou met en pause/reprend l’automatisme. Les champs numériques acceptent point et
virgule ; haut/bas change leur valeur. Ctrl+S enregistre un profil, Ctrl+Q ferme.
F1 ouvre les conseils accessibles au clavier. La vue classique reste concise ;
la vue débutant comprend les explications et la position des touches.

En mode diapason, seule la case des deux frappes commande le microphone.
Un silence initial est nécessaire ; la référence ne compte pas comme geste.
Avec cette option, l’intervalle automatique est d’au moins 6,5 secondes.
NVDA 2024.1 ou ultérieur signale la fin des conseils initiaux ; l’état de parole
exige NVDA 2026.3. Les autres lecteurs disposent d’un bouton pour démarrer après
les conseils. Bibliothèque LGPL : THIRD_PARTY_NOTICES.md.

## Instruments et mesure

Piano, guitare, ukulélé, violon, basse et mode chromatique sont disponibles.
Pour le piano, l’ordre peut être ascendant ou partir du centre, d’abord vers
la gauche, puis vers la droite. Avec 85 touches, le départ est sol4. Avec 88 touches,
c’est la4. L’ordre par quintes couvre sept demi-tons de chaque côté et l’ordre
personnalisé accepte de 1 à 87 demi-tons. Les demi-tons intermédiaires sont inclus.

La vérification de la consonance propose une quinte, une octave, une série
tierce majeure, quarte, quinte et octave, des notes personnalisées ou la désactivation.
L’ordre depuis le centre sélectionne les quintes par défaut. La saisie `c4,g4,a4`
vérifie successivement do4–sol4 et do4–la4. La mesure simultanée est expérimentale,
car une harmonique peut imiter une seconde note. Vérifiez aussi séparément.
Les quintes tempérées peuvent battre et le piano peut exiger des octaves étirées.

Le volume des annonces de Stroik se règle de 0 à 100 % dans les paramètres.
À 0 %, le mode hybride passe outre l’attente de la synthèse vocale.

Des frappes trop faibles ou fortes faussent les mesures. Jouez régulièrement,
évitez la saturation, réglez la sensibilité. 440 Hz est la norme ; faites examiner
un instrument ancien avant d’augmenter la tension. Corrigez le microphone
uniquement avec une référence connue. Le son n’est pas enregistré. Des harmoniques
soutiennent les notes graves ; les petits haut-parleurs restent limités.
Rouge signifie désaccordé, vert dans la tolérance ; le texte reste disponible.

## Profils, mises à jour et projet

JSON conserve méthode, instrument, note, langue, thème et options de mise à jour.
La vérification automatique peut être désactivée et son intervalle réglé.
Les nouvelles versions affichent les modifications ; le téléchargement est vérifié
par SHA-256. Le fichier EXE est remplacé et l’application redémarre.
Conservez le programme dans un dossier accessible en écriture.

Réalisé par Proszczok avec Codex. Idée originale : Witold. Licence MIT.

https://github.com/proszczok2002/Stroik · https://proszczok.pl/

Soutenir : https://paypal.me/proszczok · https://revolut.me/r_rosiejka

[Android](android/README.fr.md) · [English](README.en.md) · [Polski](README.md)
