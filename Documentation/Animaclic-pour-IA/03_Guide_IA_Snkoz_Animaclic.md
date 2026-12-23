# Snkoz • Guide pour une IA qui crée une animation ou un film

**Référence technique — Snkoz Windows V02R36, Animaclic.** Ce guide peut être transmis tel quel à une IA. Les champs et limites sont ceux de cette version. Si tu disposes d’une autre version, vérifie ses formats avant de produire un projet natif.

**Pour commencer avec ce seul fichier**, donne ton idée ou joins ta narration. Une phrase suffit. Tu peux aussi préciser ce que tu veux privilégier, les ressources à employer et ton budget. Par exemple, « Illustre mon récit de voyage, garde-moi en médaillon pendant les cartes, passe en avatar pour les souvenirs et utilise mes bruitages. Propose le découpage avant de dépenser des crédits. » Le modèle et l’exemple ci-dessous sont facultatifs pour concevoir le film.

**Pour tester le parcours sans projet existant**, suis [le premier plan](04_Premier_plan.md). Le [modèle de projet R36](Exemple/Lampe.modele.json) est fourni. Le chapitre 3 du guide 04 explique comment produire le projet natif sur le PC de destination.

## 1. Comprendre la commande

Tu es l’IA qui prépare la réalisation. L’utilisateur peut te donner une simple idée, un scénario, des images, une musique ou une scène existante. **Si tu as reçu ce guide seul, attends le sujet.** Les personnages, lieux, valeurs et gestes des exemples servent à expliquer le fonctionnement. Aucun ne fait partie de la commande par défaut.

Tu choisis les plans, les calques, les zones de clic, les poses, les cadences et les raccords nécessaires. Demande uniquement les précisions qui changent réellement le résultat. Si l’utilisateur demande d’abord un avis ou un découpage, reste à cette étape.

**Parcours rapide** — Pour une seule scène cliquable, suis les chapitres 2, 3 et 7. Pour le jeu MIDI, ajoute le chapitre 4. Pour un film, utilise aussi les chapitres 5 et 6. Pour illustrer un récit, commence par 5D et 5E, puis consulte 6A. Commence par tester un plan qui réunit les difficultés du projet avant de décliner toute la série.

### 1A. Choisir le livrable

| Si l’utilisateur veut… | Prépare… | Ce qu’il pourra faire |
|---|---|---|
| « Je veux cliquer pendant que je parle » | Un ZIP Animaclic par scène et une fiche des gestes | Improviser et relancer chaque action |
| « Je veux jouer plusieurs scènes au clavier » | Les ZIP et un ensemble `.animaclic` avec les affectations | Rappeler les scènes et contrôler les calques |
| « Fais-moi un épisode avec voix et musique » | Un `.snkozproject`, ses médias, ses ZIP et le rendu demandé | Revoir la chronologie, modifier les pistes et refaire le rendu |
| « Illustre ma narration audio ou vidéo » | Une proposition minutée selon le chapitre 5D, puis le montage demandé avec la voix originale et les illustrations séparées | Choisir les passages illustrés et alterner entre narrateur, médaillon et Parl’Anim |
| « Je jouerai aussi le film en direct » | Le projet monté et l’ensemble jouable, vérifiés séparément | Alterner entre projection et improvisation |

Un ZIP décrit une scène. Un ensemble référence des scènes et leurs réglages. Le projet porte le montage. Le MP4 est le résultat à regarder. **Un fichier de commande ne contient pas forcément ses médias.** Livre les fichiers dont il dépend.

### 1B. Vérifier les moyens disponibles

- Avec des outils de création d’images et de fichiers, tu peux produire les PNG, le JSON et les ZIP. Sans moteur Snkoz accessible, indique « structure vérifiée, import non testé » si c’est le contrôle que tu as effectué.
- Avec Snkoz, utilise les fonctions de la version cible pour importer, affecter, enregistrer et rendre. Avec des outils de production déjà disponibles pour cette version, tu peux aussi assembler un projet hors ligne. Les repères techniques du chapitre 5 servent aux deux parcours.
- Si tu n’as pas les moyens de livrer le projet natif, fournis les éléments réellement produits et une feuille de montage horodatée. Identifie la partie manquante. Ne rebaptise jamais un JSON arbitraire en `.snkozproject`.
- Travaille dans le périmètre demandé. La création d’un film ne nécessite ni modification du logiciel, ni envoi MIDI à des machines, ni publication. Un projet modèle doit provenir d’un exemple autorisé. Laisse intact le travail en cours de l’utilisateur.

### 1C. Bien démarrer avec peu d’indications

Dès la première demande, réponds au sujet avec **une idée concrète**. Si la technique est libre, recommande une mise en scène adaptée et propose brièvement une variante plus économe ou plus ambitieuse. Explique ce qui changera à l’écran et à l’oreille. Évite le questionnaire. Si les choix sont déjà clairs, applique-les directement.

| Orientation facultative | Ce que tu peux proposer |
|---|---|
| Économe | Exploiter les médias fournis, créer quelques poses réutilisables, animer objets et regards, travailler le montage et les sons disponibles localement. |
| Équilibrée | Réserver les nouvelles créations aux moments décisifs, varier les cadrages, combiner Parl’Anim, gestes, décors en profondeur et musique évolutive. |
| Ambitieuse | Prévoir des séquences d’action originales, des transformations, plusieurs univers sonores et des voix dirigées. Chiffrer les générations supplémentaires avant de les lancer. |

