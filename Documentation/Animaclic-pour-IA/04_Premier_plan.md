# Premier plan • une lampe dans un atelier

Ce petit banc d’essai R36 sert à vérifier la chaîne de travail avant de produire un épisode. Il est autonome, sans compte, sans contrôleur et sans bande-son.

**[Ouvrir la scène ZIP](Exemple/Lampe.zip)** · **[Voir le résultat attendu en MP4](Exemple/Lampe.mp4)** · [Modèle de projet R36](Exemple/Lampe.modele.json)

## 1. Essayer à la souris

Dans la préparation Animaclic de Snkoz, choisis **Ouvrir ZIP…**, puis `Lampe.zip` sans le décompresser. Active le mode de test au clic. Clique sur la lampe, au centre de l’image, légèrement au-dessus du milieu. Le clic gauche allume la lampe et le clic droit l’éteint. Chaque action laisse sa dernière pose en place. Cliquer sur le mur ne doit rien déclencher.

Le ZIP contient un décor et quatre PNG transparents. Le calque `Halo` commence en (480, 100) et occupe 960 × 800 pixels. Son rectangle de clic ne couvre que le luminaire. `Frames` va du noir à la pleine lumière en quatre poses, `AltFramesR34` effectue le retour en trois poses et `End31` vaut 2. La pose éteinte est entièrement transparente. Le calque reste présent pour recevoir le prochain clic.

## 2. Transformer une photo en plan animé

Demande à l’IA de conserver la photo comme fond en 1920 × 1080 ou de proposer un recadrage si le format diffère. Indique l’emplacement de la lampe et les surfaces qui réfléchissent la lumière. Fournis une photo sans filigrane que tu es autorisé à employer. Si la lampe est déjà allumée, prévois une version du décor éteinte.

L’IA prépare le halo sur fond transparent à l’emplacement voulu. Les bords s’estompent avant les limites du calque. Masque les objets qui passent devant la lampe. Le zoom peut s’appliquer à toute la scène. L’éclat doit rester local, en faisant varier `layer.opacite` sur `Halo`. Un réglage `global.luminosite` toucherait aussi le reste du décor.

| Temps | Événement du film | Contrôle |
|---|---|---|
| 0 s | `Afficher`, pose 4, opacité 0 % | Fond intact |
| 0 à 6 s | Zoom progressif de 100 à 110 % | Cadre centré, lampe et halo restent solidaires |
| 2,00 s | Opacité 100 % | Premier éclair |
| 2,20 s | Opacité 25 % | Vacillement bref |
| 2,32 à 2,80 s | Remontée progressive à 90 % | Lumière stabilisée |
| 6 à 8 s | Plan fixe | Dernière pose stable |

À 25 images/s, le plan compte 200 images. Le MP4 illustre le montage programmé. Un clic seul joue les poses du ZIP. Il ne reproduit ni le zoom ni les horaires du tableau.

## 3. Recréer le projet natif sur le PC de destination

