# Stroik Android 1.14

- Stroik intègre un nouvel étalonnage d’usine du diapason couvrant les 88 notes de A0 à C8. Le volume et les harmoniques sont réglés pour chaque note. Les étalonnages personnalisés restent prioritaires.
- Lorsqu’une note forte ou une paire de notes dépasse la plage du signal, Stroik baisse le niveau de l’ensemble. L’équilibre des notes et de leurs harmoniques est préservé sans écrêtage des crêtes.

## 1.12

- Les actions d’accessibilité et les touches fléchées déplacent le curseur d’une seule note dans les deux sens, suivant l’ordre d’accord choisi.

- Les nouveaux profils démarrent en mode hybride avec haut-parleurs. Un plan de piano ascendant commence à A0. Stroik conserve les réglages précédents.
- Choisissez les cents, les hertz ou les deux dans l’ordre voulu. La quinte peut être vérifiée à chaque cinquième position du plan.
- Le diapason dispose d’un étalonnage d’usine pour 71 notes et d’harmoniques supérieures plus douces dans les graves. Deux coups brefs séparés par un silence font avancer en mode diapason.
- Le commutateur indique si le profil mesuré est actif. Le retour à l’accord standard conserve les mesures.
- L’étalonneur Windows 1.0.2 propose une lecture automatique et un réglage des harmoniques supérieures des graves. Ctrl+O ouvre le JSON et Ctrl+S enregistre dans le même fichier. Les deux éditions lisent les anciens et les nouveaux fichiers.
- Le curseur accepte un nom comme C4 et propose des actions TalkBack pour changer d’octave. Avec « Garder l’écran allumé », éteindre l’écran avec le bouton coupe les annonces de résultat. Si l’option est désactivée, les résultats restent audibles écran éteint.

- En hybride haut-parleurs, activez l’option des deux frappes. Après un résultat juste, la référence reste silencieuse pour le geste. Sans geste, elle répète la même note. Si la note est fausse, la pause configurée de 0–60 secondes s’applique.
- La4 = 440 Hz est la référence habituelle des pianos d’après-guerre. Les instruments d’avant-guerre peuvent être conçus pour un diapason plus bas. Faites examiner un vieux piano avant de relever son diapason.
- Dans **Relevé de l’accord**, choisissez octave, note et 1–10 frappes. Lancez le relevé. Laissez chaque note s’éteindre et attendez le message. La fréquence moyenne en hertz est associée à la note choisie. Passez à la suivante par liste, bouton ou deux frappes après l’enregistrement. Terminer arrête le micro. Ctrl+S exporte le JSON. Activez le relevé pour la mesure et la référence. Les notes absentes gardent l’accord standard. Le fichier est commun aux deux plateformes.
- Le calibrateur Windows réunit 88 notes dans une liste, avec harmoniques 0–200 % et volume 0–150 % par note. 100 % correspond au réglage initial de Stroik. Alt+U joue, Ctrl+S exporte en JSON. Ouvrez ce fichier dans les paramètres Stroik sur les deux plateformes pour ajuster timbre et niveau.
- Volumes séparés du diapason et du retour micro dans les paramètres. Windows présente aussi deux sessions actives dans le mixeur système. La sortie audio par défaut est utilisée. Écoutez le retour micro au casque.

- Le la de contre-octave reçoit le même soutien harmonique que les notes inférieures. Les deux plateformes utilisent le même timbre sans transposition. L’audibilité du grave dépend des haut-parleurs.
- L’hybride classique démarre immédiatement sans tutoriel. En vue débutant, les conseils sont lus avant la référence. Le comportement Windows est conservé et ajouté à Android.
- La pause après résultat accepte 0–60 secondes, dont 1 et 2. À 0, la référence reprend dès la fin réelle de la parole. Nouvelle valeur par défaut : 0 ; les pauses Windows enregistrées sont conservées. Android propose un curseur et la saisie numérique.
- Android masque les positions dans la liste classique. Ajout des descriptions des méthodes pour débutants et du choix des touches noires avec gauche/droite. La synthèse de l’application lit résultats et tutoriels même avec TalkBack pour connaître la fin de parole ; TalkBack gère la navigation.

Accordeur Android accessible aux musiciens aveugles, malvoyants et voyants.
Langue et thème sombre se choisissent dans les paramètres. Langues : Polski,
English, Deutsch, Русский, Français, Español. Le choix est conservé dans les profils JSON.

## Méthodes

Diapason : référence manuelle ou automatique pour accorder à l’oreille. Électronique : activez le microphone, jouez une note puis étouffez-la ; le résultat indique le sens et l’écart. Hybride sur haut-parleurs : référence, extinction, mesure de l’instrument, lecture du résultat puis répétition. Hybride au casque : référence et microphone simultanés. Activez le retour du microphone uniquement au casque pour éviter la rétroaction acoustique.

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

Dans l’écran de l’accordeur électronique ou hybride, un double toucher à deux
doigts de SandFly peut démarrer directement le microphone si le geste déclenche
la lecture ou la pause des médias. Android demande l’accès au microphone au premier
démarrage.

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
par SHA-256. Android demande confirmation avant chaque installation.

Réalisé par Proszczok avec Codex. Idée originale : Witold. Licence MIT.

https://github.com/proszczok2002/Stroik · https://proszczok.pl/

Soutenir : https://paypal.me/proszczok · https://revolut.me/r_rosiejka


## Android / TalkBack

Utilisez TalkBack pour naviguer. Les trois boutons de page occupent une ligne en bas. Les curseurs modifient les nombres ; un double appui ouvre la saisie numérique. Un seul bouton active ou désactive le microphone. Écran éteint, la synthèse système peut lire les résultats ; vitesse et maintien de l’écran se règlent dans les paramètres. La voix choisie doit être installée dans Android. Le mode hybride sur haut-parleurs attend sa propre synthèse vocale. Les mises à jour demandent toujours la confirmation d’installation Android ; aucune installation silencieuse.
