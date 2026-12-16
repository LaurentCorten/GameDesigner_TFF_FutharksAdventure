# Futhark's Adventure
### *A Motion Twin Tribute*

**[English](#en) | [Français](#fr)**

> **Branch notice:** `main` holds the latest stable version. Active development happens on the [`dev`](https://github.com/LaurentCorten/GameDesigner_TFF_FutharksAdventure/tree/dev) branch, where progress is updated after each feature.

---

<a id="en"></a>
## English

### The game
**Futhark's Adventure** is a 2D top-down, turn-based roguelike set in Norse mythology.
You play Futhark, a warrior fallen in battle and welcomed into Valhalla, who takes up Odin's challenge: cross the other realms, defeat their legendary figures, and face Odin himself.

Every action is one turn, every turn costs food. Explore to loot and survive, or rush to the exit before starving: each run starts from scratch, and the only goal is the best score on the leaderboard.

**Inspirations:** *Rogue* (A.I. Design), *Kanji's Adventure* (Motion Twin), *OneBit Adventure* (Galactic Slice).

### Project context
Final project of the **Game Designer** training at **Bruxelles Formation – DigitalCity**, supervised by trainers from the Belgian game studio **Team Panoptes**.

The deliverable is twofold:
- a professional **Game Design Document** describing the full game;
- a playable **prototype**: endless procedurally generated floors, enemies and score.

### Status
✅ **Prototype v0.2.0 released** (December 2026) — development continues on Tier 0.5.

| Version | Content |
|---|---|
| Current stable (`main`) | **v0.2.0** — Prototype with sprites, fonts and visual feedback ([download](https://github.com/LaurentCorten/GameDesigner_TFF_FutharksAdventure/releases/latest)) |
| Next milestone | Tier 0.5 — features descoped from Tier 0 (see [Roadmap](Documents/FutharksAdventure_RoadMap.md)) |

**Progress on `dev`** *(last update: 2026-12-16)*

| Phase | Content | Status |
|---|---|---|
| 1 | Project setup: Unity, Git, assemblies, EditMode test runner | ✅ Done |
| 2 | Foundations: grid model and view (Tilemap), turn system and event bus, input, camera follow, Bootstrap | ✅ Done |
| 3 | Player: stats, food and starvation, combat | ✅ Done |
| 4 | Enemies | ✅ Done |
| 5 | Procedural generation | ✅ Done |
| 6 | Run Manager and Floor progression | ✅ Done |
| 7 | State Machine, death and score | ✅ Done |
| 8 | Build test, debug and balancing | ✅ Done |
| 9 | Small polish and first release -> Tier 0 | ✅ Done |
|---|---|---|
| + | Extras from Tier 0.5 | ⏳ WIP |
| 10.1 | sprites, fonts and UI style guide | ✅ Done |
| 10.2 | visual feedback (damage, death, screen flash, floor banner, sprite facing) | ✅ Done |

### Tech & architecture
- **Unity 6.5**, **C#**
- **Game rules in pure C#** (`Core` assembly), independent from Unity and covered by **EditMode unit tests**
- **MonoBehaviours as thin glue**, data in **ScriptableObjects**
- **Event-driven** communication between game logic and display
- **Single entry point**: a Bootstrap scene acting as Composition Root
- **Seeded procedural generation**: the same run seed rebuilds the same floors
- **SOLID** principles, Git flow with `main` / `dev` / feature branches

### Documentation
| Document | Content |
|---|---|
| [Game Design Document *](Documents/FutharksAdventure_GDD.md) | Full game vision: universe, gameplay, items, enemies, generation, UI, art direction, prototype scope. Also available as [PDF](Documents/FutharksAdventure_GDD.pdf) |
| [Roadmap *](Documents/FutharksAdventure_RoadMap.md) | Development plan of the prototype, phase by phase |
| [CV](Documents/CORTENLaurent-CV_GameDesigner_Developer_2026.en.pdf) | Author's resume |
| [Images](Documents/Images/) | Some pictures and screenshots to illustrate the project's progress  |

**The documentation is written in French.*

### Play
1. Download the Windows build from the [latest release](https://github.com/LaurentCorten/GameDesigner_TFF_FutharksAdventure/releases/latest).
2. Unzip it and launch `FutharksAdventure.exe`.
3. Controls and rules are shown on the main menu.

### Run the project
1. Clone the repository.
2. **Before opening Unity**, add the third-party assets listed below.
   They cannot be redistributed, so only their `.meta` files are versioned: dropping the files at the exact paths restores every reference.
   *If Unity was opened first, it deletes these orphan `.meta` files: run `git restore Assets/` and try again.*
3. Open the project with **Unity 6.5**.
4. Open the **Bootstrap** scene and press Play.
5. Unit tests: *Window > General > Test Runner > EditMode*.

#### Third-party assets setup
| Asset | Source | Path |
|---|---|---|
| Entry, exit, floor and wall tiles | [Free Dungeon Explorer Game Dev Kit](https://assetstore.unity.com/packages/2d/environments/free-dungeon-explorer-game-dev-kit-416818) | `Assets/_Project/Arts/Proto_Restricted/Tiles/Dungeon_Explorer_<Entry/Exit/Floor/Wall>Tile.png` |
| Hatchet, health potion | Same pack | `Assets/_Project/Arts/Proto_Restricted/Dungeon_Explorer_<Hatchet/HealthPotion>.png` |
| Wolf | [Free Pixel Art Platformer](https://assetstore.unity.com/packages/2d/environments/asset-fttgr-free-pixel-art-platformer-222174) | `Assets/_Project/Arts/Proto_Restricted/Wolf.png` |
| Viking font | [1001fonts.com](https://www.1001fonts.com/viking-font.html) | `Assets/Fonts/viking/Viking.ttf` |

*The Viking font asset (`Viking SDF.asset`) is not versioned either: regenerate it with TextMesh Pro at the same path, otherwise the affected texts fall back to the default font.*

### Credits & license
- Design and code: **Laurent Corten** — [LinkedIn](https://www.linkedin.com/in/laurentcorten/)

**Art**
- Tiles, hatchet, health potion — *Free Dungeon Explorer Game Dev Kit* by **ElvGames** ([Unity Asset Store](https://assetstore.unity.com/packages/2d/environments/free-dungeon-explorer-game-dev-kit-416818), Standard EULA)
- Wolf — *Free Pixel Art Platformer* by **SP Superposition Principle** ([Unity Asset Store](https://assetstore.unity.com/packages/2d/environments/asset-fttgr-free-pixel-art-platformer-222174), Standard EULA)
- Player — *Viking Shieldmaiden [Animated]* by **DezrasDragons** ([OpenGameArt](https://opengameart.org/content/viking-shieldmaiden-animated), CC0)
- Draugr — *Zombies & Skeletons* by **artisticdude** ([OpenGameArt](https://opengameart.org/content/zombies-skeletons), CC0)
- Meat — *Dungeon Crawl 32x32 tiles*, maintained by **Chris Hamons** ([OpenGameArt](https://opengameart.org/node/12210), CC0)
- UI — *Pixel UI Kit* by **CrazyBurgerPacks** ([GegX on itch.io](https://gegx.itch.io/pixel-ui-kit-free))

**Fonts**
- *Viking* by **Typographer Mediengestaltung** (1001Fonts Free For Commercial Use License)
- *Almendra* by **Ana Sanfelippo** ([Google Fonts](https://fonts.google.com/specimen/Almendra), SIL Open Font License 1.1)

Many thanks to all these artists for sharing their work!

*Futhark's Adventure is a personal project, not affiliated with Motion Twin.*

© 2026 Laurent Corten. All rights reserved, except third-party assets, which remain the property of their respective authors.

---

<a id="fr"></a>
## Français

### Le jeu
**Futhark's Adventure** est un roguelike en 2D vue du dessus, au tour par tour, dans l'univers de la mythologie nordique.
Vous incarnez Futhark, guerrier·e mort·e au combat et accueilli·e au Valhalla, qui relève le défi d'Odin : traverser les autres royaumes, y vaincre leurs figures légendaires, puis affronter Odin lui-même.

Chaque action est un tour, chaque tour coûte de la nourriture. Explorer pour looter et survivre, ou foncer vers la sortie avant la famine : chaque run repart de zéro, et le seul objectif est le meilleur score au leaderboard.

**Inspirations :** *Rogue* (A.I. Design), *Kanji's Adventure* (Motion Twin), *OneBit Adventure* (Galactic Slice).

### Contexte du projet
Travail de fin de formation **Game Designer** chez **Bruxelles Formation – DigitalCity**, encadré par des formateurs du studio de jeu vidéo belge **Team Panoptes**.

Le livrable est double :
- un **Game Design Document** professionnel décrivant le jeu complet ;
- un **prototype** jouable : étages générés procéduralement à l'infini, monstres et score.

### Avancement
✅ **Prototype v0.2.0 publié** (décembre 2026) — le développement continue sur le palier 0.5.

| Version | Contenu |
|---|---|
| Version stable actuelle (`main`) | **v0.2.0** — Prototype avec sprites, polices et retours visuels ([télécharger](https://github.com/LaurentCorten/GameDesigner_TFF_FutharksAdventure/releases/latest)) |
| Prochain jalon | Palier 0.5 — éléments reportés du palier 0 (voir [Roadmap](Documents/FutharksAdventure_RoadMap.md)) |

**Avancement sur `dev`** *(dernière mise à jour : 16/12/2026)*

| Phase | Contenu | Statut |
|---|---|---|
| 1 | Setup du projet : Unity, Git, assemblies, tests EditMode | ✅ Terminé |
| 2 | Fondations : modèle et vue de grille (Tilemap), système de tours et bus d'événements, input, caméra qui suit, Bootstrap | ✅ Terminé |
| 3 | Joueur : stats, nourriture et famine, combat | ✅ Terminé |
| 4 | Ennemis | ✅ Terminé |
| 5 | Génération procédurale | ✅ Terminé |
| 6 | Run Manager et étages successifs | ✅ Terminé |
| 7 | State Machine, mort et score | ✅ Terminé |
| 8 | Build test, debug et équilibrage | ✅ Terminé |
| 9 | Petit polish et première release -> Palier 0 | ✅ Terminé |
|---|---|---|
| + | Extras du palier 0.5 | ⏳ En cours |
| 10.1 | sprites, polices et charte UI | ✅ Terminé |
| 10.2 | retours visuels (dégâts, mort, flash à l'écran, bannière d'étage, orientation des sprites) | ✅ Terminé |

### Technique et architecture
- **Unity 6.5**, **C#**
- **Règles du jeu en C# pur** (assembly `Core`), indépendantes d'Unity et couvertes par des **tests unitaires EditMode**
- **MonoBehaviours réduits à de la colle**, données dans des **ScriptableObjects**
- Communication logique → affichage **par événements**
- **Point d'entrée unique** : une scène Bootstrap servant de Composition Root
- **Génération procédurale par seed** : une même seed de run régénère les mêmes étages
- Principes **SOLID**, Git flow avec branches `main` / `dev` / feature

### Documentation
| Document | Contenu |
|---|---|
| [Game Design Document](Documents/FutharksAdventure_GDD.md) | Vision complète du jeu : univers, gameplay, items, ennemis, génération, interface, direction artistique, périmètre du prototype. Aussi disponible en [PDF](Documents/FutharksAdventure_GDD.pdf) |
| [Roadmap](Documents/FutharksAdventure_RoadMap.md) | Plan de développement du prototype, phase par phase |
| [CV](Documents/CORTENLaurent-CV_GameDesigner_Developer_2026.fr.pdf) | CV de l'auteur |
| [Images](Documents/Images/) | Quelques photos et screenshots pour illustrer l'avancement du projet |

### Jouer
1. Télécharger la build Windows depuis la [dernière release](https://github.com/LaurentCorten/GameDesigner_TFF_FutharksAdventure/releases/latest).
2. La dézipper et lancer `FutharksAdventure.exe`.
3. Les contrôles et les règles sont affichés sur l'écran d'accueil.

### Lancer le projet
1. Cloner le dépôt.
2. **Avant d'ouvrir Unity**, ajouter les assets tiers listés ci-dessous.
   Ils ne peuvent pas être redistribués : seuls leurs fichiers `.meta` sont versionnés, et déposer les fichiers aux chemins exacts restaure toutes les références.
   *Si Unity a été ouvert avant, il supprime ces `.meta` orphelins : lancer `git restore Assets/` et recommencer.*
3. Ouvrir le projet avec **Unity 6.5**.
4. Ouvrir la scène **Bootstrap** et lancer le Play mode.
5. Tests unitaires : *Window > General > Test Runner > EditMode*.

#### Installation des assets tiers
| Asset | Source | Chemin |
|---|---|---|
| Tuiles d'entrée, sortie, sol et mur | [Free Dungeon Explorer Game Dev Kit](https://assetstore.unity.com/packages/2d/environments/free-dungeon-explorer-game-dev-kit-416818) | `Assets/_Project/Arts/Proto_Restricted/Tiles/Dungeon_Explorer_<Entry/Exit/Floor/Wall>Tile.png` |
| Hachette, potion de soin | Même pack | `Assets/_Project/Arts/Proto_Restricted/Dungeon_Explorer_<Hatchet/HealthPotion>.png` |
| Loup | [Free Pixel Art Platformer](https://assetstore.unity.com/packages/2d/environments/asset-fttgr-free-pixel-art-platformer-222174) | `Assets/_Project/Arts/Proto_Restricted/Wolf.png` |
| Police Viking | [1001fonts.com](https://www.1001fonts.com/viking-font.html) | `Assets/Fonts/viking/Viking.ttf` |

*Le Font Asset de Viking (`Viking SDF.asset`) n'est pas versionné non plus : le régénérer avec TextMesh Pro au même chemin, sinon les textes concernés utilisent la police par défaut.*

### Crédits et licence
- Design et code : **Laurent Corten** — [LinkedIn](https://www.linkedin.com/in/laurentcorten/)

**Graphismes**
- Tuiles, hachette, potion de soin — *Free Dungeon Explorer Game Dev Kit* par **ElvGames** ([Unity Asset Store](https://assetstore.unity.com/packages/2d/environments/free-dungeon-explorer-game-dev-kit-416818), Standard EULA)
- Loup — *Free Pixel Art Platformer* par **SP Superposition Principle** ([Unity Asset Store](https://assetstore.unity.com/packages/2d/environments/asset-fttgr-free-pixel-art-platformer-222174), Standard EULA)
- Joueur·euse — *Viking Shieldmaiden [Animated]* par **DezrasDragons** ([OpenGameArt](https://opengameart.org/content/viking-shieldmaiden-animated), CC0)
- Draugr — *Zombies & Skeletons* par **artisticdude** ([OpenGameArt](https://opengameart.org/content/zombies-skeletons), CC0)
- Viande — *Dungeon Crawl 32x32 tiles*, maintenu par **Chris Hamons** ([OpenGameArt](https://opengameart.org/node/12210), CC0)
- Interface — *Pixel UI Kit* par **CrazyBurgerPacks** ([GegX sur itch.io](https://gegx.itch.io/pixel-ui-kit-free))

**Polices**
- *Viking* par **Typographer Mediengestaltung** (licence 1001Fonts Free For Commercial Use)
- *Almendra* par **Ana Sanfelippo** ([Google Fonts](https://fonts.google.com/specimen/Almendra), SIL Open Font License 1.1)

Un grand merci à ces artistes pour le partage de leur travail !

*Futhark's Adventure est un projet personnel, sans lien avec Motion Twin.*

© 2026 Laurent Corten. Tous droits réservés, à l'exception des assets tiers, qui restent la propriété de leurs auteurs respectifs.