# Étudier et compiler les sources

## 1. Périmètre

Sources Windows Beta V02R08 et compagnon Android VA01.36 R44. Aucun code de séquenceur, firmware Arduino/Teensy/Pico, convertisseur privé, clé de signature, configuration ou enregistrement personnel n’est inclus. Les noms et interfaces matériels présents dans les sources Windows ne sont pas des firmwares. La licence principale est conservée ; les composants tiers conservent leurs licences.

## 2. Windows

Télécharge les archives Windows et Sources de la même release. Extrais-les dans le même dossier : tu obtiens `Sources`, `Tools`, `Windows`, `Assets` et `Documentation`. Crée les dossiers `Validation` et `Build`, puis utilise Windows PowerShell :

```powershell
New-Item -ItemType Directory -Force Validation,Build | Out-Null
.\Tools\BuildR08.ps1 -Suite Application
```

Le compilateur C# du .NET Framework 64 bits est utilisé. Le script original offre aussi des suites de tests synthétiques ; certaines demandent FFmpeg/ffprobe. Le moteur GM natif `Windows/SnkozGm204.dll` est fourni avec ses sources `GmNative204.cpp` et `tsf204.h` (TinySoundFont, licence MIT). Sa reconstruction demande un compilateur C++ Windows 64 bits ; le build C# conserve cette DLL existante. Les ressources graphiques et la banque GM sont dans le paquet Windows.

Les fichiers de sources et le script de compilation sont ceux de la livraison R08, sans modification fonctionnelle pour la publication. Le script historique situé directement dans `Sources/Windows` n’est pas la commande de référence : utilise `Tools/BuildR08.ps1`.

## 3. Android

Les sources correspondent à Prise USB R44. Outils de la livraison : JDK 21, Android SDK plateforme 35 et build-tools 35.0.0, Java cible 8, minSdk 26, targetSdk 35, package `fr.roy.obsusb`. Les classes sont compilées avec javac puis D8 ; les ressources et le manifeste avec aapt2, puis zipalign et apksigner. Le manifeste source reçoit le package et la version lors du build. Utilise ta propre clé pour une version modifiée ; la clé historique n’est pas distribuée. Une signature différente ne permet pas de mettre à jour directement l’APK officiel.

## 4. Aide avec une IA et contributions

Donne les sources concernées à ton assistant IA avec une description précise du résultat souhaité. Demande-lui de proposer une modification, de compiler et de vérifier le résultat. Tu peux partager tes modifications par une pull request sur le dépôt officiel ou expliquer ton idée dans une issue. da23real pourra les étudier pour une future publication et convenir des crédits avec toi. Consulte la licence avant toute redistribution.
