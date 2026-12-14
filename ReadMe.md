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
✅ **Prototype v0.1.0 released** (December 2026) — development continues on Tier 0.5.

| Version | Content |
|---|---|
| Current stable (`main`) | **v0.1.0** — Prototype, Tier 0 ([download](https://github.com/LaurentCorten/GameDesigner_TFF_FutharksAdventure/releases/latest)) |
| Next milestone | Tier 0.5 — features descoped from Tier 0 (see [Roadmap](Documents/FutharksAdventure_RoadMap.md)) |

**Progress on `dev`** *(last update: 2026-12-14)*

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
| + | Tier 0.5 | ⏳ Next |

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
2. Open it with **Unity 6.5**.
3. Open the **Bootstrap** scene and press Play.
4. Unit tests: *Window > General > Test Runner > EditMode*.

### Credits & license
- Design and code: **Laurent Corten** — [LinkedIn](https://www.linkedin.com/in/laurentcorten/)
- External assets: <pack name, author, license> *(to be added)*

*Futhark's Adventure is a personal project, not affiliated with Motion Twin.*

© 2026 Laurent Corten. All rights reserved.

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
✅ **Prototype v0.1.0 publié** (décembre 2026) — le développement continue sur le palier 0.5.

| Version | Contenu |
|---|---|
| Version stable actuelle (`main`) | **v0.1.0** — Prototype, palier 0 ([télécharger](https://github.com/LaurentCorten/GameDesigner_TFF_FutharksAdventure/releases/latest)) |
| Prochain jalon | Palier 0.5 — éléments reportés du palier 0 (voir [Roadmap](Documents/FutharksAdventure_RoadMap.md)) |

**Avancement sur `dev`** *(dernière mise à jour : 14/12/2026)*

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
| + | Palier 0.5 | ⏳ À suivre |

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
2. L'ouvrir avec **Unity 6.5**.
3. Ouvrir la scène **Bootstrap** et lancer le Play mode.
4. Tests unitaires : *Window > General > Test Runner > EditMode*.

### Crédits et licence
- Design et code : **Laurent Corten** — [LinkedIn](https://www.linkedin.com/in/laurentcorten/)
- Assets externes : <nom du pack, auteur, licence> *(à venir)*

*Futhark's Adventure est un projet personnel, sans lien avec Motion Twin.*

© 2026 Laurent Corten. Tous droits réservés.