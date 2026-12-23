# Snkoz

**Snkoz synchronise automatiquement tes prises vidéo et audio pour faciliter le montage multicaméra sur Windows.** Réunis plusieurs points de vue, dont ceux de smartphones Android avec l’application compagnon, puis construis ton montage avec des effets et des animations. Tu peux aussi utiliser un contrôleur MIDI pour piloter le montage et les effets.

Un projet développé par **da23real**, actuellement en bêta. **Snkoz a été créé sans connaissance en programmation, uniquement avec GPT Codex et DeepSeek.**

## Créer une vidéo avec une IA

**[Quels fichiers envoyer à l’IA et comment décrire ton film ?](Documentation/Animaclic-pour-IA/README.md)** · **[Télécharger le kit IA et la scène d’essai](https://github.com/da23real/Snkoz/releases/download/beta-va02.09-r36/Snkoz-Animaclic-IA.zip)**

Tu peux demander « pars de ma photo, fais un zoom lent, allume la lampe et éclaire le mur au premier accent de mon MIDI ». Le guide explique comment préparer les gestes au clic, les effets locaux, les voix et la musique General MIDI à l’export. [Essaie la lampe en huit secondes](Documentation/Animaclic-pour-IA/04_Premier_plan.md) avant de passer à un épisode entier.

## 1. Télécharger et installer

**[Télécharger Snkoz pour Windows — Beta VA02.09 R36](https://github.com/da23real/Snkoz/releases/latest/download/Snkoz-Windows.zip)**

Extrais entièrement le ZIP, ajoute `ffmpeg.exe` et `ffprobe.exe` dans `Dependencies`, puis lance `Windows/Snkoz-Beta-VA02.09-R36.exe`. [Guide d’installation](Versions/Beta-VA02.09-R36/INSTALLATION.md).

**Pour suivre la vidéo sur la synchronisation multicaméra**, ouvre **Prise**, configure une piste avec une entrée audio locale et choisis **Synchro carte son** dans la liste des modes. Sélectionne ensuite la piste de référence et le tempo. Ce mode utilise le flux audio de ton PC, sans Arduino. Les caméras gardent leurs propres horloges.

**[Télécharger le compagnon caméra Android — Prise USB R44](https://github.com/da23real/Snkoz/releases/download/beta-v02r08/Prise-USB-VA01.36-R44.apk)**

Prise USB permet d’utiliser ton smartphone Android comme caméra synchronisée avec Snkoz et de récupérer ses enregistrements sur le PC. Installe l’APK sur ton téléphone (Android 8 ou plus récent), puis suis le [guide de connexion USB](Versions/Beta-V02R08/ANDROID.md).

## 2. Découvrir les bases en vidéo

**[Regarder le tutoriel — les bases de Snkoz](https://youtu.be/Nqx8TtgV5bY)**

[Voir les vidéos montées avec Snkoz](https://youtube.com/playlist?list=PLdB1EKxLWc_E).

## 3. Préparer un film avec une IA

Joins le [guide complet](Documentation/Animaclic-pour-IA/03_Guide_IA_Snkoz_Animaclic.md), l’[exemple de projet](Documentation/Animaclic-pour-IA/04_Premier_plan.md) et les médias nécessaires à ta demande. Le kit inclut un modèle pour la version Windows R36. Le guide indique comment vérifier l’import, le montage et le rendu sur le PC de destination.

[Licence](LICENSE) · [Téléchargements et empreintes](https://github.com/da23real/Snkoz/releases/tag/beta-va02.09-r36) · [Versions précédentes](https://github.com/da23real/Snkoz/releases).

## 4. Soutenir le projet

Si Snkoz t’est utile, tu peux soutenir son développement.

**[Soutenir da23real sur Ko-fi](https://ko-fi.com/ers115)**
