# FUTHARK'S ADVENTURE - *A Motion Twin Tribute*

Octobre 2026

**Auteur :** [À COMPLÉTER]

**Engine :** Unity 6 (C#)

**Support :** PC (prototype) - expansion possible sur console et/ou téléphone

**Genre :** Roguelike - Tour par tour - Grid based

**USP :** [TBA]

---

## Table des matières

1. Profil du jeu
2. Univers et récit
3. Gameplay
4. Personnage et contrôles
5. Items et inventaire
6. Ennemis et obstacles
7. Niveaux et génération
8. Interface
9. Direction artistique et audio
10. Prototype

---

## 1. Profil du jeu

### 1.1 Introduction

Futhark's Adventure est un roguelike en 2D vue du dessus, au tour par tour, dans l'univers de la mythologie nordique. Le joueur incarne Futhark, un.e guerrier.e mort.e au combat et accueilli.e au Valhalla, qui doit relever un défi lancé par Odin : traverser les autres royaumes, y vaincre des figures notoires, puis affronter Odin lui-meme.

L'expérience visée est celle d'une tension permanente de gestion de ressources. Dans la lignée de Rogue, le temps ne s'arrête jamais : chaque action du joueur déclenche un tour de jeu, les ennemis jouent en même temps que lui, et chaque tour consomme une unité de nourriture. Le joueur doit en permanence arbitrer entre explorer pour looter et avancer vers la sortie avant d'être à court de ressources.

Le jeu se veut lisible, rejouable et compétitif : chaque run repart de zéro, et l'objectif ultime est de faire le meilleur score possible pour grimper au leaderboard.

### 1.2 Résumé du flux de jeu

Le joueur démarre une run au Valhalla, puis descend d'étage en étage. Les étages, générés procéduralement, sont regroupés en biomes (un par royaume), chacun terminé par un boss. Après le dernier royaume, le joueur retourne en Asgard pour affronter Odin. La run se termine par la mort du personnage ou par la victoire contre Odin ; le score est alors enregistre au leaderboard et une nouvelle run peut commencer.

Le détail des boucles de jeu est au chapitre 3.

### 1.3 Paramètres généraux

| Élément | Choix |
|---|---|
| Perspective / caméra | 2D, vue du dessus, grid based |
| Direction artistique | Pixel art, ambiance nordique, une tonalité adaptée à chaque biome |
| Contrôles | Clavier/souris (proto) ; manette et tactile ensuite selon le support |
| Rythme | Tour par tour : 1 action du joueur = 1 tour de jeu = 1 action de chaque ennemi |
| Durée d'une run | [À DÉFINIR] |
| Format d'écran | 16:9 (paysage), variante portrait envisagée pour le téléphone |

### 1.4 Jeux de référence

- **Rogue** - A.I. Design
- **Kanji's Adventure** - Motion Twin
- **OneBit Adventure** - Galactic Slice

## 2. Univers et récit

### 2.1 Contexte narratif

Futhark est un.e guerrier.e mort.e au combat. Son genre n'est volontairement pas défini : le texte du jeu utilise une écriture épicène afin que chaque joueur puisse s'identifier au personnage. Digne d'un trépas glorieux, iel est accueilli.e au Valhalla, le grand hall d'Asgard, ou reposent les héros.

Futhark étant déjà mort, la mort n'est pas une fin définitive : c'est ce qui justifie, dans l'univers, qu'une nouvelle run puisse recommencer après chaque défaite. Chaque run est une nouvelle tentative de relever le défi.

### 2.2 Le défi d'Odin

Odin lance à Futhark un défi dont la forme exacte reste [À DÉFINIR] (concours, épreuve initiatique, ou autre). Son principe est fixe :

- aller dans chacun des **8 autres royaumes** ;
- y vaincre une **personne notoire**, qui joue le rôle de boss du royaume ;
- y récupérer un **objet unique** (artefact) ;
- puis revenir en **Asgard** et affronter **Odin** lui-meme, boss final du jeu.

### 2.3 Structure de la progression

Les neuf royaumes de la mythologie nordique, reliés par l'arbre-monde Yggdrasil, structurent le jeu. Chaque royaume correspond à un **groupe d'étages** et possède :

- un **biome propre** (décor, ambiance, mécaniques de biome éventuelles : [À DÉFINIR]) ;
- un **set de monstres endémiques** (chapitre 6) ;
- un **boss**, la personne notoire du royaume, affronté au dernier étage du biome ;
- un **artefact** à récupérer (chapitre 5) ;

L'ordre dans lequel les royaumes sont traversés est [À DÉFINIR]. Asgard est à la fois le point de départ (Valhalla) et le point d'arrivée (combat contre Odin).

### 2.4 Les neuf royaumes

Ce tableau est la référence unique pour les royaumes, leurs boss et leurs artefacts.

| Royaume | Ambiance | Pistes de décor | Boss | Artefact |
|---|---|---|---|---|
| Asgard | Royaume des dieux Ases : grandeur, splendeur | Valhalla (hall des héros), Bifrost (pont arc-en-ciel gardé par Heimdall) [À DÉFINIR] | **Odin** (dieu Ase), boss final | - |
| Alfheim | Royaume des Elfes, associé à la lumière : douceur, cosmos, sagesse, beauté, magie | [À DÉFINIR] | **Freyr** (dieu Vane) | [À DÉFINIR] |
| Vanaheim | Royaume des dieux Vanes : fertile, paisible, nature, magie | [À DÉFINIR] | **Njord** | [À DÉFINIR] |
| Muspelheim | Monde primordial du feu | [À DÉFINIR] | **Surtur** ("géant") | [À DÉFINIR] |
| Midgard | Royaume des humains, entouré d'un océan infini | Mer, rivages, terres humaines [À DÉFINIR] | **Jormungandr** (le serpent) | [À DÉFINIR] |
| Niflheim | Monde primordial de glace, de froid extrême et de brumes : force primordiale, pureté, danger, "épreuves" et "métamorphoses" | Glace, neige, brumes, rivières Elivagar, source Hvergelmir, obscurité [À DÉFINIR] | **Nidhogg** (dragon) | [À DÉFINIR] |
| Jotunheim | Royaume des "géants" : sauvage, rocheux | Forêts, montagnes [À DÉFINIR] | [À DÉFINIR] - candidats : Thrym, Hrungnir, Utgarda-Loki, Thjazi | [À DÉFINIR] |
| Helheim | Royaume souterrain des morts de causes naturelles ou de vieillesse | [À DÉFINIR] | **Hel** (déesse) | [À DÉFINIR] |
| Svartalfheim (Nidavellir / Myrkheim) | Royaume souterrain des Nains et des elfes noirs : artisanal, obscur, forge, magie, armes puissantes | Souterrains, forges [À DÉFINIR] | **Andvari** (roi sorcier) | Associés : Mjolnir, Brisingamen |

Notes :
- Svartalfheim : [TODO: À approfondir quel nom, quelles différences ?]

### 2.5 Mythes et artefacts [WIP - TODO: approfondire le lore pour en tirer un arc narratif]

**Ymir et la création de Midgard.** Ymir est l'ancêtre des géants, né de la rencontre des glaces de Niflheim et des flammes de Muspelheim. Son corps a servi à créer Midgard (tué par Odin et ses adelphes). Sa chair est devenue la terre, son sang les mers, et ses sourcils une barrière protectrice. Cette barrière protege les humains des "géants" et explique la relation conflictuelle entre les deux peuples.

**Artefacts et reliques envisagés** (leur attribution aux royaumes est [À DÉFINIR]) :

| Artefact | Origine / effet envisagé |
|---|---|
| Mjolnir | Marteau magique de Thor |
| Brisingamen | Collier de Freyja : charme et soutien d'armée |
| Ceinture de force | [À DÉFINIR] |

L'effet en jeu des artefacts est traité au chapitre 5.

## 3. Gameplay

Le jeu repose sur trois boucles imbriquées : le **tour de jeu** (quelques secondes), l'**étage** (quelques minutes) et la **run** (session complète).

### 3.1 Boucle du tour (boucle principale)

Le jeu est un roguelike au sens de *Rogue* : le temps ne progresse que lorsque le joueur agit.

1. Le joueur choisit une action (se déplacer, attaquer, utiliser un item...). La liste des verbes et leur coût sont au chapitre 4.
2. L'action est exécutée : c'est le **tour de jeu**.
3. Chaque ennemi actif accomplit alors **un tour** : un déplacement **ou** une attaque (chapitre 6).
4. Le coût du tour est prélevé sur les ressources du joueur (voir 3.2).
5. Le jeu attend la prochaine action du joueur.

Dans l'univers du jeu, tout le monde agit **en même temps**. Pour le calcul, les actions sont résolues dans un ordre établi (voir chapitre 6).

### 3.2 Économie du tour : la nourriture

Chaque tour de jeu coûte **1 unité de nourriture**. La nourriture est la ressource qui limite le temps d'exploration : elle empêche le joueur de fouiller indéfiniment.

- Si le joueur n'a plus de nourriture, chaque tour coûte **1 point de vie (PV)** à la place : c'est la **famine**.
- La nourriture se récupère en la trouvant (loot, marchands). Le stock de départ est donné au chapitre 4.
- Un item peut convertir de la nourriture en PV (chapitre 5).

### 3.3 Boucle de l'étage

```
Entrée -> Visite (loot) -> Rencontres -> Sortie
```

1. **Entrée** : le joueur arrive par une case d'une pièce.
2. **Visite** : il fouille l'étage pour trouver du loot (nourriture, items, équipement, monnaie).
3. **Rencontres** : il croise des **monstres** (combat) ou des **marchands** (achat d'items contre de la monnaie).
4. **Sortie** : il localise la sortie de l'étage et la prend pour passer à l'étage suivant.

La tension centrale est un arbitrage permanent : fouiller plus (plus de loot, donc plus de score et de survie) coûte de la nourriture et expose à plus de combats, alors qu'avancer vite économise des ressources mais laisse du loot derrière.

La structure d'un étage et sa génération sont décrites au chapitre 7.

### 3.4 Boucle du biome

Le joueur enchaîne les étages du biome, puis affronte le **boss** du royaume au dernier étage. Vaincre le boss permet de récupérer l'**artefact** du royaume et d'ouvrir l'accès au biome suivant. Un biome compte **3 à 5 étages normaux + 1 étage de boss** [À Confirmer].

### 3.5 Boucle de la run

```
Valhalla -> Biome 1 -> Boss -> Biome 2 -> Boss -> ... -> Biome 8 -> Boss -> Asgard -> Odin
```

- La run commence au Valhalla et se termine soit par la mort du personnage, soit par la victoire contre Odin.
- Dans les deux cas, le **score** est calculé et soumis au **leaderboard**.
- Tout est ensuite remis à zéro : une nouvelle run recommence sans progression conservée.

### 3.6 Victoire et défaite

Le jeu distingue deux niveaux de victoire :

| Niveau | Définition |
|---|---|
| Victoire de run | Vaincre Odin en Asgard, après avoir battu les boss des 8 autres royaumes et récupéré leurs artefacts |
| Victoire ultime | Obtenir la première place du leaderboard |

Terminer le jeu n'est donc pas le but final : c'est la qualité de la run (le score) qui compte. Une run qui bat Odin avec un score faible reste "gagnée", mais ne constitue pas la victoire ultime.

**Défaite** : le joueur perd la run lorsque ses **PV tombent à 0**. Causes possibles :

- les dégâts infligés par un monstre ou un boss ;
- la **famine** (3.2), qui peut mener à la mort sans qu'aucun ennemi n'intervienne ;
- les autres sources de dégâts (pièges, mécaniques de biome) [À DÉFINIR].

La mort n'est pas une fin narrative (voir 2.1). Le score d'une run interrompue est enregistré comme celui d'une run réussie, s'il est suffisant.

**Limites** :

- Pas de sauvegarde en cours de run [À Confirmer].
- Pas de progression persistante entre les runs.
- Pas de "mauvaise fin" ni de fin alternative : seuls comptent la mort ou la victoire sur Odin, et le score obtenu.

### 3.7 Score

| Source | Détail |
|---|---|
| Étage atteint | Points fixes ou incrémentaux selon l'étage [À DÉFINIR] |
| Monstres tués | Points selon le type de monstre |
| Bonus de loot | Points selon la valeur du loot (petit / moyen / gros) |

La valeur brute du loot croît avec sa taille (petit < moyen < gros). Les formules et la pondération entre ces trois sources sont [À DÉFINIR].

Le leaderboard est enregistré en **local** (fichier JSON) et comprend le **Top 10** des meilleurs scores.

### 3.8 Écran de fin de run

À la fin de chaque run (victoire ou défaite), le jeu affiche un écran de fin avec :

- le résultat (victoire / défaite) et la cause de la fin de run ;
- le **score** détaillé (étage atteint, monstres tués, bonus de loot) [À Confirmer] ;
- le classement au **leaderboard** ;
- les actions disponibles : recommencer une run, quitter le jeu.

Le contenu exact de l'écran et son ton visuel (différenciation entre victoire et défaite) sont [À DÉFINIR] (voir chapitre 9).

## 4. Personnage et contrôles

### 4.1 Futhark

Futhark est le personnage jouable unique (voir 2.1). Son apparence reste neutre afin que chaque joueur puisse s'y identifier.

Le personnage n'a **pas de progression permanente** : tout est remis à zéro à chaque run. Son évolution au cours d'une run vient uniquement de ce qu'iel trouve (items, équipement, artefacts) et non d'un système de niveaux ou d'expérience.

### 4.2 Statistiques et ressources

| Élément | Rôle | Valeur de départ |
|---|---|---|
| Points de vie (PV) | Vitalité : à 0, la run est perdue. Affichés sous la forme actuel/max (ex. 17/34) | 17* |
| Nourriture | Ressource consommée à chaque tour. À 0, chaque tour coûte 1 PV | 150* |
| Monnaie | Sert à acheter des items auprès des marchands | 0* |
| Hachettes | Munitions de l'attaque à distance | 3* |
| Portée de vision (VisionRange) | Rayon, en cases, de la zone de vision carrée autour du joueur (chapitre 8) et portée de l'attaque à distance (4.5) | 6* |
| Dégâts | Dégâts infligés par les attaques, modifiés par l'arme et le bijou de Force | 4* |
| Réduction de dégâts | Diminue les dégâts reçus, modifiée par l'armure | 0* |
| Dextérité (Dex) | Aptitude au touche et aux esquives | [À DÉFINIR] |

\*Valeurs provisoires (variables sérialisées) à calibrer lors de l'équilibrage.

Les PV maximum peuvent être augmentés par certains items (chapitre 5).

**Combat** : Chaque attaque passe par un test de touche (Dex) ; les dégâts ne sont appliqués qu'en cas de touche, diminués par la réduction de dégâts (calcul [À DÉFINIR]).

### 4.3 Verbes

Les verbes sont les capacités du personnage. Il dispose d'emblée de toutes les capacités de base ; ses options s'étendent via les items, les runes et les artefacts.

| Verbe | Description | Consomme un tour | Autre coût |
|---|---|---|---|
| Se déplacer | Déplacement d'une case sur la grille, dans l'une des 4 directions cardinales | Oui | - |
| Attaquer au corps à corps | S'obtient en se déplaçant vers une case occupée par un ennemi | Oui | - |
| Attaquer à distance | Lance une hachette sur une cible choisie automatiquement (voir 4.5) | Oui | 1 hachette |
| Interagir (marchand, coffre, sortie) | Automatique en marchant sur la case | Non | - |
| Acheter un item | Achète un item dans la bulle du marchand | Oui | Monnaie |
| Utiliser un item | Utilise un item de l'inventaire | Selon l'item | Selon l'item |
| Ouvrir le menu pause | Accède au menu pause | Non | - |
| Confirmer / annuler | Valide ou annule dans les menus et la bulle du marchand | Non | - |
| Passer son tour (attendre) | [À DÉFINIR : verbe non confirmé] | Oui | - |

Capacités additionnelles possibles, issues des items (chapitre 5) :
- **Soins** : potions de vie.
- **Conversion** : transformer de la nourriture en PV.
- **Runes** : effets élémentaires (feu, glace, tonnerre, chaos...) liés à la mythologie nordique [À DÉFINIR].

### 4.4 Contrôles

| Verbe | Clavier / souris | Manette | Tactile |
|---|---|---|---|
| Se déplacer | Flèches, ZQSD, WASD, ou pavé numérique (8 haut, 2 bas, 4 gauche, 6 droite) | Stick gauche ou croix directionnelle | Croix directionnelle virtuelle à l'écran |
| Attaquer au corps à corps | Se déplacer vers l'ennemi | Se déplacer vers l'ennemi | Se déplacer vers l'ennemi |
| Attaquer à distance | Barre d'espace, ou 5 du pavé numérique | Bouton de face haut (Y) [ou gâchette RT?] | Bouton au centre de la croix virtuelle |
| Utiliser un item | Clic gauche sur l'emplacement dans l'inventaire | Passer à la sélection d'item avec le bouton de face gauche (X), naviguer à la croix directionnelle, confirmer | lâche Appui sur l'emplacement  |
| Voir la description d'un item | Survol de l'emplacement | Emplacement sélectionné | Appui non lâché sur l'emplacement |
| Confirmer / annuler | NA./NA. | Bouton de face bas (A) / bouton de face droit (B) | NA. / glisser hors de l'item avant de lâcher |
| Menu pause | Échap | Bouton Start | Bouton menu à l'écran [À DÉFINIR] |

La sélection d'une proposition dans la bulle du marchand fonctionne comme la sélection dans l'inventaire.

### 4.5 Règles de l'attaque à distance

L'attaque à distance (hachette) utilise une **visée automatique** : le joueur ne choisit pas sa cible.

| Règle | Détail |
|---|---|
| Condition de tir | Au moins un monstre **aligné** sur l'une des 4 directions cardinales |
| Portée | Les cases de la zone de vision (rayon **VisionRange**) avec une ligne de visée **non interrompue** par un mur ou une créature (on ne lance pas à travers un monstre) |
| Case adjacente | Impossible de lancer une hachette sur un monstre en case adjacente (c'est du corps à corps) |
| Cible multiple | Le monstre **le plus proche** est vise |
| Égalité de distance | Même cible qu'au coup précédent si elle fait partie des candidats |
| Égalité sans coup précédent | Le monstre ayant **le moins de PV** parmi les plus proches; en cas d'égalité de PV aussi, le choix est arbitraire (ordre Nord, Est, Sud, Ouest) |
| Aucune cible valide | L'action est refusée : aucun tour consommé, aucune hachette perdue |
| Stock vide | L'action est refusée : aucun tour consommé |

## 5. Items et inventaire

### 5.1 Principe général

Tout ce que le joueur trouve ou achète est un **item** ou une **ressource**. Chaque item possède trois propriétés de conception :

- **Actif / Passif** : un item *actif* est utilisé volontairement par le joueur ; un item *passif* agit en permanence tant qu'il est équipé ou possédé.
- **Occupe une place** : indique si l'item prend un emplacement de l'inventaire (oui / non).
- **Consommable** : indique si l'item est consommé à l'utilisation ou reste utilisable.

Les valeurs chiffrées (soin, dégâts, prix, raretés) sont [À DÉFINIR] : elles seront calibrées lors de l'intégration.

### 5.2 Inventaire

L'inventaire contient **3 emplacements de base**, auxquels la ceinture ajoute **2 emplacements** (une seule ceinture). Il peut donc contenir jusqu'à 5 items qui occupent une place. Il n'existe que dans le HUD (chapitre 8) : il n'y a pas d'écran d'inventaire dédié.

L'inventaire fonctionne comme une file, rempli de **droite à gauche**, sans jamais laisser de case vide entre deux items :

- **Ramassage** : marcher sur un item le ramasse automatiquement. Il est placé dans la case libre la plus à droite.
- **Inventaire plein** : l'item le plus à droite (le plus ancien) est déposé au sol sur la case du joueur, tous les autres items se décalent d'une case vers la droite, et le nouvel item prend la case la plus à gauche.
- **Utilisation** : quand un item est consommé, les items situés à sa gauche se décalent d'une case vers la droite pour combler le vide.

En sus, trois **emplacements cachés** existent pour l'équipement. Ils ne sont pas accessibles au joueur et ne font pas partie des 3 à 5 emplacements de l'inventaire :

| Emplacement | Effet |
|---|---|
| Arme | Augmente les dégâts infligés |
| Armure | Réduit les dégâts reçus |
| Ceinture | Augmente l'inventaire (+2 emplacements) |

### 5.3 Ressources

Les ressources ne sont pas des items d'inventaire : elles sont stockées dans des compteurs du HUD.

| Ressource | Rôle | Sources | Remarques |
|---|---|---|---|
| Nourriture | Consommée à chaque tour (chapitre 3) | Loot, marchands | Plusieurs valeurs trouvables, de type petite / moyenne / grosse portion [À DÉFINIR] |
| Monnaie | Achats chez les marchands | Loot | Plusieurs valeurs trouvables, de type petite / moyenne / grosse portion (idée de valeurs : 1 / 3 / 10) [À Confirmer] |
| Hachettes | Munitions de l'attaque à distance | Loot, marchands | Plusieurs valeurs trouvables, de type moyenne / grosse portion (idée de valeurs : 3 / 5) [À Confirmer] |

### 5.4 Équipements et consommables

| Item | Effet | Actif / Passif | Occupe une place | Consommable |
|---|---|---|---|---|
| Potion de vie | Rend une quantité moyenne de PV | Actif | Oui | Oui |
| Grande potion de vie | Rend tous les PV et augmente un peu les PV maximum | Actif | Oui | Oui |
| Item de transformation (nom [À DÉFINIR])* | Transforme de la nourriture en PV (ratio 1 pour 1 [À Confirmer]) | Actif | Oui | Non |
| Bijou de Dextérité | Augmente les chances de touche et d'esquive | Passif | Oui | Non |
| Bijou de Force | Augmente les dégâts infligés | Passif | Oui | Non |
| Dague | Arme de niveau 1, augmente un peu les dégâts infligés | Passif | Non | Non |
| Protège bras en cuir | Armure de niveau 1, diminue un peu les dégâts reçus | Passif | Non | Non |
| Ceinture** | Rajoute 2 emplacements d'inventaire | Passif | Non | Non |
| Runes | Items porteurs d'effets élémentaires/magiques tels que feu, glace, tonnerre, chaos, peur... [À DÉFINIR] | Actif | Oui | Oui |

*Peut-être, en plus de la consommation de nourriture, appliquer une pénalité (comme une lenteur digestive) en cas d'utilisation excessive d'un coup ?  
**Sera peut-etre fusionnée avec la ceinture de force.

### 5.5 Runes

Les runes sont des items porteurs d'effets élémentaires et magiques, inspirés de la mythologie nordique. Les effets doivent rester cohérents avec cette mythologie (travail d'exploration mythologique à faire).

### 5.6 Artefacts

Chaque royaume vaincu donne un **artefact** unique (chapitre 2). Un artefact est un item spécial, non achetable. Sa nature (équipement, relique passive, capacité...) et son effet sont [À DÉFINIR]. Candidats évoqués : Mjolnir, Brisingamen, ceinture de force.

### 5.7 Sources d'items

| Source | Description |
|---|---|
| Loot dans l'étage | Items et ressources disséminés dans les pièces de l'étage (génération procédurale) |
| Marchands | Rencontres aléatoires dans l'étage. Proposent 4 items aléatoires contre de la monnaie |
| Monstres | Drop éventuel à la mort |
| Boss | Artefact du royaume + récompense éventuelle [À DÉFINIR] |

### 5.8 Éléments à trancher

- Familiers (pets) : évoqués dans les notes, non confirmés [À DÉFINIR].
- Rareté des items et tables de loot par biome : [À DÉFINIR].
- Items maudits, pièges ou à risque : non prévus pour le moment [À VÉRIFIER].

## 6. Ennemis et obstacles

### 6.1 Principe général

Les ennemis sont les principales sources d'opposition du jeu. Ils évoluent sur la même grille que le joueur et obéissent aux règles du tour par tour (chapitre 3) : à chaque tour de jeu déclenché par le joueur, **chaque ennemi actif accomplit un tour**, c'est-a-dire **soit un déplacement, soit une attaque**.

Les valeurs de statistiques (PV, dégâts, vitesse) sont [À DÉFINIR] et seront calibrées lors de l'intégration.

### 6.2 Comportement des ennemis

| Élément | Règle |
|---|---|
| Tour de jeu | 1 action par tour : déplacement **ou** attaque |
| Attaque au corps à corps | Un ennemi attaque le joueur lorsqu'il se trouve sur une case adjacente |
| Attaque à distance | Certains ennemis peuvent attaquer de loin [À DÉFINIR] |
| Déplacement | Vers le joueur lorsqu'il est détecté [À DÉFINIR : pathfinding, comportement hors détection] |
| Ordre de résolution | Dans l'univers, tous les ennemis agissent en même temps. Pour le calcul, leurs actions sont résolues l'une après l'autre, dans l'ordre de la liste des ennemis ; en cas de conflit pour une case, le premier de la liste l'obtient |
| Apparition | Placement procédural lors de la génération de l'étage (chapitre 7) |

### 6.3 Types d'ennemis

Chaque biome possède un **set de monstres endémiques**, propre au royaume et cohérent avec son ambiance et la mythologie nordique. D'autres monstres sont plus généraux et peuvent apparaître dans n'importe quel biome.

Le nombre de monstres par type et par biome, ainsi que leur description détaillée, seront ajoutés dans une version ultérieure de ce document. Chaque monstre devra y être décrit avec : nom, biome, comportement, statistiques (PV, dégâts, distance de détection, propension au pas aléatoire pendant la poursuite, points de score), drop, moyen d'en venir à bout.

### 6.4 Score et récompenses

Chaque monstre tué rapporte des points au score de la run (chapitre 3). Le montant dépend du type de monstre [À DÉFINIR]. Les monstres peuvent laisser du loot à leur mort [À DÉFINIR].

### 6.5 Boss

Un boss garde la sortie de chaque biome. C'est la **personne notoire** du royaume ; la liste des boss est au chapitre 2 (2.4).

- Chaque boss est affronté une seule fois par run, au dernier étage de son biome.
- Les boss suivent le même système de tour par tour que les monstres, mais avec des comportements et des attaques propres [À DÉFINIR].
- Vaincre un boss permet de récupérer l'artefact du royaume et d'accéder au biome suivant.
- Le combat contre Odin conclut la run (chapitre 3).
- L'ordre de rencontre des boss suit l'ordre des royaumes, [À DÉFINIR] (chapitre 2).

Fiche détaillée par boss (PV, patterns d'attaque, phases, récompense) : [À DÉFINIR].

### 6.6 Autres obstacles

| Obstacle | Description | Moyen d'en venir à bout |
|---|---|---|
| Famine | La nourriture baisse à chaque tour ; à 0, chaque tour coûte 1 PV | Trouver ou acheter de la nourriture, ne pas gaspiller les tours |
| Ressources limitées | Hachettes et items en nombre restreint, inventaire limité | Choisir quoi garder, quoi acheter, quand utiliser |
| Murs et géométrie des pièces | Les murs bloquent le déplacement et les tirs ; le joueur doit trouver son chemin dans l'étage | Exploration, choix d'itinéraire |
| Brouillard | Seule la zone de vision autour du joueur est visible (chapitre 8) | Exploration |
| Sortie à découvrir | L'étage est généré procéduralement, la sortie n'est pas connue au départ | Exploration, qui coûte de la nourriture |
| Mécaniques de biome | Contraintes propres à chaque royaume (froid, feu, obscurité...) | [À DÉFINIR] |

## 7. Niveaux et génération

### 7.1 Principe général

Le jeu ne comporte pas de niveaux dessinés à la main : chaque **étage** est généré procéduralement à chaque run. Les étages sont regroupés en **biomes**, un biome par royaume (chapitre 2), chacun comptant 3 à 5 étages normaux + 1 étage de boss [À Confirmer].

```
Run
 +-- Biome 1 (royaume) : étage 1, étage 2, ... étage n, boss
 +-- Biome 2 (royaume) : étage 1, étage 2, ... étage n, boss
 +-- ...
 +-- Asgard : étage(s), Odin
```

La progression de la difficulté d'un étage à l'autre est [À DÉFINIR].

### 7.2 Structure d'un étage

Un étage est composé de **9 pièces disposées en matrice carrée 3 x 3**, reliées entre elles par des **couloirs**, comme dans *Rogue*.

```
[ P1 ]--[ P2 ]--[ P3 ]
  |       |       |
[ P4 ]--[ P5 ]--[ P6 ]
  |       |       |
[ P7 ]--[ P8 ]--[ P9 ]
```

| Élément | Règle |
|---|---|
| Disposition | Matrice carrée de 9 pièces (3 x 3) |
| Taille des pièces | 1 à 7 cases de côté, variable d'une pièce à l'autre (forme carrée ou rectangulaire, limite exacte du rapport largeur / hauteur : [À DÉFINIR]) |
| Liaison | Couloirs entre pièces voisines (1 case de large, au milieu de chaque côté) |
| Connexité | Les 12 connexions existent toujours, mais 2 pièces peuvent fusionner le cas échéant |
| Entrée | Le joueur arrive par une case d'une pièce (choix de la pièce au hasard) |
| Sortie | Une case de sortie placée dans une autre pièce de l'étage (position au hasard, distance minimale avec l'entrée : [À DÉFINIR]) |

### 7.3 Contenu d'un étage

Le contenu est placé **de manière procédurale** lors de la génération :

| Contenu | Description | Détail |
|---|---|---|
| Monstres | Rencontres de combat | Selon le set endémique du biome (chapitre 6) |
| Marchands | Rencontres d'achat | Proposent 4 items aléatoires (chapitre 5) |
| Loot | Items et ressources au sol | Nourriture, monnaie, hachettes, items (chapitre 5) |
| Sortie | Passage à l'étage suivant | Toujours présente |
| Boss | Présent uniquement au dernier étage d'un biome | Chapitre 6 |

Les règles de répartition (nombre de monstres, de marchands et de loot par étage, probabilités, tables de loot par biome) sont [À DÉFINIR]. Le même jeu de règles est appliqué à chaque run, avec des graines aléatoires différentes.

### 7.4 Génération procédurale

Principes à respecter par l'algorithme :

1. **Aléatoire** : la disposition, les tailles de pièces, le contenu et la position de la sortie changent à chaque run.
2. **Jouable** : chaque étage doit être complétable (entrée reliée à la sortie par un chemin praticable).
3. **Lisible** : la grille doit rester simple à lire dans la vue 2D du dessus (chapitre 8).
4. **Reproductible** : chaque run possède une graine (seed) ; la graine de chaque étage est dérivée de la graine de la run et du numéro de l'étage. Une même graine de run régénère donc les mêmes étages.

### 7.5 Étage de boss

Le dernier étage d'un biome est consacré au boss de ce royaume. Sa structure (arène unique, plusieurs pièces, couloirs) est [À DÉFINIR]. Le boss garde la sortie : le joueur doit le vaincre pour récupérer l'artefact et accéder au biome suivant.

### 7.6 Éléments à trancher

- Ordre de passage des biomes : [À DÉFINIR] (chapitre 2).
- Taille de la grille d'un étage (nombre de cases total) : [À DÉFINIR].

## 8. Interface

Les contrôles associés à chaque élément d'interface sont au chapitre 4.

### 8.1 Liste des vues

| Vue | Description | Caméra |
|---|---|---|
| Menu principal | Point d'entrée du jeu : lancer une run, options, leaderboard, quitter [À Confirmer] | Fixe |
| Vue étage (vue principale) | Vue 2D du dessus, sur grille, dans laquelle le joueur se déplace, combat et loote. Le HUD, l'inventaire et la bulle du marchand en font partie | Centrée sur le joueur |
| Menu pause | Menu accessible en cours de run, superposé à la vue étage | Fixe |
| Écran de fin de run | Résultat, score détaillé et leaderboard (chapitre 3) | Fixe |

### 8.2 Enchaînement des vues

```
Menu principal -> Vue étage <-> Menu pause
                     |
                     v
              Écran de fin de run -> Menu principal ou nouvelle run
```

- Le jeu étant au tour par tour, afficher le menu pause ou la bulle du marchand ne fait pas avancer le temps.
- Le passage d'un étage à l'autre se fait par la case de sortie, sans écran intermédiaire [À DÉFINIR : écran de chargement].
- Le passage d'un biome à l'autre (après un boss) peut être marqué par un écran dédié [À DÉFINIR].

### 8.3 Vue étage

**Cadrage**

Nombre fixe de lignes et de colonnes affichées, avec le joueur toujours au centre. Le canvas de jeu est limité par un cadre avec décorations [À DÉFINIR] pour ramener à une forme carrée. [À Confirmer]

**Brouillard**

La visibilité est limitée à une **zone de vision carrée** de rayon **VisionRange** (chapitre 4) centrée sur le joueur. Les murs ne bloquent pas la vision. La zone est mise à jour à chaque tour. Chaque case a l'un des trois états suivants :

| État | Affichage |
|---|---|
| Jamais vue | Noir |
| Déjà vue, hors zone de vision | Assombrie : le décor reste visible, les ennemis ne sont pas affichés |
| Visible (dans la zone de vision) | Normal |

**Bulle du marchand**

Lorsque le joueur entre en contact avec un marchand, une bulle de dialogue apparaît, reliée au marchand. Elle contient **4 propositions d'achat** et disparaît dès que le joueur s'éloigne. Elle ne couvre qu'une petite partie de l'écran : la vue reste celle du jeu, sans changement d'écran ni interruption.

- Définition du "contact" (case adjacente, ou déplacement vers le marchand) : [À DÉFINIR].
- Un achat consomme un tour (chapitre 4).

**Inventaire**

L'inventaire est affiché dans le HUD (8.4) ; ses règles sont au chapitre 5. Les emplacements d'équipement sont cachés.

### 8.4 HUD de la vue étage

Le HUD affiche en permanence les informations vitales de la run. Il est conçu en **16:9 (paysage)** pour le PC, avec une variante **portrait** envisagée pour le téléphone.

| Élément | Description | Position (paysage) |
|---|---|---|
| Barre de vie | Barre de PV complétée d'une valeur numérique (ex. 17/34) | Haut gauche |
| Réserve de nourriture | Icône de nourriture avec quantité disponible en valeur numérique (ex. 320) | Sous la barre de vie |
| Monnaie | Icône de monnaie avec quantité disponible en valeur numérique (ex. 64) | Sous la barre de vie |
| Objets lançables | Icône de hachette avec quantité disponible en valeur numérique (ex. 5) | Sous la barre de vie |
| Inventaire | Emplacements d'items utilisables (jusqu'à 5 affichés) | Haut droite, en ligne |
| Score | Score courant de la run (ex. 1.320.000) | Bas droite |

**Variante portrait (tactile)** : barre de vie et compteurs en haut, colonne d'emplacements d'inventaire sur le côté droit en burger menu, croix directionnelle virtuelle en bas au centre, score tout en bas.

### 8.5 Menu pause

Le menu pause est accessible à tout moment pendant la vue étage.

- Contenu : reprendre, options, abandonner la run, quitter le jeu [À Confirmer].
- Présentation : plein écran, ou pop up central avec le reste de l'écran grisé et le jeu visible par transparence [À DÉFINIR].

## 9. Direction artistique et audio

### 9.1 Intention générale

L'identité visuelle de Futhark's Adventure s'inspire de la culture nordique : matériaux bruts, climats rudes, ornements tribaux. Le style doit rester **lisible** : le jeu est un roguelike sur grille où chaque case compte, le joueur doit identifier d'un coup d'œil le terrain, les ennemis, le loot et les dangers.

### 9.2 Style visuel

| Élément | Choix |
|---|---|
| Rendu | **Pixel art** |
| Perspective | **2D, vue du dessus**, sur grille |
| Univers visuel | [À DÉFINIR] |
| Texture / matériaux | Aspect brut |
| Résolution de référence des sprites | **16 x 16 px** par défaut, à ajuster selon les assets trouvés [À Confirmer] |
| Palette | [À DÉFINIR] : une palette générale, déclinée par biome |
| Animations | [À DÉFINIR] : déplacement, attaque, dégâts, mort |

### 9.3 Identité graphique de l'interface

L'interface reprend les codes de la culture nordique, tout en restant sobre pour ne pas gêner la lecture de la grille.

| Élément | Choix |
|---|---|
| Police de caractère | Police d'inspiration viking de type "Viking Normal" [À Confirmer] |
| Forme des cadres et boutons | Bords **"cassés"** : rectangles dont les angles sont coupés (formes octogonales) |
| Ornements | **Motifs tribaux** : entrelacs, nœuds, frises géométriques répétées |
| Format | 16:9 en paysage ; variante portrait pour le tactile (chapitre 8) |

Les écrans de fin de run (chapitre 3) reprendront cette identité. Leur traitement visuel est [À DÉFINIR].

### 9.4 Identité visuelle par biome

Chaque biome possède une ambiance, des couleurs et des éléments de décor propres, tout en respectant le style général ci-dessus. Les pistes sont données au chapitre 2 (2.4).

| Élément à produire par biome | Statut |
|---|---|
| Tuiles de sol et de murs | [À DÉFINIR] |
| Objets de décor | [À DÉFINIR] |
| Monstres endémiques | [À DÉFINIR] |
| Boss | [À DÉFINIR] |
| Effets liés aux mécaniques de biome | [À DÉFINIR] |

### 9.5 Assets importants pour le gameplay

Certains assets ont un rôle de lisibilité directe pour le joueur et doivent être traités en priorité :

- **Joueur et ennemis** : distinguables immédiatement des tuiles de décor.
- **Sortie de l'étage** : doit être identifiable clairement.
- **Loot et marchands** : apparence distincte (nourriture, monnaie, hachettes, items) [À DÉFINIR].
- **Indicateurs de combat** : dégâts subis et infligés, mort des ennemis [À DÉFINIR].
- **Brouillard** : les trois états de case (chapitre 8) doivent se distinguer clairement.
- **Icônes du HUD** : barre de vie, nourriture, monnaie, hachettes, emplacements d'inventaire (chapitre 8).

### 9.6 Audio

L'ensemble du design sonore est [À DÉFINIR].

| Catégorie | Statut |
|---|---|
| Musique | [À DÉFINIR] (style, une piste par biome ou non, musique de boss, de menu et de fin de run) |
| Effets sonores | [À DÉFINIR] (déplacement, attaque, dégâts, mort, loot, achat, interface) |
| Ambiances | [À DÉFINIR] (ambiance propre à chaque biome) |
| Voix | [À DÉFINIR] (aucune prévue pour le moment) |

Rôle du son dans le gameplay : les retours sonores doivent confirmer chaque action du tour (déplacement, coup porté, coup reçu) afin de renforcer la lisibilité.

### 9.7 Éléments à trancher

- Assets graphiques : **externes** (achat possible si le prix reste raisonnable) ; choix du pack et vérification des licences (assets et police) : [À DÉFINIR].
- Nombre d'assets à produire pour la proto : voir chapitre 10.
- Options d'accessibilité visuelle (contraste, taille du texte, daltonisme) : [À DÉFINIR].

## 10. Prototype

### 10.1 Objectif

Le prototype est une version jouable de bout en bout qui prouve que la boucle de jeu fonctionne : démarrer une run, explorer plusieurs étages générés procéduralement, combattre des monstres, gérer ses ressources, affronter un boss, puis voir son score. Il correspond grosso modo au **premier biome** du jeu dans sa verion la plus épurée; la victoire du proto consiste à vaincre le boss de ce biome.

Une vraie vertical slice inclura en plus tous les paliers complémentaires (10.3) mais dans le cadre de mon Travail de Fin de Formation l'objectif est de produire un proto viable correspondant au palier 0 (voir 0.5).

Support cible : **PC, clavier/souris**. Les contrôles manette et tactile sont décrits au chapitre 4 mais ne font pas partie du prototype.

Royaume du premier biome : [À DÉFINIR].

### 10.2 Périmètre du MVP (Minimum Viable Product)

Le MVP est la version minimale qui doit impérativement être livrée.

| Domaine | Contenu du MVP |
|---|---|
| Génération | 3 à 5 étages normaux (paramétrable) générés procéduralement (chapitre 7), + 1 dernier étage avec le boss |
| Personnage joueur (PJ) | Déplacement, attaque au corps à corps, attaque à distance (hachettes), utilisation d'une potion |
| Combat | Dégâts fixes, toute attaque touche (pas de test de touche) |
| Tour par tour | Système de tours complet : le joueur agit, puis les monstres et le boss agissent (chapitre 3) |
| Ressources | Nourriture consommée à chaque tour, PV, hachettes, famine (à 0 de nourriture, 1 PV par tour) |
| Monstres | Plusieurs types de monstres aux caractéristiques distinctes (chapitre 6), attaque au corps à corps uniquement |
| Boss | Un boss en fin de biome : un monstre plus puissant, sans mécanique spéciale |
| Loot | Nourriture, munitions d'attaque à distance (hachettes), potion de vie |
| HUD | Barre de vie, nourriture, hachettes, inventaire [selon la décision sur l'inventaire], score (chapitre 8) |
| Écran de démarrage | Écran de lancement d'une run |
| Fin de run | Écran de victoire / défaite avec score (chapitre 3) |

**Hors MVP** (même si ces éléments apparaissent dans les autres chapitres) : brouillard, leaderboard, menu pause, attaque à distance des monstres, mécaniques spéciales du boss, monnaie (zone réservée au HUD) et marchands, équipement, bijoux, ceinture, runes et sorts, item de transformation, grandes potions de vie, familiers, artefacts, autres biomes, Odin, mécaniques de biome, test de touche (Dex), manette, tactile.

Le HUD et les systèmes devront être conçus pour accueillir ces ajouts sans refonte.

*Note : la liste du MVP n'est pas figée. Tout oubli sera ajouté en cours de développement.*

### 10.3 Roadmap des ajouts

Les paliers sont ordonnés par priorité. Chaque palier n'est abordé que si le précédent est terminé et que le temps le permet.

**Palier 0 - MVP** : voir 10.2.

**Palier 0.5 - Polish** (dans cet ordre)

- Assets graphiques, animations, son et retours visuels (dégâts, mort, ramassage, textes contextuels)
- Brouillard (zone de vision carrée, chapitre 8)
- Leaderboard local (top 10)
- Menu pause
- Attaque à distance des monstres
- Mécaniques spéciales du boss

**Palier 1 - Première couche de profondeur** (objectif souhaité)

- Une première arme physique (augmente les dégâts infligés)
- Une première armure (réduit les dégâts reçus)
- Item de transformation de la nourriture en PV (nom [À DÉFINIR])
- Quelques **runes** permettant de lancer des sorts (effets [À DÉFINIR])
- Peut-être : la ceinture (+2 emplacements d'inventaire)

**Palier 2 - Économie**

- Monnaie
- Marchands (4 items aléatoires proposés, chapitre 5)

**Palier 3 - Score et loot**

- Lootables de score brut (petit / moyen / gros, chapitre 3)

**Palier 4 - Consommables et magie**

- Grandes potions de vie
- Davantage de sorts

**Palier 5 - Familiers**

- Pets

**Palier à positionner**

- Test de touche (Dex)
- Support manette

### 10.4 Critères de réussite du prototype

- Une run complète est jouable de l'écran de démarrage jusqu'à l'écran de fin, victoire ou défaite.
- La boucle "explorer - combattre - gérer sa nourriture" est compréhensible sans explication.
- Le score est enregistré et visible au leaderboard.
- Chaque nouvelle run propose une disposition d'étages différente.
- Les monstres sont distincts dans leur comportement et leurs statistiques.
- Le boss constitue une difficulté marquante par rapport aux étages précédents.
- Le jeu est stable sur PC [À DÉFINIR : configuration minimale].