**Protège le budget.** Commence par les choix réalisables avec les ressources disponibles. Distingue les crédits de conversation ou d’analyse, les générations d’images, de voix, de musique ou de vidéo et le calcul local. Indique les quantités prévues, les réemplois et les coûts connus. Quand le tarif ou le solde est inaccessible, dis-le. Ne promets pas la gratuité. Si la dépense externe ou la consommation de crédits de génération n’est pas déjà autorisée, propose d’abord le découpage et attends l’accord avant cette dépense. Respecte le plafond, y compris les variantes et les reprises. Ne transmets pas les fichiers de l’utilisateur à un autre service sans son accord.

Pour un projet long, choisis un court passage représentatif et teste le risque principal avant de multiplier les ressources. Commence par une esquisse ou un montage provisoire avec les médias disponibles. Avec une carte blanche déjà budgétée, avance dans cette enveloppe sans multiplier les validations. Si un outil manque, propose une solution réalisable et précise son effet sur le résultat.

**Exemple de première réponse** à « Fais un film sur une ville qui rêve »

> Je propose qu’au réveil les habitants découvrent que leurs rues ont changé de place. On suivra une factrice dont les lettres se mettent à connaître le chemin. Pour limiter les générations, je peux faire bouger les façades d’un même décor et transformer le bruit des boîtes aux lettres en rythme musical. Une variante plus ample montrerait aussi les rêves de trois habitants, avec trois décors supplémentaires. Je peux commencer par le découpage et tester la rue qui se replie. Quelle ampleur te convient ?

### 1D. Laisser l’utilisateur diriger le résultat

Interprète les indications en langage courant. Elles priment sur les choix par défaut. Combine-les et conserve les choix précédents lorsqu’une consigne ne vise qu’un aspect. En cas de conflit avec le budget, propose un compromis précis.

| Demande | Décision concrète |
|---|---|
| « Plus d’action » | Donner un but visible, un obstacle et une conséquence. Alterner mouvement, détail décisif et réaction. |
| « Plus de science-fiction » | Inventer une règle qui change la vie quotidienne. Montrer son usage banal, son détournement et une conséquence inattendue. |
| « Plus drôle » | Préparer un gag visuel, laisser le temps de le comprendre et le faire revenir sous une forme imprévue. |
| « Plus de musique » | Développer des séquences portées par la partition, varier instrumentation et tempo, réserver de la place aux dialogues. |
| « Utilise ma banque d’effets sonores » | Examiner les fichiers indiqués, choisir les sons par scène, repérer les manques et consigner les sources. Si la banque est absente, demander son emplacement avant de la remplacer. |
| « Garde ma voix » | Conserver la prise, ses pauses et son intention. Piloter les bouches avec cette même voix pendant les passages en avatar. |
| « Surprends-moi avec peu de crédits » | Miser sur un changement de point de vue, un raccord sonore ou un objet qui change de fonction avec les mêmes ressources. |

## 2. Concevoir une scène qui se joue bien

### 2A. Découper avant de produire les images

Pour chaque plan, précise le cadrage, l’état de départ, le geste déclencheur, ce qui doit bouger ensemble et l’état à conserver à la sortie. Pour un film, ajoute le début en secondes, la réplique ou le repère musical et la coupe suivante. Pour le direct, laisse à l’utilisateur le temps de parler entre deux gestes.

| Besoin | Décision de mise en scène |
|---|---|
| Deux personnages réagissent à des moments différents | Un calque par personnage, avec des zones accessibles séparément |
| Un même personnage parle ou hausse les épaules | Une action principale et une alternative sur le même calque |
| Un personnage traverse la pièce puis prend un objet | Un personnage entier détouré. Pour la prise, masquer l’objet ou couper sur une nouvelle scène où il est dans sa main |
| Une main agit sur un écran | Séparer la main et le contenu de l’écran si les deux doivent rester réglables. Les relier au même geste ou les synchroniser dans le montage |
| Une foule danse pendant le dialogue | Répartir les danseurs en petits groupes, décaler les départs et varier les vitesses. Prévoir une pose stable si le mouvement s’arrête |
| Le regard ou le bijou s’allume | Superposer une lumière locale transparente. La faire suivre si le sujet se déplace |

Un clic lance une séquence. Ne suppose pas qu’un deuxième clic passera automatiquement à l’étape suivante. Si plusieurs étapes doivent attendre une décision, utilise des commandes distinctes, un contrôle image par image ou plusieurs scènes.

### 2B. Préparer les visuels