Extrais le [kit IA](https://github.com/da23real/Snkoz/releases/download/beta-va02.09-r36/Snkoz-Animaclic-IA.zip) dans un nouveau dossier sur Windows. Garde `Lampe.zip` fermé. Le fichier `Lampe.modele.json` contient un vrai projet de démonstration R36 où les chemins locaux ont été remplacés par deux repères. Tu peux demander à l’IA de faire l’étape ci-dessous si elle a accès aux fichiers.

Ouvre PowerShell **dans le dossier Exemple**, là où se trouvent `Lampe.zip` et `Lampe.modele.json`. Les commandes suivantes préparent un nouveau fichier. Si `Lampe.snkozproject` existe déjà, elles refusent de l’écraser.

```powershell
$dossier = (Get-Location).Path
$modele = Get-Content -LiteralPath './Lampe.modele.json' -Raw -Encoding UTF8
$zip = (Resolve-Path -LiteralPath './Lampe.zip' -ErrorAction Stop).Path
$projet = Join-Path $dossier 'Lampe.snkozproject'
$texte = $modele.Replace('"__DOSSIER__"', (ConvertTo-Json -InputObject $dossier -Compress))
$texte = $texte.Replace('"__SCENE_ZIP__"', (ConvertTo-Json -InputObject $zip -Compress))
if ($texte.Contains('__DOSSIER__') -or $texte.Contains('__SCENE_ZIP__')) { throw 'Chemin manquant' }
$flux = [IO.File]::Open($projet, [IO.FileMode]::CreateNew, [IO.FileAccess]::Write)
try {
    $octets = [Text.Encoding]::UTF8.GetBytes($texte)
    $flux.Write($octets, 0, $octets.Length)
} finally {
    $flux.Dispose()
}
Get-Item -LiteralPath $projet
```

Ouvre ensuite `Lampe.snkozproject` dans Snkoz R36. Pour changer de PC, extrais à nouveau le kit au nouvel endroit et recrée cet exemple. R36 vérifie que `MediaRoot` existe. Déplacer le fichier seul peut donc empêcher sa réouverture.

### 3A. Ce que l’IA doit adapter pour un autre sujet

1. Lis `Lampe.modele.json` en UTF-8. Conserve les objets inconnus et leur profondeur. Remplace la valeur `__DOSSIER__` par le chemin absolu du dossier média et les trois valeurs `__SCENE_ZIP__` par le chemin absolu du ZIP. Échappe les chemins avec un encodeur JSON. La commande ci-dessus conserve le texte du modèle hors de ces quatre valeurs.
2. Pour une première variante, conserve les noms des fichiers, le calque `Halo`, les quatre poses, les trois poses alternatives et les dimensions du pack. Remplace le décor et les poses dans **un nouveau ZIP**. La chronologie du film se trouve dans le projet. Un changement du seul `scene.json` ne remplace pas les réglages déjà mémorisés dans le projet.
3. Pour ajuster les événements, repère `Montage.StudioR49` et le nœud de composition portant l’identifiant `Montage.StudioModuleR49` dans `Montage.Blocks[0].Fx939.Graph15.Nodes` ainsi que dans `Montage.Tracks[0].Fx.Graph15.Nodes`. Dans cet exemple précis, le nœud a `Kind` égal à 11. Les deux champs `CompositionR21` et le studio doivent conserver les mêmes listes `ScenesR30` et `CommandsR30`. Les trois exemplaires du plan comportent chacun 677 commandes. Ne modifie pas les autres nœuds.
4. Si les noms, positions ou poses changent, répercute-les dans les calques des trois listes de scènes. Pour un autre plan, fixe un identifiant unique, puis adresse-le dans `Scene` et inscris `Afficher` au moment de la coupe. Les numéros de pose démarrent à 1. Les champs `Time` sont en secondes. Garde l’ordre des événements de même date. Pour allonger cet exemple à une seule piste, ajuste aussi `Montage.Duration` et la durée du bloc.
5. Contrôle le résultat dans Snkoz, en lecture depuis le début et en sautant dans le plan. Si tu as seulement vérifié les données, indique-le. Pour les règles d’un épisode avec plusieurs scènes, des voix et des commandes, poursuis avec [le guide 03](03_Guide_IA_Snkoz_Animaclic.md).

Le MP4 de référence a été encodé avec FFmpeg à partir des 200 images du moteur de scène. Il ne contient pas de son.

## 4. Ajouter une musique ou une voix

Pour le test sonore, joins un fichier musical MIDI standard 0 ou 1 autorisé, en pulsations par noire. Par exemple, pour placer à 2 s un repère situé à 0,5 s dans ce fichier, choisis un départ de 1,5 s dans **MIDI…** du rendu ou **Musique GM…** de l’export de composition. Coche **Inclure l’audio**, règle le gain et contrôle l’extrait exporté. Les dates des commandes de lumière restent indépendantes de la musique.

Pour un dialogue, ajoute un WAV par voix et vérifie les silences. Une bouche requiert ses poses et une piste de commandes synchronisée, comme expliqué au [chapitre 6 du guide](03_Guide_IA_Snkoz_Animaclic.md). Le projet de démonstration livré ici est volontairement silencieux.
