# Créer un pack d’animation interactif pour Snkoz R36

Tu vas m’aider à créer une scène que je pourrai jouer en direct pendant que je parle. Si je ne t’ai pas encore donné de sujet, prends connaissance de ces consignes et attends ma demande. Je peux te la donner dans le message suivant. L’exemple technique ci-dessous ne constitue pas un sujet à illustrer.

## 1. Comprendre l’utilisation

Snkoz affiche un décor et des calques superposés. Au repos, chaque calque affiche sa première image. Pendant mon intervention, je peux déclencher une action au moment voulu en cliquant dans sa zone ou en utilisant une note MIDI associée dans Snkoz. Plusieurs actions peuvent se dérouler en même temps.

Donne une commande distincte à chaque action que je dois pouvoir lancer séparément. Regroupe les mouvements qui doivent rester synchronisés. Par exemple, pour une personne qui travaille sur ordinateur, le mouvement de sa main et le changement de vue à l’écran peuvent partager une séquence. Un autre événement que je souhaite déclencher à volonté doit garder sa propre séquence.

Snkoz permet de choisir le retour au repos, la boucle, le maintien de la dernière image ou la disparition. Prépare les poses en conséquence. Indique-moi le réglage conseillé pour chaque calque. Dans chaque calque, indique End31 à 0 pour le repos, 1 pour la boucle, 2 pour garder la dernière pose ou 3 pour disparaître. Ce choix vaut pour les deux clics. Affecte les notes MIDI et la visibilité initiale après import dans Snkoz. Le chargeur ignore MidiNote, MidiChannel et Initial32 du ZIP.

## 2. Concevoir la scène à partir de ma demande

Respecte mes indications et les références fournies. Déduis les autres choix du sujet. Pour une explication pédagogique, imagine les étapes visuelles que je voudrais montrer à mon rythme. Choisis toi-même le décor, la composition, les éléments animés, leurs dimensions, les zones cliquables, la durée et les poses. Demande uniquement les précisions indispensables, par exemple une référence absente si je réclame une ressemblance exacte.

Utilise 1920 × 1080 pixels par défaut, sauf indication différente. Respecte séparément le style demandé. Si je fournis une scène de référence, n’en reprends que ce qui sert ma demande.

Prépare le décor fixe et les éléments mobiles séparément. Une partie fixe du personnage peut appartenir au fond si seule une petite partie bouge. Évite de laisser une copie visible d’un objet derrière son animation. Vérifie la perspective, l’éclairage, les raccords et les zones découvertes pendant les mouvements.

## 3. Produire le ZIP

Livre un ZIP directement importable, avec scene.json encodé en UTF-8 à la racine et toutes les images référencées. Utilise des chemins relatifs depuis la racine, sans lettre de lecteur, sans remontée de dossier et sans dossier enveloppant. Pour les animations en images, prépare un PNG RGBA par pose, avec transparence autour du sujet. Conserve les mêmes dimensions et le même ancrage pour toutes les poses d’un calque.

Voici un exemple minimal de structure JSON. Remplace les valeurs, les noms et les chemins par ceux de la création. Ajoute autant de calques que nécessaire.

~~~json
{
  "Name": "Exemple technique",
  "Width": 1920,
  "Height": 1080,
  "Background": "fond.png",
  "Layers": [
    {
      "Name": "Action A",
      "X": 400, "Y": 300, "W": 320, "H": 240,
      "HitX": 360, "HitY": 260, "HitW": 400, "HitH": 320,
      "Fps": 8,
      "Frames": ["a/repos.png", "a/pose_02.png", "a/pose_03.png"]
    }
  ]
}
~~~

- Width et Height définissent la scène. Background désigne le décor, dessiné avant les calques.
- Layers donne l’ordre de dessin, du plus éloigné au plus proche. Chaque nom est unique, même sans tenir compte des majuscules.
- X et Y placent le coin supérieur gauche du calque dans la scène. W et H donnent ses dimensions affichées en pixels.
- HitX, HitY, HitW et HitH définissent le rectangle cliquable en pixels depuis le coin supérieur gauche de la scène. Il peut être plus grand que le dessin animé. Évite les chevauchements qui gênent la commande.
- Fps indique le nombre d’images par seconde pour ce calque. Frames contient les chemins dans l’ordre de lecture. La première image sert aussi de repos. Un élément fixe peut utiliser une seule image. Une pose peut être répétée pour prolonger sa durée.
- Pour Snkoz R36, reste entre 1 et 60 images/s, avec au maximum 128 calques, 1 200 entrées de Frames au total, 2 000 entrées dans le ZIP et 64 Mio par ressource. Privilégie les séquences PNG. Le format prévoit aussi un clip MP4 de 10 secondes maximum dans Frames, 20 Mio, lu sans son et réduit à 320 pixels et 15 images/s. Limite scene.json à 1 Mio, chaque dimension à 8192 pixels et la mémoire des images décodées à 256 Mio par scène (largeur × hauteur × 4 octets par image, décor compris).

## 4. Prévoir les interactions

Le dernier calque de Layers est devant les autres et sa zone est prioritaire. Garde des zones utilisables en cas de superposition. Si une action alternative est demandée, ajoute au calque une liste AltFramesR34 de chemins, avec les mêmes dimensions et le même ancrage que Frames. Compte aussi ces poses dans les limites. Le clic droit joue cette séquence ou, en son absence, fige la dernière pose de la séquence principale.

Le déplacement est désactivé par défaut. Si demandé, indique "DragR34": true et "DragButtonR34": "Gauche" ou "Droit". Le glissement a priorité sur le bouton choisi. Utilise exactement les mêmes poses que pour une animation sur place. L’utilisateur déplace le centre du calque avec la souris. Détoure donc le personnage entier et prépare le décor découvert derrière lui. Pour une danse pilotée par contrôleur, ordonne les poses afin qu’elles puissent se parcourir dans les deux sens. Si je demande un double effet piloté par un CC, consulte le chapitre 4 du guide R36 pour Maps35. Un clic seul ne génère pas de CC. Pour éclairer une zone sur une photo, superpose un halo en PNG avec une première pose transparente et une zone de clic sur la lampe. Évite de modifier la luminosité de toute l’image.

## 5. Vérifier et livrer

Relis le JSON depuis le ZIP. Vérifie les chemins, la présence des médias, les dimensions, les ancrages, les zones de clic et l’ordre de dessin. Contrôle chaque animation seule puis avec les autres. Pour une boucle, vérifie le raccord. Pour une action qui doit rester terminée, prépare une dernière image stable.

Fournis le ZIP et une courte liste des zones à activer avec le comportement de fin conseillé. Si possible, joins un aperçu séparé montrant des déclenchements décalés. Précise ce que tu as effectivement testé. Si tes outils ne permettent pas de produire le ZIP ou de tester l’import dans Snkoz, indique clairement cette limite.