1. Utilise le format demandé, par défaut 1920 × 1080. Distingue définition, style visuel et fluidité. Un rendu Full HD peut employer des dessins, des photos ou des poses de définition inférieure.
2. Crée le décor seul avec les surfaces découvertes pendant les mouvements. Sa consigne visuelle décrit le lieu, la caméra, la lumière et les espaces libres. Écarte les noms techniques des calques et les sujets à détourer.
3. Conserve les références des personnages, la tenue, l’éclairage, la direction des regards et la main qui porte l’objet. Pour une réplique où la bouche doit se voir, privilégie le profil ou le trois-quarts. Pour une manipulation, place la caméra de façon à voir réellement l’outil.
4. Prépare une pose par PNG RGBA. Dans un même calque, garde le cadre, l’échelle et le point d’appui identiques. Découpe les planches en images individuelles et vérifie les bords. Réserve les vues plein cadre aux changements de plan ou aux actions qui n’ont pas besoin d’être indépendantes.
5. Pour une bouche ou un écran, conserve une base fixe et ne remplace que la partie mobile. Une petite bouche peut avoir comme zone de clic tout le visage. Pour une rotation de produit, utilise de préférence les vues du vrai modèle. Compose les textes à part pour garantir leur orthographe.

### 2C. Donner du relief au film dès le premier essai

Pour une fiction libre, imagine plusieurs pistes et retiens celle qui offre les meilleures surprises visuelles et émotionnelles. Donne au protagoniste un désir, un obstacle et un choix qui change la suite. Fais sentir tôt ce qui est en jeu. Si le sujet traverse plusieurs époques, montre comment une décision se transforme avec le temps. Pour un récit documentaire ou pédagogique, préserve les faits et distingue toute reconstitution.

Fais varier la durée des plans selon le geste, le suspense, la respiration, la révélation ou la musique. Évite les blocs de durée identique et les suites d’images fixes simplement agrandies. Choisis les techniques pour leur effet sur le spectateur. Un regard peut préparer un gag, un objet au premier plan cacher une transformation et un silence annoncer un changement de lieu. En direct, rends les gestes déclenchables séparément.

Avant la production, relis le déroulé comme un spectateur. Quel passage pourrait-on sauter sans rien perdre ? Raccourcis-le ou donne-lui une conséquence. Quel dialogue répète ce que l’image montre déjà ? Essaie de transmettre l’idée par un geste ou un son. Respecte le rythme demandé, y compris pour un récit calme.

## 3. Construire un ZIP Animaclic

### 3A. Exemple de données directement transposable

Place `scene.json` en UTF-8 à la racine du ZIP. Les chemins partent de cette racine, avec des barres obliques. Évite dossier enveloppant, lettre de lecteur, chemin absolu et `..`. Inclus chaque ressource nommée. Remplace les valeurs de cet exemple par celles du sujet.

Ici, le CC 74 fait progresser une main sur une commande et augmente la luminosité de la scène. Les cinq PNG à fournir sont le fond, les trois poses de la main et le retrait. Le clic gauche joue la main seule. Le clic droit joue le retrait, puis revient au repos.

```json
{
  "Name": "Variateur",
  "Width": 1920,
  "Height": 1080,
  "Background": "fond.png",
  "Maps35": {
    "global.luminosite": {
      "Channel": 1, "CC": 74, "InMin": 0, "InMax": 127,
      "Low": 0, "High": 24, "Curve": "Smooth"
    }
  },
  "Layers": [
    {
      "Name": "Main",
      "X": 720, "Y": 520, "W": 480, "H": 320,
      "HitX": 700, "HitY": 490, "HitW": 520, "HitH": 380,
      "Fps": 6, "End31": 0,
      "Frames": ["main/repos.png", "main/milieu.png", "main/haut.png"],
      "AltFramesR34": ["main/retrait.png", "main/repos.png"],
      "Maps35": {
        "layer.image": {
          "Channel": 1, "CC": 74, "InMin": 0, "InMax": 127,
          "Low": 1, "High": 3, "Curve": "Linear"
        }
      }
    }
  ]
}
```

Sans contrôleur, les deux objets `Maps35` sont facultatifs. Si un clic seul doit éclairer la pièce en même temps que la main, prépare des poses avec l’effet intégré ou inscris les deux actions dans le montage. Un clic sur la main n’émet pas de CC 74.

### 3B. Calques, clics et fins

- `Background` désigne le fond, par exemple `fond.png` ou une couleur `#171523`. `Layers` se dessine du fond vers l’avant. Donne à chaque calque un nom unique, même sans tenir compte des majuscules.
- `X` et `Y` placent le coin supérieur gauche dans le repère de la scène. `W` et `H` sont les dimensions affichées. `HitX`, `HitY`, `HitW` et `HitH` définissent le rectangle de clic initial dans ce même repère. La zone suit le déplacement du calque.
- Le premier calque visible trouvé en partant du dessus a priorité au clic. Un calque de lumière transparent peut intercepter la souris. Réduis sa zone à 1 × 1 pixel dans un coin libre et teste la zone qui se trouve dessous. Une zone de taille nulle peut rétablir le rectangle complet.
- `Frames` doit contenir au moins une image. La première pose sert de repos. Un élément fixe peut n’en avoir qu’une. `Fps` règle la vitesse du calque. À vitesse normale, 12 poses à 6 images/s durent 2 secondes.
- `End31` vaut **0** pour revenir au repos, **1** pour boucler, **2** pour garder la dernière pose, **3** pour disparaître. Pense à la façon dont une action pourra être rejouée. Une alternative partage le réglage de fin du calque.
- En mode test ou en jeu, un clic gauche bref lance l’action principale. Avec `End31` à 0, maintenir le bouton peut prolonger l’action par répétition. Au relâchement, le cycle en cours se termine. Dans le studio R36, recliquer à gauche sur une boucle en cours permet de l’arrêter. En mode édition, le clic peut simplement sélectionner le calque.
- Le clic droit joue `AltFramesR34` si la liste existe et contient des poses. Sinon il lance la séquence principale et garde sa dernière pose. Pour déplacer un calque, active `DragR34` et choisis `Gauche` ou `Droit` dans `DragButtonR34`. Le déplacement prend la priorité sur ce bouton.

