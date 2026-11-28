# Installer Snkoz pour Windows

## 1. Préparer le dossier

Télécharge [le paquet Windows](https://github.com/da23real/Snkoz/releases/download/beta-v02r08/Snkoz-Beta-V02R08-Windows.zip), puis utilise **Extraire tout** dans l’Explorateur Windows. Conserve ensemble `Windows`, `Assets`, `Dependencies` et `Documentation`. N’exécute pas le logiciel directement depuis le ZIP.

Utilise Windows 64 bits avec .NET Framework 4.x. Le moteur audio natif fourni est en 64 bits.

## 2. Ajouter les dépendances

Télécharge FFmpeg pour Windows depuis [le site officiel](https://ffmpeg.org/download.html#build-windows), puis place `ffmpeg.exe` et `ffprobe.exe` dans `Dependencies`. Ces outils externes ne sont pas fournis dans le ZIP.

Pour un smartphone Android, ajoute les [Platform Tools officiels](https://developer.android.com/tools/releases/platform-tools) dans `Dependencies/platform-tools` : le fichier `adb.exe` doit s’y trouver avec ses DLL. Suis ensuite le [guide Android](ANDROID.md).

## 3. Lancer

Lance `Windows/Snkoz-Beta-V02R08.exe`. Le numéro de fichier est **2.8.0.0**. Les réglages et projets personnels ne sont pas fournis dans ce paquet.

Pour commencer, regarde le [tutoriel des bases](https://youtu.be/Nqx8TtgV5bY). Les guides dans `Documentation` décrivent les effets, automations et exports.

## 4. Compatibilité et essais

Formats écrits : projet 100286, preset FX 100285, composition 34, reprise 37. Les lecteurs des formats précédents sont conservés ; les anciens logiciels ne sont pas garantis compatibles avec les nouveaux fichiers.

La livraison a passé 178 contrôles R08 sur données synthétiques, dont décodage des rendus et mesures audio. Ces contrôles ne constituent pas un nouvel essai matériel caméra, MIDI ou audio, ni une écoute humaine. [Détails](VALIDATION.md).

Le convertisseur privé des projets du séquenceur n’est pas fourni ; sa commande nécessite cet outil séparé. Les microcontrôleurs ne sont pas nécessaires au mode de synchronisation interne.
