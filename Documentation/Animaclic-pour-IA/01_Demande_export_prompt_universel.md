> **Historique R31.** Cette demande décrit l’origine du bouton. Pour générer une scène ou un film, commence par le [guide de démarrage](README.md).

# Snkoz — Ce que j’attends de l’export de prompt IA

Demande de da23real · Référence examinée dans Snkoz VA02.09 R31

## 1. Le malentendu

Je veux pouvoir ouvrir Snkoz, copier un prompt qui explique à une IA comment fabriquer un pack compatible, puis lui décrire librement ce que je veux animer. Je dois pouvoir le faire dès le lancement, même sans scène préparée.

Dans le prompt obtenu avec l’exemple « La fabrique », l’IA reçoit déjà 3D Girl qui parle, Bip qui danse et une presse qui imprime, avec leurs dimensions, positions, cadences et nombres d’images. Elle reçoit aussi une consigne de remplissage à la place du décor et un style cartoon. Elle en déduit que je veux refaire cette scène et que je dois compléter sa fiche technique.

Ces données ont un sens dans leur scène d’origine. Par exemple, les 160 × 90 pixels de « 3D Girl • Parole » correspondent à sa bouche. La grande zone cliquable permet de déclencher la parole en cliquant sur le personnage. En reprenant ces valeurs hors contexte, l’IA a cru que le personnage entier devait tenir dans 160 × 90 pixels.

## 2. Le parcours que je veux

1. Je copie depuis Snkoz un texte autonome qui décrit le fonctionnement interactif et le format du ZIP.
2. Je le colle dans une conversation avec une IA qui ne connaît pas Snkoz. Je peux donner mon sujet dans le même message ou dans le suivant.
3. Je peux simplement demander « Je veux une animation pour que 3D Girl explique le problème des surplombs en impression 3D. »
4. L’IA conçoit la scène, choisit les démonstrations utiles et décide ce qui doit pouvoir être déclenché séparément pendant que je parle. Elle détermine les calques, les positions, les zones et les cadences.
5. Je récupère le ZIP complet et je l’ouvre dans Snkoz. Je garde la main sur le moment où chaque action démarre.

## 3. Ce que l’export doit contenir

### 3A. Une partie permanente

Un seul texte copiable explique le principe du direct, la pose de repos, les commandes indépendantes, la différence entre un calque et sa zone cliquable, le format de scene.json, les ressources et les contrôles à faire. Le fichier 02 contient une proposition prête à essayer.

### 3B. Une demande créative facultative

Si j’ai déjà saisi une demande, la joindre à la fin, dans mes mots. Si elle est vide, le texte doit permettre à l’IA d’attendre mon prochain message sans inventer une scène. Je peux préciser le style, la résolution, les actions ou fournir des références. Je n’ai pas à remplir une fiche par objet.

Séparer le rendu visuel de la résolution. « Photoréaliste » et « cartoon 2D » indiquent le rendu. « 1920 × 1080 » indique les dimensions. Une IA externe ne connaît pas automatiquement 3D Girl ni son logement. Je peux lui joindre les photos utiles.

### 3C. La scène ouverte

L’export universel doit rester identique quelle que soit la scène chargée, à demande et options explicites égales. Si l’export actuel reste disponible, je propose de le distinguer sous le nom « Décrire la scène actuelle ». Les prompts séparés par objet peuvent rester utiles pour une retouche ciblée.

## 4. Comment vérifier que le problème est réglé

| Essai | Résultat attendu |
|---|---|
| Copier sans ZIP chargé et sans sujet | L’IA comprend le format et attend la demande. Aucun décor à compléter. |
| Charger La fabrique et recopier le prompt universel | Aucune reprise de Bip, de la presse, des coordonnées, du style ou des cadences de l’exemple. |
| Donner uniquement le sujet des surplombs | L’IA peut proposer et produire une démonstration pilotable sans demander les rectangles ni le nombre de poses. |
| Demander trois actions indépendantes | Le personnage, le chat et le store ont chacun leur commande. Lancer le chat ne relance ni le store ni le personnage. |
| Demander simultanément un rendu photoréaliste et du Full HD | Les deux indications sont conservées sans ajout d’une consigne cartoon contradictoire. |

## 5. Repères pour le projet

Dans V02/V02R31/Sources/Windows, AnimationPromptR30.cs construit les textes et reprend les paramètres des calques. AnimationEngineLoadR30.cs interprète le ZIP. AnimationEngineR30.cs gère la lecture. La documentation LIVRAISON_R31.md décrit les commandes en direct. Les réglages de fin de lecture restent du côté de Snkoz dans cette version.

Cette note décrit la demande fonctionnelle. Elle ne demande aucune modification du moteur de lecture ni du format ZIP.