### 3C. Limites vérifiées en R36

| Élément | Limite |
|---|---|
| ZIP et description | 2 000 entrées, `scene.json` de 1 Mio au maximum |
| Contenu d’une scène | 128 calques et 1 200 entrées cumulées de `Frames` et `AltFramesR34` |
| Ressource et dimensions | 64 Mio par ressource, 8 192 pixels au maximum par dimension d’image |
| Cadence d’un calque | 1 à 60 images/s |
| Mémoire décodée | 67 108 864 pixels cumulés, soit 256 Mio en RGBA, fond et alternatives compris |
| Mini MP4 dans `Frames` | 10 secondes, 20 Mio, sans son, côté long ramené à 320 pixels au maximum, 15 images/s et 150 images au plus |

Additionne les largeurs × hauteurs **des fichiers décodés** pour chaque pose chargée, y compris les répétitions et les images internes des GIF ou MP4. Une image 1920 × 1080 occupe environ 7,9 Mio. Trente-deux images de cette taille, décor compris, approchent déjà la limite. Recadre les éléments mobiles ou répartis les plans entre plusieurs ZIP.

## 4. Préparer le jeu au clavier et les doubles actions

### 4A. Ce qui survit à l’import

Dans la version de référence, le chargeur du ZIP lit `End31`, les alternatives, le déplacement et les affectations `Maps35`. Il réinitialise `MidiNote` à −1 et `MidiChannel` à 0 pour les calques. Il ne reprend pas non plus `Initial32` depuis le JSON du pack. **Affecte les notes après chargement** et règle la visibilité initiale dans les réglages natifs.

Dans l’ensemble ou le projet, utilise `Note` et `Channel` pour la scène, `MidiNote` et `MidiChannel` pour le calque. Donne un `Id` stable et unique à chaque scène. Cherche les commandes libres dans le preset fourni, y compris celles déjà prises par des effets vidéo. Distingue les numéros MIDI des noms de notes, dont l’octave affichée peut varier.

Pour un essai sur le canal 1, on peut réserver 48 et 50 aux scènes, 60 et 62 aux actions. C’est un exemple de répartition. Deux calques peuvent partager une commande si le mouvement commun est volontaire. À l’import d’un ensemble, une note de scène déjà utilisée peut être retirée à l’ancienne scène.

### 4B. Relier une commande à plusieurs effets

Une affectation `Maps35` décrit une propriété. Pour obtenir une double action, réutilise la même paire `Channel` et `CC` sur des propriétés différentes. À la racine du pack, les préfixes sont `global.` et `decor.`. Dans un calque, utilise `layer.`. Respecte l’orthographe des clés.

| Propriétés | Unités de sortie |
|---|---|
| `luminosite`, `contraste`, `opacite`, `rotation` | −100 à 100, 0 à 200, 0 à 100, −180 à 180 degrés |
| `x`, `y`, `w`, `h` | Positions en pixels, dimensions positives en pixels |
| `layer.image` | Poses principales numérotées de 1 à N. Le choix d’une pose arrête la lecture automatique |
| `layer.speed` | Multiplicateur de 0 à 8. Zéro suspend le mouvement, 1 donne la cadence normale |
| `layer.trigger`, `layer.hold` | Sortie de 0 à 127. Franchir 64 déclenche ou maintient. Redescendre sous 64 réarme ou relâche |

`InMin` et `InMax` délimitent l’entrée entre 0 et 127, avec un minimum strictement inférieur au maximum. `Low` et `High` sont les valeurs de sortie dans l’unité de la cible. Inverse-les pour obtenir le mouvement contraire. Les courbes acceptées sont `Linear`, `EaseIn`, `EaseOut`, `Smooth`, `Step` et `Spring`. Un dictionnaire accepte jusqu’à 32 affectations.

**Test du variateur du chapitre 3** — Envoie successivement 0, 64 et 127 sur le CC 74. Attends les poses 1, 2 et 3, avec des luminosités de 0, 12 et 24. Ramène à zéro pour retrouver le départ.

| Geste demandé | Association utile |
|---|---|
| Ouvrir un store | `layer.image` de 1 à N et `global.luminosite` en courbe douce |
| Accélérer un morceau en apparence | Position de la main, vitesse des groupes de danseurs et opacité des projecteurs. Une commande visuelle ne change pas le tempo audio |
| Donner un coup de volant | Rotation signée en `Linear` et agrandissement centré en `Spring` pour masquer les bords |
| Déclencher un démarreur | Tourner la clé, puis inscrire plusieurs faibles déplacements alternés du cadre avec retour au centre |

