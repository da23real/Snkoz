# Sources Windows de Snkoz Beta VA02.09 R29

Les sources de l’application Windows sont dans `Sources/Windows`. Les traductions se trouvent dans `Assets/Languages`. La [licence de Snkoz](https://github.com/da23real/Snkoz/blob/main/LICENSE) et les licences des composants tiers s’appliquent.

Télécharge [les sources Windows](https://github.com/da23real/Snkoz/releases/download/beta-va02.09-r29/Snkoz-Sources.zip) et [le paquet Windows](https://github.com/da23real/Snkoz/releases/download/beta-va02.09-r29/Snkoz-Windows.zip). Extrais-les dans le même dossier de travail. Utilise Windows 64 bits avec le compilateur C# du .NET Framework. Crée les dossiers `Build` et `Validation` et lance `Tools/BuildR29.ps1` depuis PowerShell. Le programme utilise les ressources et la bibliothèque native SnkozGm204.dll fournies dans le paquet Windows. Le script de compilation C# ne recompile pas cette bibliothèque.

Pour les tests ciblés, ajoute FFmpeg et ffprobe comme indiqué dans [Installation](INSTALLATION.md). Depuis la racine du dossier de travail, lance `./Tools/BuildR29.ps1 -Main TestsR29 -TestSource Tools/TestsR29.cs`, puis `./Build/TestsR29.exe`.

L’exécutable distribué est celui de la livraison d’origine. La recompilation de contrôle a réussi. Le résultat de cette recompilation n’est pas identique octet pour octet au binaire distribué.
