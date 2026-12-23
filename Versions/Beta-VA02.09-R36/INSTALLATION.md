# Snkoz Beta VA02.09 R36 pour Windows

## 1. Installation

Télécharge [Snkoz-Windows.zip](https://github.com/da23real/Snkoz/releases/download/beta-va02.09-r36/Snkoz-Windows.zip) et utilise **Extraire tout** dans un dossier accessible en écriture. Garde ensemble `Windows`, `Assets`, `Dependencies` et `Documentation`. Le moteur audio natif nécessite Windows 64 bits. Snkoz utilise .NET Framework 4.x.

Télécharge une [distribution Windows de FFmpeg](https://ffmpeg.org/download.html#build-windows), puis copie **ffmpeg.exe** et **ffprobe.exe** dans `Dependencies`. Ces deux fichiers sont nécessaires à la prise et au rendu. Ils sont distribués séparément. Lance ensuite `Windows/Snkoz-Beta-VA02.09-R36.exe`.

## 2. Synchroniser une prise avec la carte son

1. Dans **Prise**, ajoute ou configure une piste avec une entrée audio locale, par exemple un micro USB ou une entrée de ton interface audio.
2. Ouvre la liste qui affiche **Synchro interne** par défaut. Choisis **Synchro carte son**.
3. Sélectionne la piste de référence, puis règle le tempo. Si la liste est vide, vérifie que la piste dispose bien d’une entrée audio sur le PC.
4. Lance la prise. Le décompte dure deux secondes après la préparation des sources. Une reprise déclenche un nouveau décompte.

Le tempo et le décompte suivent le nombre d’échantillons reçus sur cette entrée. Le silence fournit aussi des échantillons. Si le flux choisi disparaît plus de trois secondes ou change de fréquence, Snkoz demande l’arrêt et consigne l’incident. Garde cette entrée connectée pendant la prise.

Une carte son intégrée convient. Aucun Arduino n’est requis pour ce mode. Les caméras conservent leurs propres horloges. Avant une prise longue, filme un repère commun au début et à la fin pour contrôler le décalage.

## 3. Langues et caméra Android

La liste propose **Sound card sync** en anglais, **Sinc. tarjeta de sonido** en espagnol, **Sinc. placa de som** en portugais et **Sinkron kartu suara** en indonésien.

Pour utiliser un smartphone comme caméra, consulte le [guide du compagnon Prise USB R44](https://github.com/da23real/Snkoz/blob/main/Versions/Beta-V02R08/ANDROID.md). L’APK reste celui de la publication précédente. Les outils ADB et les composants facultatifs du masque corporel sont décrits dans [Dépendances](https://github.com/da23real/Snkoz/blob/main/DEPENDENCIES.md).

## 3. Utiliser Animaclic et le rendu musical

Consulte le [guide pour créer une vidéo avec une IA](https://github.com/da23real/Snkoz/blob/main/Documentation/Animaclic-pour-IA/README.md). Le kit est aussi présent dans le dossier `Documentation/Animaclic-pour-IA`. Tu peux ouvrir `Assets/Animations/Lampe.zip` dans la préparation Animaclic. Essaie les clics gauche et droit sur la lampe en mode test.

Dans les options de rendu, choisis **MIDI…** et une partition MIDI standard de type 0 ou 1. Active **Inclure l’audio**. L’export de composition propose **Musique GM…**. Le gain et le départ s’appliquent à la musique. Le rendu GM fonctionne hors ligne avec la banque incluse. La préécoute en direct peut rester silencieuse.

R36 lit les versions de projet 100218 à 100287, sous réserve de médias accessibles et de données valides. Une version antérieure peut perdre des réglages récents dont la musique intégrée. Garde les fichiers externes et vérifie leurs chemins sur le PC de destination.