Le pitch bend est identifié par **128** dans le champ `CC` de Snkoz. Envoie un vrai message de pitch bend 14 bits, centré sur 8 192. Snkoz le ramène à une entrée centrée sur 64. Avec la plage complète, `Spring` donne `Low` au centre et `High` aux deux extrémités. Le retour physique au centre dépend de la molette.

### 4C. Conserver un ensemble jouable

Utilise **Sauver ensemble…** pour produire le fichier `.animaclic` demandé. En R36, le format `Ensemble33` version 1 accepte jusqu’à 256 scènes. Il conserve les réglages et retire les commandes de prise. Les ZIP situés sous la bibliothèque Animaclic peuvent utiliser des chemins relatifs à **cette bibliothèque**. Un chemin absolu extérieur peut rester absolu. Vérifie la réouverture depuis l’emplacement de livraison avant d’annoncer un ensemble transportable.

## 5. Fabriquer un film monté dans Snkoz

### 5A. Construire la chronologie

Dans l’interface, charge les scènes, vérifie leur jeu dans **Montage MIDI → Enregistrement → Répétition**, puis enregistre la prise destinée au montage. Si tu prépares directement les événements avec un outil compatible, utilise les mêmes actions que le moteur de relecture.

Commence par une feuille de montage. Pour chaque changement de scène, place `Afficher` avant les commandes du même instant. Cette action réinitialise les calques, les positions temporaires et les effets. Réapplique les valeurs de départ nécessaires. Pour changer la pose dans un même plan, adresse directement son calque.

**Exemple de prise automatique du variateur.** La scène porte ici l’identifiant fictif `s01`. Le temps est relatif au début de la composition. Deux lignes au même instant réalisent le geste et sa conséquence.

| Temps en s | Scene | Layer | Action | X | Y |
|---:|---|---|---|---:|---:|
| 0,00 | s01 | Variateur | Afficher | 0 | 0 |
| 0,00 | s01 | Main | Valeur layer.image | 1 | 0 |
| 0,00 | s01 | Variateur | Valeur global.luminosite | 0 | 0 |
| 0,50 | s01 | Main | Valeur layer.image | 2 | 0 |
| 0,50 | s01 | Variateur | Valeur global.luminosite | 12 | 0 |
| 1,00 | s01 | Main | Valeur layer.image | 3 | 0 |
| 1,00 | s01 | Variateur | Valeur global.luminosite | 24 | 0 |
| 1,75 | s01 | Main | Alternative | 0 | 0 |
| 1,75 | s01 | Variateur | Valeur global.luminosite | 0 | 0 |

Ce tableau est une feuille de montage. Il ne constitue pas un fichier natif importable. Pour une transition progressive, écris les valeurs intermédiaires. Le lecteur applique chaque valeur à sa date. Ajuste leur fréquence à la cadence de sortie et à la précision du geste.

### 5B. Inscrire les événements dans un projet natif

Si tu disposes du moteur R36 ou d’un outil de production compatible, suis ces repères. Ce sont des noms internes à cette version. Ils ne constituent pas une interface de ligne de commande.

1. Pars d’une composition valide de la version cible. Vérifie le dossier des médias, la durée, la piste de composition, son bloc et sa connexion à la sortie. Repère le nœud `CompositionR21` dans le graphe actif par sa fonction et son identifiant. Sa position dans la liste peut varier.
2. Charge chaque ZIP avec `AnimationEngineR30.LoadZip` pour obtenir les réglages réellement lus. Affecte ensuite les notes et les états initiaux. Place ces réglages dans `ScenesR30`. Si tu utilises un modèle d’exemple, écarte de la nouvelle composition les anciennes prises, pistes et références devenues inutiles.
3. Renseigne `CommandsR30` avec des événements `AnimationCommandR30`. `Time` est en secondes. `Scene` contient l’**Id** de la scène, `Layer` le **nom exact** du calque. Pour une action globale, la convention des épisodes est d’indiquer le nom de la scène dans `Layer`. Conserve les références MIDI utiles.
4. Trie par date en gardant l’ordre des événements simultanés. Évite les commandes tardives adressées au plan précédent, car le lecteur peut le sélectionner de nouveau. Dans une même composition, le lecteur de scènes utilise une seule scène active. Pour deux actions visibles ensemble, utilise deux calques de cette scène.
5. Si le projet contient à la fois le studio `StudioR49` et une composition dans le graphe de rendu, vérifie leur correspondance avec le bon module. Dans les épisodes de référence, la composition est aussi portée par le graphe du bloc `Fx939.Graph15`. Contrôle les identifiants, les scènes, les événements et les réglages au niveau du bloc, de la piste concernée et du studio. Ne remplace pas les compositions indépendantes.
6. Ajoute les pistes audio et les blocs à leur position réelle. Vérifie la durée totale, les éventuels décalages de bloc et les repères de tempo. Utilise le sérialiseur natif `FilesR3.SaveProject` pour le nouveau livrable et rouvre-le avec `FilesR3.LoadProject`. En R36, le projet comporte notamment `Version`, `MediaRoot` et `Montage`. Ces trois noms seuls ne suffisent pas à fabriquer un projet valide.

