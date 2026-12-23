# Créer une vidéo avec une IA et Snkoz

Tu peux partir d’une idée très simple. « Sur cette photo, quand la lampe s’allume, les yeux du chat s’ouvrent. » L’IA peut préparer le décor, les poses, les clics et le montage. Snkoz Windows **Beta VA02.09 R36** permet ensuite de jouer la scène ou de rendre le film.

**[Télécharger le dossier IA avec l’exemple](https://github.com/da23real/Snkoz/releases/download/beta-va02.09-r36/Snkoz-Animaclic-IA.zip)** · [Snkoz Windows](https://github.com/da23real/Snkoz/releases/download/beta-va02.09-r36/Snkoz-Windows.zip)

## 1. Que donner à l’IA ?

Décompresse le dossier IA. Joins les fichiers indiqués à une nouvelle conversation, puis écris ton idée avec tes mots. Si l’assistant ne lit pas les pièces jointes, colle le contenu du Markdown. Un lien GitHub seul ne fonctionne que si l’assistant sait l’ouvrir.

| Ce que tu veux | Fichiers à transmettre | Résultat à demander |
|---|---|---|
| Animer une photo au clic | [02 · Prompt pour une scène](02_Prompt_universel_Snkoz.md) et ta photo | Un ZIP Animaclic prêt à ouvrir et la liste des gestes |
| Piloter plusieurs scènes avec un clavier | [03 · Guide complet](03_Guide_IA_Snkoz_Animaclic.md) et la liste des notes, CC et canaux disponibles | Les ZIP, un ensemble `.animaclic` et ses affectations |
| Un film monté avec des voix, de la lumière et de la musique | Le guide 03, [04 · Exemple de montage](04_Premier_plan.md), tes références et tes médias | Le projet `.snkozproject`, toutes ses ressources et le MP4 vérifié |

Le [document 01](01_Demande_export_prompt_universel.md) explique pourquoi le prompt existe. C’est une ancienne demande de développement. Laisse-le de côté pour créer une vidéo.

Pour un projet natif, joins aussi le fichier **Exemple/Lampe.modele.json** et son ZIP. Ce modèle est issu du moteur R36. Le chapitre 3 du guide 04 explique comment l’adapter aux chemins du PC et à une autre scène. Pour vérifier ou rendre le projet, donne accès à un dossier de travail sur Windows avec Snkoz R36, FFmpeg et ffprobe. Ne transmets que les médias que tu peux partager.

## 2. Un message à copier puis à adapter

> Lis les guides 03 et 04 de Snkoz. Fais d’abord un essai de 8 secondes en 1920 × 1080, 25 images/s. Utilise ma photo de l’atelier telle quelle. Avance doucement vers la lampe. À 2 secondes, allume-la en jaune chaud et éclaire uniquement le mur autour. Fais-la vaciller une fois avant qu’elle se stabilise. Les ombres du reste de la pièce doivent rester intactes.
>
> Si je joins un MIDI musical, ajoute-le avec la banque General MIDI de Snkoz et cale le premier éclat sur le repère convenu. Si je ne joins rien, garde le plan silencieux. Fournis la scène cliquable, le projet modifiable avec ses médias et un court MP4. Indique les fichiers que tu as rouverts et les contrôles réellement faits. Si un outil te manque, donne les fichiers réalisables et les étapes précises à finir dans Snkoz.

Tu peux retirer chaque effet indépendamment. Pour un dialogue, indique qui parle et joins les voix si tu les as. Pour un regard, un bras ou une bouche, il faut des poses supplémentaires. Un halo sur une lampe fixe peut se faire avec une seule photo et une surimpression transparente.

## 3. Comment savoir si l’IA peut aller jusqu’au film ?

Demande-lui d’ouvrir l’[exemple de scène](Exemple/Lampe.zip), de retrouver les deux actions, puis de rendre huit secondes et de vérifier une image avant, pendant et après l’éclairage. Essaie aussi le clic droit dans Snkoz. Une IA qui répond uniquement en texte peut préparer le découpage. La fabrication des PNG exige des outils d’image. Le montage automatique exige un outil compatible ou une IA capable d’adapter le modèle de projet et de le vérifier dans Snkoz. Snkoz ne transforme pas seul une phrase en vidéo.

La banque GM joue une partition MIDI existante à l’export. Les commandes de lumière ou de bouche n’y ajoutent aucune musique. Vérifie le son sur le fichier rendu. L’aperçu en direct peut rester silencieux.

Pour un épisode, valide d’abord un plan court. Élargis ensuite aux autres scènes en conservant les mêmes personnages, les mêmes voix et les mêmes repères. Garde ensemble le projet, les ZIP et les médias lors du transfert.