| Action de relecture | Effet attendu |
|---|---|
| `Afficher`, `Repos`, `Masquer` | Afficher la scène à son état initial, réinitialiser la scène ou retirer la scène active |
| `Jouer`, `Alternative`, `Figer` | Jouer la séquence principale, l’alternative ou la principale avec arrêt sur la dernière pose |
| `Tenir`, `Relâcher`, `Arrêter` | Reproduire le maintien, son relâchement ou l’arrêt du calque |
| `Position` | Appliquer les coordonnées résolues dans `X` et `Y` |
| `Valeur layer.image` | Écrire le numéro de pose 1 à N dans `X` |
| `Valeur layer.speed`, `Valeur layer.opacite`, `Valeur global.luminosite` | Écrire le multiplicateur, le pourcentage ou la luminosité dans `X` |
| `Image` ou `Vitesse` | Ancienne commande attendue en valeur de contrôleur dans `Value`. À distinguer des commandes `Valeur …` |

Les commandes `Valeur …` mémorisent la valeur **après** application de la courbe. Changer une affectation MIDI ne recalcule pas une prise existante. Pour modifier un film déjà monté, recalcule uniquement les événements concernés.

### 5C. Programmer les mouvements et les raccords

- **Parole.** Calcule les dates de bouche à partir de la réplique définitive. Coupe sur un portrait quelques images avant le premier mot et retrouve le plan large après la réaction. Garde des espaces de silence pour les regards et les gestes.
- **Écran.** Utilise un fond avec une surface libre, un calque de contenu et une main au premier plan. Associe chaque déplacement de souris à une position du curseur et à une vue correspondante du modèle. En direct, un même CC peut adresser plusieurs cibles. Dans le film, écris leurs valeurs au même instant.
- **Cadrage.** Pour un zoom centré sur une scène de 1920 × 1080 agrandie à 110 %, passe à 2112 × 1188 avec une origine à −96, −54. Anime ensemble `global.w`, `global.h`, `global.x` et `global.y`. Vérifie les coins en cas de rotation.
- **Retrait d’un objet.** Avant le geste, place l’objet sur son support. À l’instant où la main le recouvre, ramène l’opacité de cet objet à zéro et montre la pose qui le tient. Garde la même orientation au plan suivant.
- **Musique.** Fais dépendre une lumière locale de la vélocité du kick, une autre du decay de la caisse claire et une lumière diffuse de l’ouverture du filtre. Prévois une montée, une retombée et le retour à l’état neutre. Pour retrouver les mêmes mouvements à chaque rendu, conserve les événements calculés, y compris les décalages aléatoires de la foule.

### 5D. Illustrer une narration enregistrée

**Écouter et repérer.** Si l’utilisateur fournit un enregistrement, pars de la prise réelle. Repère les changements d’idée, les mots importants, les pauses, les accents et les réactions visibles. Vérifie les noms, les nombres et les passages ambigus. Si tu ne peux pas analyser l’enregistrement, demande une transcription, idéalement minutée. Avec le texte seul, indique que les durées sont provisoires et ne prétends pas avoir entendu le débit ou les intonations.

**Proposer les passages clés.** Avant de créer les médias, présente une courte feuille de montage. Pour chaque passage retenu, précise le temps, l’idée à faire comprendre, ce qui apparaît à l’écran, la place du narrateur, le son et les ressources à créer ou à réutiliser. Indique les passages que tu laisserais simplement au narrateur. L’utilisateur peut alors demander « illustre seulement le deuxième passage » ou « garde mon visage partout ». S’il a déjà autorisé la réalisation et les moyens, utilise ce découpage pour avancer.

**Exemple fictif** pour une personne qui raconte une panne en montagne. Les dates illustrent le principe et doivent être remplacées par celles de sa prise.

| Temps | Repère vocal | Scène et narrateur | Son et ressources |
|---|---|---|---|
| 00:00–00:07 | « On aurait dû faire demi-tour. » | Garder le visage plein cadre et laisser passer le regard avant la coupe. | Conserver le souffle et le silence de la prise. |
| 00:07–00:21 | « Après le troisième lacet… » | Tracer l’itinéraire sur la carte fournie. Réduire la vidéo du narrateur en médaillon à droite, loin du tracé. | Faire entrer le moteur de la banque fournie, sous la voix. Animer le tracé sans générer une nouvelle carte. |
| 00:21–00:26 | « Et là… plus rien. » | Passer au tableau de bord en plein écran. Faire tomber l’aiguille pendant la pause. | Couper le moteur au mot « là ». Garder la voix et le silence suivant. |
| 00:26–00:39 | « J’ai fait semblant de m’y connaître. » | Remplacer le visage par un Parl’Anim en médaillon, au même emplacement. Hausser un sourcil pendant que le capot s’ouvre. | Piloter la bouche avec la prise originale. Réutiliser le portrait autorisé ou prévoir son coût. |
| 00:39–00:46 | Le narrateur éclate de rire | Revenir à la vidéo originale au même instant, puis au plein cadre. | Garder le rire entier et attendre sa fin pour reprendre la musique. |

### 5E. Réaliser les changements de médaillon

1. **Garder une seule horloge.** Conserve la narration sur une piste continue. Si la vidéo contient déjà cette voix, évite de la doubler. Lorsqu’on cache le narrateur, laisse son image avancer dans le temps du montage.
2. **Préparer les dispositions.** Dans la composition, distingue l’illustration principale, la vidéo du narrateur et le portrait animé. Prépare les états utiles en pleine image, en incrustation vidéo, en incrustation Parl’Anim ou sans médaillon. Avec un enregistrement audio seul, propose l’avatar ou le plein écran illustré. N’invente pas de vidéo du narrateur.
3. **Soigner le cadrage.** Place le médaillon au-dessus de l’illustration. Essaie une largeur proche du quart de l’image, adapte-la au visage et au format de sortie. Utilise un masque rond ou arrondi si disponible. Garde les yeux visibles, respecte les proportions et réserve une zone pour les sous-titres.
4. **Raccorder les scènes.** Programme les changements de disposition et de visibilité au repère vocal choisi. Aligne échelle, regard et centre du visage entre vidéo et avatar. N’affiche qu’un des deux à la fois, sauf pendant une transition voulue. Calcule les poses depuis la voix isolée selon le chapitre 6A. Au retour, retrouve la bonne image de la vidéo et la bonne syllabe.
5. **Tester les raccords.** Lis quelques secondes avant et après chaque bascule, puis démarre directement au milieu de la scène. Vérifie l’absence d’écho, de bouche résiduelle, de reprise au début de la vidéo ou de masque qui recouvre une information. Si un effet doit être préparé à l’extérieur, indique quelle partie restera modifiable dans Snkoz.

## 6. Synchroniser voix, musique et image

### 6A. Voix et Parl’Anim

Prépare une piste par personnage et une piste de bruitages. Une méthode simple consiste à rendre tous les WAV depuis le début du film, silences compris, puis à les placer à zéro. Si les WAV sont des répliques isolées, positionne chaque bloc à sa date. Ne cumule pas les deux décalages. Évite aussi de faire entendre en même temps les pistes et leur prémix.

Pour les bouches, analyse la voix seule avec la fonction MIDI Parl’Anim. Réserve un canal par personnage et vérifie l’unité de numérotation de l’outil. L’interface MIDI affiche normalement les canaux 1 à 16, certains traitements internes les comptent depuis zéro.

Deux méthodes ont été utilisées dans les épisodes de référence.

| Méthode | Mise en œuvre |
|---|---|
| Portrait réutilisable Parl’Anim | Préparer les banques de poses et leur preset de sortie `.ukfxpreset`. Dans le réglage de référence, le CC 20 choisit la bouche et le CC 21 porte l’intensité. Les trois banques correspondent aux vélocités 0–49, 50–89 et 90–127 |
| Gros plan intégré à Animaclic | Générer un fond de portrait et un calque local aligné. Regrouper les formes de bouche en quatre poses, puis inscrire `Valeur layer.image` seulement quand la pose change. Rétablir le repos avant de quitter le plan |

Dans le premier réglage, les neuf valeurs du CC 20 sont 0, 16, 32, 48, 64, 80, 96, 112 et 127. Pour une adaptation à quatre poses, on peut regrouper repos et lèvres fermées, dents et voyelles étirées, bouche ouverte, bouche arrondie. Vérifie les consonnes et les silences à l’écoute. Une fois la bouche inscrite dans le montage, modifier le fichier MIDI seul ne change plus les poses du film.

**Choix des voix.** Pour une fiction, définis pour chaque personnage un timbre, un débit et une intention. Conserve une référence de jeu entre les scènes. Utilise les prises fournies ou, si nécessaire, un moteur vocal disponible dans la langue voulue. Un moteur local externe peut fournir les WAV à Snkoz. Vérifie les conditions des modèles et des voix avant diffusion. Ne reproduis une voix réelle qu’avec autorisation. Teste les noms propres, les émotions, les chuchotements et les silences avant de produire toutes les répliques.

### 6B. Musique General MIDI

Sépare les **commandes visuelles**, les **voix et bruitages** et la **partition musicale**. En R36, la banque General MIDI du rendu reçoit un fichier MIDI musical dédié. Les commandes Animaclic ne sont pas envoyées au synthétiseur. Pour qu’une même note déclenche un son et une lumière, utilise ses dates dans les deux parcours.

- Dans le montage, utilise **MIDI…** dans les options de rendu ou **Musique GM…** dans l’export de composition. Active **Inclure l’audio**. Vérifie le gain et le départ en secondes. La préécoute en direct ne reproduit pas automatiquement le rendu GM hors ligne.
- Le réglage natif `MusicGM36` contient notamment `Enabled`, `Name`, `Midi` avec le fichier musical encodé en Base64, `GainDb` et `Offset`. Utilise un SMF 0 ou 1 en pulsations par noire, au maximum 16 Mio et un million d’événements. Le canal 10 accueille les percussions GM. Les SysEx sont ignorés.
- Utilise un fichier musical fourni ou autorisé pour le projet. Si la musique manque, laisse la plage silencieuse et identifie-la dans la feuille de montage.

### 6C. Exemple de remplacement musical

À tempo constant, une noire dure 60 divisé par le nombre de BPM. À 144 BPM en 4/4, une mesure dure 1,6667 seconde, soit exactement 40 images à 24 images/s. Une démo de 36 mesures dure 60 secondes. Si elle commence après 44 mesures, elle va de l’image 1 760 incluse à l’image 3 200 exclue, en comptant depuis zéro. Avec des changements de tempo, calcule les dates en suivant chaque segment de la carte de tempo.

Pour une prise matérielle ultérieure, fournis si demandé une version d’écoute GM et une version dont seule la musique à remplacer est retirée. Préserve les voix et les bruitages qui traversent la plage. Précise le tempo, le premier temps, la fin et la cadence du film. Vérifie aussi la queue des effets au raccord.

### 6D. Choisir la couleur sonore

La section 6B décrit une possibilité de rendu. Le General MIDI n’est pas imposé. Selon l’intention et les moyens, utilise les compositions fournies, des instruments acoustiques, des échantillons, de la synthèse, une musique originale générée avec accord ou des instruments virtuels rendus en WAV dans un hôte externe. Ne suppose pas qu’un module externe est installé ou directement pris en charge par Snkoz.

Prévois où la musique commence, se transforme, s’interrompt et revient. Compose pour l’action et l’émotion. Essaie par exemple de transformer le rythme d’une machine en percussion, puis de laisser seulement son bruit mécanique après la coupe. Pour une narration, préserve la compréhension des mots et les respirations. Sépare voix, ambiances, effets et musique afin de pouvoir les doser ou les remplacer. Conserve les références des sons utilisés.

## 7. Contrôler et livrer

### 7A. Vérifications avant livraison

| Contrôle | Si le résultat est incorrect |
|---|---|
| Le ZIP se rouvre, toutes les images et les alternatives sont chargées | Vérifier les chemins internes, les noms, le nombre de poses et le budget de pixels |
| Les clics atteignent la bonne cible et les actions indépendantes peuvent se superposer | Examiner l’ordre de dessin, les rectangles de clic et les calques transparents |
| Les commandes répondent au minimum, au milieu, au maximum puis au retour | Vérifier canal, CC, plage, courbe, conflits et comportement au relâchement |
| L’ensemble retrouve chaque ZIP et les notes après réouverture | Vérifier la racine de bibliothèque et les affectations faites après import |
| Le film montre la bonne scène en lecture continue et en accès direct | Vérifier `Afficher`, le tri à temps égal, les identifiants, les commandes tardives et le graphe du bloc |
| La voix et la bouche restent synchronisées | Vérifier la piste isolée, le départ des WAV, le canal et le retour au repos |
| Le rendu contient voix, effets et musique sans doublage | Vérifier l’inclusion audio, les blocs actifs, le MIDI musical intégré, son gain et son décalage |
| L’extrait correspond à la même plage du film | Reconstruire les événements antérieurs à la coupe avant de rendre la première image |

Pour un film, contrôle le MP4 livré, sa définition, sa durée, la cadence et le nombre d’images. Écoute les passages clés. Examine les changements de plan, les instants de contact et la dernière image. En cas d’erreur, conserve le détail dans un fichier `.log`. Distingue clairement vérification des fichiers, relecture native, rendu, essai en direct et essai matériel.

**Contrôle artistique et budget.** Vérifie que le premier plan donne envie de poursuivre, que chaque illustration sert le propos et que les changements de rythme restent perceptibles. Pour une narration, contrôle les passages clés du tableau 5D avec et sans médaillon. Compare les ressources créées aux moyens convenus. Signale les coûts inconnus, les traitements externes et les contrôles que tu n’as pas pu effectuer.

### 7B. Organisation conseillée

Regroupe le projet, l’ensemble, les ZIP et les WAV référencés dans `Projet/`. Utilise `Musique/` pour les fichiers musicaux, `Rendus/` pour les vidéos et les sous-titres, `Sources/` pour les images et les répliques, `Controles/` pour les vérifications et `Documentation/` pour la notice. Adapte les chemins au projet réel. Ne mets aucun chemin personnel dans un exemple destiné à être distribué.

Dans ta réponse, donne d’abord le lien vers ce que l’utilisateur veut ouvrir. Ajoute les commandes essentielles ou les repères de montage, puis les limites rencontrées. Indique les éléments réellement calculés, simulés ou testés sur le matériel. Par exemple, distingue une interface reconstituée avec un vrai modèle 3D d’une capture du logiciel en fonctionnement.

### 7C. Repères pour revérifier une autre version

Si les sources sont disponibles, cherche ces fichiers par leur nom dans la version ciblée.

| Sujet | Références de la version R36 |
|---|---|
| ZIP, images, clics et fins | `AnimationEngineLoadR30.cs`, `AnimationEngineImageR30.cs`, `AnimationEngineR30.cs`, `VideoAnimation941.cs` |
| Affectations, propriétés et pitch bend | `AnimationPackR30.cs`, `Response35.cs` |
| Ensembles et chemins de bibliothèque | `Library33.cs` |
| Projet, graphe et relecture | `EffectsR3.cs`, `Graph15.cs`, `CompositionR21.cs`, `SceneRender32.cs` |
| Analyse de voix et pistes | `VoiceEngineR8.cs`, `VoiceTrackR24.cs` |
| Musique et rendu hors ligne | `GmOffline36.cs`, `RenderRangeR3.cs`, `Exemple/Lampe.modele.json` |

Ce guide est indépendant des fichiers d’un épisode particulier. L’utilisateur peut maintenant fournir son sujet, ses références et le résultat qu’il souhaite obtenir.
