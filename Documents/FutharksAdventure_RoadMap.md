# FUTHARK'S ADVENTURE - Roadmap Proto (v3)

Base : GDD octobre 2026 (chapitre 10), revue le 08/12/2026, mise à jour le 16/12/2026.
Échéance : ~~slice fonctionnelle le 01/12/2026, produit fini le 15/12/2026.~~ Un bon proto jouable (palier 0), échéance dure le 15/12/2026.
Budget : ~10-15 h/semaine jusqu'au 22/11, ~30 h/semaine du 23/11 au 07/12, ~70 h du 08/12 au 15/12.

Légende :
[ ] à faire | [x] fait
(T) test unitaire EditMode | (V) vérification visuelle en Play mode | (D) décision à prendre
(+) "si le temps le permet" : hors noyau garanti, reporté sans regret

## Règles de travail

- Chaque phase produit quelque chose de JOUABLE avant de passer à la suivante.
- Règles du jeu en C# pur (Core) testées ; MonoBehaviours = colle fine ; données dans des ScriptableObjects.
- Communication logique -> affichage par événements (pas de dépendance directe).
- Point d'entrée unique : scène Bootstrap + Composition Root (seul endroit qui fait les new).
- Les [A DEFINIR] du GDD sont tranchés au moment où ils deviennent nécessaires, ou au playtest.
- Checkpoint : si J2 n'est pas atteint le 15/11, on revoit le périmètre.
- Checkpoint : si la Phase 5 n'est pas terminée le 04/12, on re-revoit le périmètre. -> Fait le 08/12 (Phase 5 terminée le 07/12) : boss et items sortis du palier 0.

---

## Planning (révision du 08/12)

| Palier | Contenu | Échéance |
|---|---|---|
| 0 - Proto | Ennemis, étages générés, étages successifs infinis, State Machine, mort, score, build | 15/12 (dure) |
| 0.5 - Polish | Évaluation du temps restant, puis priorités classées (voir Palier 0.5) | Si temps restant avant le 15/12 |
| 1 à 5 | Paliers du GDD 10.3 | Après le proto |

| Phase | Bloc | Estimation | Dates visees |
|---|---|---|---|
| 4 | Ennemis | ~15 h | 26/11 - 30/11 [terminé] |
| 5 | Génération | ~12 h | 01/12 - 07/12 [terminé] |
| 6 | RunManager et étages successifs | ~10 h | 08/12 - 09/12  [terminé] |
| 7 | State Machine, mort et score | ~10 h | 10/12 - 11/12  [terminé] |
| 8 | Build test, debug et équilibrage approximatif | ~2 h | 11/12 [terminé] |
| 9 | Petit polish et première release | ~10 h | 12/12 [terminé]  |
|---|---|---|---|
| 10 | Rescope des éléments du palier 0.5 selon les priorités | reste (~30 h) | 13/12 - 15/12 |
| 10.1 | Sprites et polices | ~8 h | 15/12 [terminé] |
| 10.2 | Retours visuels | ~4h | 16/12 [terminé] |

---

## Phase 1 - Setup du projet [terminé]

- [x] Projet Unity 6, Git, packages, arborescence, Assembly Definitions FutharksAdventure.{Core, Game, Tests}
- [x] (T) Les tests EditMode se lancent
- [x] Scène Bootstrap + script Bootstrap (Composition Root minimal)

---

## Phase 2 - Grille, affichage et tour par tour (S1) -> J1 [terminé]

Objectif : un carré qui se déplace sur une grille, un tour à la fois, caméra qui le suit.

### 2.1 Modèle de grille (Core) [terminé]
- [x] GridPosition, TileType, FloorGrid
- [x] (T) Tests verts

### 2.2 Vue de grille (Game) [terminé]
- [x] GridView : dessine TOUTE la FloorGrid dans un Tilemap (placeholders carrés de couleur)
- [x] Étage de test codé en dur (en attendant la génération procédurale de la Phase 5)
- [x] Convention : 1 case = 1 unité Unity
- [x] Caméra fixe cadrant l'étage de test (le suivi du joueur arrive en 2.4)
- [x] Hors grille : fond uni (case Empty)
- [x] (V) l’étage de test s’affiche en entier, correctement orienté

### 2.3 Système de tours (Core) [terminé]
- [x] (D) Séance de conception : tours, actions, déplacement, occupation des cases (avant tout code)
- [x] Direction : enum 4 directions cardinales + conversion en décalage GridPosition
- [x] EventBus : instance injectée (pas statique), Subscribe / Unsubscribe / Publish génériques
- [x] Entity (abstraite, setter de Position internal ; convention : seule OccupancyMap la modifie) + Player (vide pour l'instant)
- [x] OccupancyMap : couche des occupants, seule à modifier la position des entités
- [x] GameAction (abstraite) : CanExecute() public, TryExecute() avec garde, Execute() protégé
- [x] MoveAction : case praticable et libre, sinon refus sans tour ; publie EntityMoved
- [x] IntentResolver : traduit une intention en action (direction -> MoveAction en 2.3)
- [x] TurnManager : action acceptée = tour résolu, publie TurnResolved ; refus = rien ne se passe
- [x] (T) Direction, EventBus, OccupancyMap, MoveAction, IntentResolver, TurnManager

### 2.4 Input, affichage des entités, caméra, Bootstrap [terminé]
- [x] Input Actions asset - Action Map Gameplay : Move, RangedAttack
- [x] Lecture de l'input (clavier : flèches / ZQSD / WASD / pavé num) ; la logique ne connaît que des actions abstraites
- [x] EntityView : composant générique d'affichage d'une entité (joueur pour l'instant), déplacement instantané
- [x] Caméra qui suit le joueur (cinemachine);
- [x] Bootstrap : crée la grille, le joueur, l'input, le TurnManager, les vues, et les relie
- [x] (V) Le carré se déplace case par case, bloqué par les murs, la caméra le suit

### 2.5 Review de fin de phase [terminé]
- [x] Review globale de la structure, des scripts et des tests
- [x] (T) IntentResolverTests réactivés ; asmdef Tests renommé FutharksAdventure.Tests
- [x] EventBus : double abonnement ignoré, handler null refusé
- [x] MoveAction : invariant "position de départ" vérifié dans CanExecute (exception = bug, pas règle de jeu)
- [x] Gardes null des constructeurs (MoveAction, IntentResolver, TurnManager) ; taille de FloorGrid > 0
- [x] Gardes des scripts Game : Bootstrap, GridView, TileSetConfig, EntityView, InputController
- [x] (T) Tests de gardes complémentaires (EventBus, MoveAction, IntentResolver, TurnManager, FloorGrid, OccupancyMap, RoomCarver, Direction)
- [x] Conventions : `is null` en C# pur, `== null` pour UnityEngine.Object ; style NUnit Assert.That
- Reportés : input en Button (palier), conversion GridPosition -> monde (au prochain besoin), ratio de la Game view (Palier 0.5, Pixel Perfect Camera), ~~repasse de propreté (Phase 9)~~

---

## Phase 3 - Le joueur (S2) [terminé]

### 3.1 Stats et ressources [terminé]
- [x] Creature : Entity (Core) : PV, PV max, VisionRange, TakeDamage, IsDead (déduit des PV)
- [x] Player : Creature : nourriture, hachettes, TryConsumeFood
- [x] (D) VisionRange porte par Creature : remplace detectionDistance des ennemis
- [x] PlayerConfig (SO) lu par Bootstrap : PV 17, nourriture 150, hachettes 3, VisionRange 6
- [x] Coût du tour : -1 nourriture ; à 0 : -1 PV par tour (le tour qui mange la dernière nourriture ne coûte pas de PV)
- [x] Événements FoodChanged (Current), HealthChanged (Creature, Amount), PlayerDied
- [x] Ordre : EntityMoved -> FoodChanged | HealthChanged -> PlayerDied -> TurnResolved
- [x] Garde : joueur mort -> SubmitMove refusé silencieusement
- [x] (T) Consommation, famine, mort par famine sans ennemi ; TestFactory.CreatePlayer pour les tests
- [x] (D) Techno UI : uGUI (Canvas + TextMeshPro)
- [x] (D) Orchestration du tour : étapes explicites dans TurnManager (action -> coût du tour -> TurnResolved)
- [x] HUD : squelette du HUD final ; PV, nourriture, hachettes rafraîchis sur TurnResolved
- [x] (V) PV et nourriture évoluent à l'écran à chaque tour, famine visible

### 3.2 Combat [terminé]
- [x] (D) Où vit la logique "dégâts + HealthChanged + PlayerDied" (aujourd'hui privée dans TurnManager) pour qu'AttackAction la réutilise
- [x] Attaque mêlée : MoveAction vers une case ennemie => AttackAction
- [x] Dégâts fixes, toujours touché (le test de touche est un ajout de palier)
- [x] ThrowAction + sélection automatique de cible (règles GDD 4.5) :
      alignement 4 axes, portée = VisionRange (carré), ligne de visée non bloquée par un mur,
      pas de case adjacente, plus proche, égalité -> cible précédente, sinon moins de PV
      (D) égalité de PV aussi : premier de la liste
- [x] Aucune cible ou stock vide : action refusée, aucun tour, aucune hachette perdue
- [x] (D) Entrée du TurnManager : une méthode Submit par action ~~ou Submit(intent)~~
- [x] HUD : le compteur de hachettes (déjà affiché) diminue au lancer
- [x] (V) Le stock de hachettes diminue à l'écran, refus ~~visible~~ sans tour consommé
- [x] (T) Un test par règle du tableau 4.5

(L'ancienne 3.3 "Potion et inventaire" est fusionnée dans la Phase 7 - Items.)

---

## Phase 4 - Ennemis [terminé]

### 4.1 Décisions [terminé]
- [x] (D) Ordre du tour : action du joueur (coûts prélevés à l'usage) -> coût du tour -> ennemis dans l'ordre de la liste -> TurnResolved
- [x] (D) Déroulé séquentiel gardé pour le proto : un joueur qui fuit n'est plus adjacent quand le monstre joue (résolution simultanée reportée, voir paliers)
- [x] (D) Les ennemis utilisent les mêmes GameAction que le joueur (MoveAction, AttackAction, StayAction)
- [x] (D) Déplacement : BFS sur les murs seulement (les autres créatures sont ignorées pour le calcul) ; cases occupées par une autre créature que la cible écartées avant le tirage ; aucune option : rester sur place (StayAction)
- [x] (D) Liste des ennemis : List<EnemyBrain> dans le TurnManager (chaque cerveau expose Self), passée au constructeur, construite en début d'étage ; ennemis morts sautés (IsDead), purgés en fin de tour ; AddEnemy si besoin (Phase 5)
- [x] (D) Hasard : une seule instance de System.Random injectée (anticipation de la Phase 5)
- [ ] (D) PROVISOIRE, à reconfirmer en 4.3 : joueur mort pendant la phase ennemie => arrêt de la phase ennemie ; sinon TryExecute false d'une action ennemie = bug (exception), pas de nouvel essai ; un seul PlayerDied

### 4.2 IA des ennemis (Core) - feature/enemy-ai [terminé]
- [x] WeightedRandom.TryPick (sélection pondérée) : poids int, 0 valide, négatif = exception, liste vide ou total 0 = false
- [x] DistanceMap.Bake (BFS depuis la cible, seuls les murs bloquent) ; GetTileValue ; GetDirectionsValues (None + 4 cardinales, exception depuis la cible ou une case U) ; Pathfinder supprimé
- [x] Direction.None (= 0, décalage (0,0)) ; AllCardinals dérivé de l'enum, sans None
- [x] Entity.LastPosition écrite par l'OccupancyMap (Place, Move, Stay) ; cap = Position - LastPosition
- [x] StayAction : rester est un choix (toujours acceptée, aucun événement, efface le cap), créée par ResolveMove(None)
- [x] EnemyBrainSettings (readonly struct) : 7 probabilités [0,100] (StrollForward, StrollEachSide, StrollBackward, StrollStay, ChaseCloser, ChaseStay, ChaseFurther)
- [x] EnemyBrain (pattern Strategy, IEnemyBrain abandonnée) : Decide() -> GameAction ; Chase si le joueur est dans le carré de rayon VisionRange (Chebyshev, murs ignorés) ET accessible, sinon Stroll ; cible adjacente => pas de Stay ; un seul tirage pondéré ; total 0 => Stay
- [x] ChaseBehaviour : catégories closer / stay / further (d-1 / d / d+1), parts exactes sans division
- [x] StrollBehaviour : forward / chaque côté / backward / stay selon le cap ; sans cap : cardinales libres à égalité, Stay à 0 (jamais deux Stay d'affilée, sauf si bloqué)
- [x] Guard (Core, internal) : NotNull, InRange
- [x] (T) WeightedRandom, DistanceMap, Direction, OccupancyMap (LastPosition), StayAction, IntentResolver (None),
      EnemyBrainSettings, EnemyBrain (détection, attaque, proportions exactes, cases occupées, cap)
- Reportés : BrainContext (behaviours sans état, créés une seule fois) ; ~~migration des gardes vers Guard (Phase 9)~~

### 4.3 Tour des ennemis (Core) - feature/enemy-turn [terminé]
- [x] Phase ennemie dans le TurnManager : Decide() puis TryExecute() pour chaque cerveau, dans l'ordre de la liste
- [x] Bootstrap : instance de System.Random, un EnemyBrain par ennemi (EnemyBrainSettings par défaut via MockEnemyConfig)
- [x] (D) Reconfirmer la gestion provisoire de l'échec d'une action ennemie (voir 4.1)
- [x] (T) Les ennemis jouent après le coût du tour et avant TurnResolved ; aucun ennemi ne joue si l'action du joueur est refusée
- [x] (T) Deux ennemis frappent un joueur mourant dans le même tour : un seul PlayerDied (condition = passage vivant -> mort)
- [x] (T) Ennemi mort en cours de tour : sauté, puis purgé de la liste
- [x] (T) Conflit de case : le premier de la liste gagne

### 4.4 Mort des ennemis - feature/enemy-views [terminé]
- [x] EnemyDied (porte l'instance d'Enemy) publié par le DamageHandler à la mort d'un ennemi ; ordre : HealthChanged -> retrait de l'OccupancyMap -> EnemyDied ; PlayerDied inchangé ; points de score en Phase 8
- [x] EntityView réutilisée pour les ennemis : apparition, déplacement, disparition à la mort (Destroy, TEMPORARY)
- [x] (T) EnemyDied publié une seule fois, jamais pour le joueur ; case déjà libre et position conservée à la réception

### 4.5 Données des ennemis - feature/enemy-data [terminé]
- [x] EnemyConfig (SO, un asset par monstre, ex-MockEnemyConfig) : nom, PV, dégâts, VisionRange, les 7 probabilités ([Range(0,100)]), prefab de vue ; score et drop ajoutés le moment venu (Phases 7 et 8)
- [x] Enemy.Name (Core) ; DataMappers (Game, statique) : EnemyConfig -> Enemy + EnemyBrainSettings + prefab
- [x] Prefab de base Enemy + un Prefab Variant par type
- [x] 2 types de monstres garantis aux stats distinctes ; 3e type (+)

### 4.6 Projectile - feature/throw-view [terminé]
- [x] (D) Projectile quasi instantané, sans blocage de l'input (réactivité avant tout)
- [x] HatchetThrown (Thrower, Target) publié par ThrowAction avant les dégâts
- [x] ThrowDisplay (abonné à HatchetThrown) instancie un Projectile : positions copiées à la réception, orienté vers la cible, détruit à l'arrivée
- [x] GameGuard (Game) : garde null qui utilise le == de Unity pour les UnityEngine.Object, ?? sinon
- [x] (T) HatchetThrown publié une fois, avant HealthChanged / EnemyDied, jamais sur un refus

### 4.7 Validation [terminé]
- [x] (V) Combat jouable à l'écran, famine fonctionnelle, un monstre peut être semé

---

## Phase 5 - Génération procédurale [terminé]

### 5.1 Décisions [terminé]
- [x] (D) Étage de taille fixe 23x23 = 3 x taille max de pièce (7) + 2 murs de bordure ; centres fixes (4, 11, 18), taille calculée depuis la config
- [x] (D) Pièces : largeur et hauteur impaires tirées séparément et uniformément dans {3, 5, 7}, ou pièce 1x1 avec une probabilité paramétrable
- [x] (D) Gabarit : 9 centres + 12 couloirs droits en Floor, puis pièces creusées autour des centres (Floor uniquement), puis post-process Empty -> Wall (toute case Empty voisine, 8 directions, d'une case praticable)
- [x] (D) Wall reste dans le Core ; la Rule Tile ne gère que l'aspect des murs (palier 0.5)
- [x] (D) Fusion visuelle : deux pièces de 7 face à face se touchent sans mur ; elles restent deux pièces distinctes pour les calculs ; max 2 pièces par bloc fusionné (+, sinon palier)
- [x] (D) Entrée et sortie : pièces différentes, jamais dans un couloir ni sur une porte (case de la pièce devant un couloir), distance BFS >= distance min (inclusive, 5 au départ)
- [x] (D) Monstres : densité en % (int) des cases éligibles, division entière, minimum 1 si densité > 0 et au moins une case éligible ; éligibles = cases de pièce (portes et sortie comprises), hors couloirs et croisements 1x1, distance BFS à l'entrée >= EntryMinSpawnDistance (inclusive, 3 au départ) ; ensuite déplacement libre sur tout le praticable
- [x] (D) DifficultyTier absolu porté par EnemyConfig, EnemyDto et Enemy (score, tables de loot) ; chaque biome a son pool d'EnemyConfig ; plusieurs monstres par palier autorisés ; tirage pondéré du palier, puis tirage uniforme parmi les monstres du palier
- [x] (D) Poids par palier : une liste de poids par étage dans BiomeLayersConfig, palier = index + 1 ; au-delà de la dernière liste, la dernière est réutilisée ; le mapper choisit celle de l'étage, le DTO ne porte que la liste courante ; à terme : formule incrémentale
- [x] (D) Seed de run tirée au lancement, seed sérialisée pour le debug ; un Random par étage, créé depuis la seed d'étage et partagé par tout l'étage (génération, IA...) ; dérivation sans seeds d'étage consécutives (premier sur l'étage ou Random maître, choix au codage)
- [x] (D) Le Core ne reçoit que des DTO (BaseLayerDto, BiomeLayersDto, PlayerDto, EnemyDto) ; SO et prefabs restent côté Game ; le nom du monstre est extrait du nom de l'asset par le mapper
- [x] (D) Validation des Config : OnValidate passe par le mapper et les gardes des DTO (ConfigValidator), aucune règle dupliquée
- [x] (D) OccupancyMap publie EntityPlaced / EntityMoved / EntityRemoved ; OccupancyView écoute ces 3 événements, instancie et pilote les EntityView (devenues passives), prefab retrouvé par nom (Dictionary nom -> prefab) ; détruira toutes les vues au changement d'étage ; la vue du joueur est réinstanciée à son placement (caméra rebranchée), au changement d'étage (Phase 6)
- [x] (D) Joueur créé une seule fois par run, placé sur l'entrée à chaque étage
- [x] (D) Destruction de la vue d'un ennemi mort : ~~EntityView (actuel, TEMPORARY) ou~~ OccupancyView

### 5.2 Génération de la grille (Core) - feature/floor-generation [terminé]
- [x] RoomCarver.CarveRoom(grid, RoomData) : Floor uniquement, déterministe (murs et Sides retirés), primitive générique
- [x] RoomData (centre + taille, Contains, IsDoor) ; FloorData (grille + pièces)
- [x] FloorGrid : entrée/sortie stockées (SetEntryAndExit internal, GetEntryPosition / GetExitPosition),
      SetTileType refuse Entry/Exit et l'écriture sur ces cases
- [x] BaseLayerDto (gardes : tailles impaires, min <= max, au moins 2 pièces restantes, essais >= 1)
- [x] GridGenerator.GenerateFloor : ComputeData, SetBaseLayer, PickRoomSizes, CarveRooms, SetWalls, TryPickEntryAndExitTiles
      - croisement 1x1 = pas une pièce (chances + max par étage)
      - entrée/sortie : parcours mélangé (Fisher-Yates, SystemTypeExtensions.Shuffle), sans boucle de réessai, distance BFS >= minimum
      - aucune paire possible => l'étage complet est régénéré, jusqu'à MaxGenerationAttempts, puis exception
- [x] FloorSeed.Derive(runSeed, floorNumber)
- [x] (T) RoomCarver, RoomData, FloorGrid, BaseLayerDto, FloorData
- [x] (T) Étapes du générateur une par une (GridGeneratorStepsTests)
- [x] (T) 1000 seeds (GridGeneratorTests) : taille, gabarit, tailles de pièces, croisements, murs (aucun Wall isolé, aucun Empty contre une case praticable), une seule entrée et une seule sortie dans deux pièces différentes, hors portes, sortie atteignable à distance >= minimum, même seed = même étage
- [x] (T) Seeds d'étage déterministes, différentes et non consécutives

### 5.3 Config de la grille (Game) [terminé]
- [x] BaseLayerConfig (SO) + mapper -> BaseLayerDto
- [x] Bootstrap : GridGenerator remplace BuildTestFloor, seed de run tirée au lancement
- [x] (V) Un étage généré s'affiche, différent à chaque seed, identique à seed égale

### 5.4 Génération des entités (Core) - feature/entity-generator [terminé]
- [x] Enemy.DifficultyTier ; EnemyDto ; PlayerDto ; BiomeLayersDto (copie défensive, IReadOnlyList, gardes des paliers)
- [x] Refacto : OccupancyMap publie EntityPlaced(Entity, GridPosition), EntityMoved(Entity, From, To), EntityRemoved(Entity)
- [x] EntityGenerator (une instance par étage) : CreatePlayer, PlacePlayer, CreateAndPlaceEnemies(Player) -> IReadOnlyList<EnemyBrain>
      - cases éligibles via les RoomData de FloorData et une DistanceMap depuis l'entrée
      - positions mélangées une fois, sans boucle de réessai ; manque de positions = bug (exception)
      - le joueur-cible est passé en paramètre, pas stocké (cible non figée à terme)
- [x] (T) DTO : gardes de PlayerDto, EnemyDto, BiomeLayersDto
- [x] (T) Joueur créé sans être placé, placé sur l'entrée, EntityPlaced publié, stats conservées d'un étage à l'autre
- [x] (T) Nombre d'ennemis = densité x cases éligibles (petit étage fixe + 100 seeds) ; positions éligibles, libres et distinctes ; paliers tirés selon les poids (poids 0 jamais tiré), tirage uniforme dans un palier ; un cerveau et un EntityPlaced par ennemi
- [x] (T) Toutes les entités placées par le générateur sont sur une case praticable (1000 seeds) ; même seed = mêmes ennemis

### 5.5 Données de biome (Game) - fusionné dans feature/entity-generator [terminé]
- [x] EnemyConfig : DifficultyTier ; nom extrait du nom de l'asset (après le dernier "_")
- [x] BiomeLayersConfig (SO) : EnemyPool, densité, distance min à l'entrée, une liste de poids par étage (palier = index + 1)
- [x] Mappers : BiomeLayersConfig + numéro d'étage -> BiomeLayersDto + Dictionary nom -> prefab (noms en double refusés) ; PlayerConfig -> PlayerDto ; prefab obligatoire
- [x] ConfigValidator : OnValidate de tous les Config via les mappers (erreur cliquable dans la console)
- [x] (D) Palier = index + 1 dans la liste de poids ; offset de palier par biome (biome 2, hors scope)

### 5.6 Vues des entités et Bootstrap (Game) - feature/occupancy-view [terminé]
- [x] OccupancyView : écoute EntityPlaced / EntityMoved / EntityRemoved, instancie (prefab par nom) et pilote les EntityView (joueur compris)
- [x] EntityView passive : plus d'abonnement au bus
- [x] Bootstrap : nouvel ordre de construction (EntityGenerator, joueur créé si absent), mock enemy supprimé
- [x] (V) Un étage généré complet se joue : joueur sur l'entrée, monstres répartis, combat fonctionnel

---

## Phase 6 - RunManager et étages successifs [terminé]

### 6.1 Décisions [terminé]
- [x] (D) Bootstrap = démarrage seulement : Init des GameObjects de la scène dans le bon ordre, puis passe la main à la State Machine (pas de passage tout-prefab) ; en Phase 6, en attendant la State Machine, le Bootstrap lance directement la run (TEMPORARY)
- [x] (D) La run appartient à l'état Run : RunState.Enter() la crée via une fabrique fournie par le Bootstrap, RunState.Exit() l'abandonne => durée de vie du RunManager = une run (on recrée plutôt que de nettoyer)
- [x] (D) RunManager côté Game, classe C# simple (pas de MonoBehaviour) : coordinateur qui délègue et parle directement aux vues, à la caméra, à l'input et aux mappers ; construction de l'étage dans une méthode privée BuildFloor() (extraction en classe du Core reportée au palier 0.5, avec l'étage de boss)
- [x] (D) Pas de retour aux étages précédents ; chaque étage est entièrement recréé (références perdues, GC)
- [x] (D) Durées de vie :
      - App : State Machine, InputMap, InputController, Canvas/HUD, GridView, caméra
      - Run : RunManager, EventBus, Player, seed de run, compteur d'étage
      - Init du HUD et de ThrowDisplay une fois dans StartRun, Init de l'OccupancyView rappelé à chaque étage, même procédure qu'au premier (gardes -> désabonnement de l'ancien bus -> assignations -> abonnement) ; l'OccupancyView nettoie ses vues dans son Init
      - Étage : Random, seed d'étage, FloorData/FloorGrid, OccupancyMap, DamageHandler, TargetSelector, IntentResolver, EntityGenerator, cerveaux, TurnManager
- [x] (D) Un EventBus par run ; seuls les objets de durée de vie >= run s'y abonnent (aucune classe d'étage ne s'abonne) ; tout le monde peut publier
- [x] (D) Init des vues : désabonnement de l'ancien bus (_eventBus?.Unsubscribe) avant de prendre le nouveau
- [x] (D) InputController : TurnManager retiré du ctor, SetTurnManagerRef appelé à chaque étage ; Input Map Gameplay activée seulement dans l'état Run (Phase 7)
- [x] (D) Fin de tour : le RunManager écoute TurnResolved, un seul point de décision : joueur mort ? -> fin de run ; sinon joueur sur la sortie ? -> étage suivant ; sinon on continue (la phase ennemie s'arrête déjà à la mort, option A)
- [x] (D) Pas de blocage d'input pendant la transition (tout est synchrone) ; blocage avec les animations au palier 0.5
- [x] (D) Fin de run signalée au RunState par un callback / event C# du RunManager (pas par le bus de run)
- [x] (D) Pas d'état dans le RunManager (pas de victoire au palier 0) ; étages infinis, boss reporté au palier 0.5
- [x] (D) Changement d'étage : reset de l'OccupancyView via Init, GridView.Render, caméra rebranchée sur la nouvelle vue du joueur, SetTurnManagerRef ; projectiles en vol laissés tels quels

### 6.2 Préparation au changement d'étage (Game) - refactor/floor-lifetime [terminé]
- [x] InputController : SetTurnManagerRef, plus de TurnManager au ctor
- [x] OccupancyView, PlayerStatsDisplay, ThrowDisplay : Init rappelable (désabonnement de l'ancien bus)
- [x] OccupancyView : destruction de toutes les vues (fin d'étage)
- [x] (V) Le jeu tourne comme avant (aucune régression)

### 6.3 RunManager (Game) - feature/run-manager [terminé]
- [x] RunManager : début de run (bus, joueur, seed de run, Init des vues de run), BuildFloor(), écoute de TurnResolved, changement d'étage, events C# pour prévenir le Bootstrap des changements d'étage et de la fin de run
- [x] Bootstrap : allégé, lance la run en TEMPORARY (remplacé par le RunState en Phase 7)
- [x] (V) Marcher sur la sortie génère l'étage suivant, stats du joueur conservées, caméra et input suivent
- [x] (V) Mort : plus aucun input accepté, la fin de run est signalée (log en attendant la Phase 7)
- [x] (+) Panneau de debug : seed de run, seed d'étage, numéro d'étage

---

## Phase 7 - State Machine, mort et score [terminé]

### 7.1 Décisions [terminé]
- [x] (D) State Machine générique en C# pur (Core), testée : StateMachine<TState, TTrigger> + interface IState (OnEnter / OnExit) ; états = classes côté Game
- [x] (D) Table de transitions (état courant + trigger -> état cible), configurée au boot par le Bootstrap avec une syntaxe fluide (In / On / Goto / Execute) ; le Bootstrap ne fait que brancher, puis Start(Menu), puis plus rien
- [x] (D) Les états ne se connaissent pas : ils reçoivent seulement Fire (Action<GameTrigger>) ; triggers nommés d'après ce qui s'est passé (NewRun, PlayerDied, BackToMenu ; plus tard Pause, Resume, Abandon)
- [x] (D) Actions de transition (anticipation validée pour le menu pause) : OnEnter / OnExit = ce qui est vrai quelle que soit la flèche ; ce qui dépend du chemin est attaché à la flèche (Menu -NewRun-> Run : créer la run)
- [x] (D) Ordre d'exécution d'un Fire : OnExit de l'état quitté -> action de transition -> OnEnter de l'état cible
- [x] (D) Transition inconnue = exception ; Fire appelé pendant une transition (OnExit, action, OnEnter) = exception
- [x] (D) États : Menu, Run, Death ; RunState crée la run via une fabrique (Func<RunManager>) fournie par le Bootstrap, sans garder le RunManager ; transition à la mort immédiate (synchrone)
- [x] (D) Quitter n'est pas un trigger : Action injectée dans le MenuState (Application.Quit + arrêt du Play mode dans l'éditeur, #if UNITY_EDITOR)
- [x] (D) RunResultHolder (durée App) : enveloppe créée au boot et injectée dans le RunManager, qui y écrit le RunResultDto (Score, FloorReached, Seed) à la mort ; lu par le DeathState dans OnEnter ; un abandon (futur) n'écrit rien
- [x] (D) Une seule scène, panneaux UI affichés / masqués par les états ; menu = panneau opaque ; écran de mort = pop-up centrale par-dessus le dernier étage figé (les vues ne sont pas détruites, l'Init de l'OccupancyView fait le ménage à la run suivante)
- [x] (D) Input : Gameplay activé dans Run.OnEnter, désactivé dans Run.OnExit ; menus à la souris via l'EventSystem (pas de map UI, clavier hors scope)
- [x] (D) Nouvelle seed à chaque run, tirée par le RunManager ; debug du Bootstrap : seed forcée != 0 => même seed à chaque run ; étage de départ != 0 => départ forcé à cet étage
- [x] (D) Score : ScoreValue propre à chaque ennemi (EnemyConfig -> EnemyDto -> Enemy) ; points par étage passé propres au biome (BiomeLayersConfig) ; l'étage de la mort ne rapporte rien
- [x] (D) Classes : RunManager (coordinateur, n'additionne rien) + ScoreKeeper (Core, durée run, abonné au bus à EnemyDied et FloorCompleted, publie ScoreChanged) + ScoreDisplay (Game, écoute ScoreChanged) ; StatsTracker plus tard, séparé (SRP)
- [x] (D) FloorCompleted publié sur le bus par le RunManager quand le joueur atteint la sortie ; points d'étage transmis au ScoreKeeper par le RunManager à chaque BuildFloor (SetFloorCompletionPointsValue)

### 7.2 State Machine (Core) - feature/state-machine [terminé]
- [x] IState (OnEnter / OnExit)
- [x] StateMachine<TState, TTrigger> : configuration fluide (In / On / Goto / Execute), Start, Fire, Current
- [x] (T) Start appelle OnEnter de l'état initial
- [x] (T) Transition valide : ordre OnExit -> action -> OnEnter, Current mis à jour
- [x] (T) Transition sans action
- [x] (T) Trigger inconnu pour l'état courant => exception
- [x] (T) Fire pendant OnExit / action / OnEnter => exception

### 7.3 Score (Core) - feature/score [terminé]
- [x] ScoreValue : EnemyConfig -> EnemyDto -> Enemy (gardes et OnValidate comme le reste)
- [x] Points d'étage : BiomeLayersConfig -> DTO
- [x] Événements FloorCompleted et ScoreChanged
- [x] ScoreKeeper : abonné à EnemyDied et FloorCompleted, publie ScoreChanged
- [x] ScoreDisplay dans le HUD : Init (bus de run, valeur initiale), réagit à ScoreChanged
- [x] RunManager : publie FloorCompleted, crée le ScoreKeeper et Init le ScoreDisplay dans StartRun
- [x] (T) Score : kills, étages passés, étage de la mort non compté, ScoreChanged publié
- [x] (V) Le score monte en tuant un monstre et en prenant la sortie

### 7.4 États et UI (Game) - feature/game-states [terminé]
- [x] RunResultDto (readonly struct : Score, FloorReached, Seed) + RunResultHolder (Core)
- [x] GameTrigger (Game) : NewRun, PlayerDied, BackToMenu
- [x] Panneaux (MonoBehaviour) : MenuPanel et DeathPanel (Show / Hide, events C# des boutons), HudPanel (Show / Hide)
- [x] MenuState : panneau opaque, boutons Nouvelle run (Fire NewRun) et Quitter (Action injectée)
- [x] RunState : fabrique de run fournie au boot, CreateRun attaché à la flèche NewRun, abonnement à RunEnded => Fire PlayerDied, HUD et input Gameplay on / off
- [x] DeathState : pop-up centrale, résultat lu dans le RunResultHolder, bouton Retour au menu (Fire BackToMenu)
- [x] RunManager : écrit le RunResultDto dans le holder à la mort, tire la seed de run à chaque StartRun ; ChangingFloor supprimé
- [x] Bootstrap : création des états, table de transitions, Start(Menu) ; suppression du lancement TEMPORARY de la Phase 6 et du panneau de debug
- [x] (V) Menu -> Run -> mort -> pop-up -> Menu -> nouvelle run : tout est remis à zéro (stats, score, étage, seed)
- [x] (V) Plusieurs runs enchaînées sans relancer le jeu
- [x] (V) Quitter fonctionne dans l'éditeur

---

## Phase 8 - Build test, debug et équilibrage [terminé]

- [x] Build PC testé (pas seulement l'éditeur)
- [x] Debug des bloquants
- [x] Équilibrage approximatif via les SO (sans items : nourriture et hachettes de départ, PV, VisionRange, densités, stats des monstres)
- [x] (V) Critères du GDD 10.4 validés, hors leaderboard, boss et items

---

## Phase 9 - Petit polish et première release -> PROTO (fin du palier 0) [terminé] 

- [x] Repasse de propreté : TEMPORARY, gardes, using, documentation du code, accents dans la roadmap, repasse du GDD, ReadMe
- [x] Merge dev → main et Release GitHub

---

## Phase 10 - Rescope des éléments du palier 0.5 selon les priorités

### 10.1 Sprites et polices - feature/sprites-fonts [terminé]
- [x] (D) Charte UI : fond bleu nuit ; titres en Viking or (exception : "You died" en rouge sang) ; boutons en Viking vert-de-gris ; texte en Almendra gris pierre ; valeurs numériques en Viking
- [x] (D) Effets de material (contour, biseau) réservés au texte d'affichage en grande taille ; un preset de material TMP par usage (Title, Button), rangé avec sa police
- [x] Sprites : tuiles (entrée, sortie, sol, mur), joueur, monstres (draugr, loup), hachette ; viande et potion prêtes pour les items de base
- [x] UI : panneaux, barres et slots (Pixel UI Kit)
- [x] Polices : Viking (1001Fonts FFC) et Almendra (OFL)
- [x] (D) Licences : assets non redistribuables (Asset Store, .ttf Viking) exclus du dépôt, seuls leurs .meta sont versionnés (GUID conservés) ; arts rangés en Proto_CC0 / Proto_Restricted
- [x] ReadMe : installation des assets tiers et crédits de tous les artistes
- [x] (V) Menu, HUD, écran de mort et étages affichés avec les nouveaux visuels
- Reportés : Pixel Perfect Camera et Pixels Per Unit harmonisés (aujourd'hui de 8 à 64 selon les sprites), Rule Tile des murs

### 10.2 Retours visuels - feature/visual-feedbacks [terminé]
- [x] Chiffre de dégâts flottant en Viking au-dessus de la créature touchée (famine comprise), montée en ease-out
- [x] Clignotement rouge du sprite touché
- [x] Fondu du sprite à la mort d'un ennemi, la vue passant devant les autres pendant le fondu
- [x] (D) Effets autonomes et non bloquants (input jamais bloqué) ; teinte (RGB) et fondu (alpha) sur deux canaux séparés, couleur recomposée à un seul endroit ; `Update` des vues actif seulement pendant un effet
- [x] (V) Coups, famine, mort d'un ennemi et ennemi tué pendant qu'il clignote vérifiés en jeu
- [x] Bord rouge à l'écran quand le joueur est touché (vignette générée, remise à zéro à chaque run)
- [x] « Floor N » affiché au début de chaque étage (événement `FloorStarted`)
- [x] Orientation gauche/droite des créatures selon leur dernier déplacement horizontal ou leur lancer, réglage par prefab pour le sens d'origine du sprite
- [x] Orientation de la hachette en vol selon la direction du lancer (rotation + flipX)


## Palier 0.5 - Descoped features

Étape 1 : évaluer le temps restant, puis classer et implanter les priorités suivantes.

Priorités (à classer) :
- ~~Sprites~~ -> fait en 10.1 ; restent : Pixel Perfect Camera, Pixels Per Unit harmonisés, Rule Tile des murs
- Boss : étage de boss (une grande pièce, le boss garde la sortie), boss = gros monstre, victoire ; extraction de la construction d'étage (BuildFloor) en classe du Core
- Animations : déplacement / attaque, blocage de l'input pendant les animations, projectile synchronisé avec la mise en scène, HUD vérifié avec les animations
- Items de base : nourriture et hachettes au sol pour recharger les stocks, potion de vie au sol en usage direct (ramassage = consommation) (contenu de l'ancienne Phase 8 Items, version sans inventaire)
- Autres items : inventaire en file de 3 emplacements, drops de monstres...
- ~~Retours visuels~~ -> fait en 10.2 ; reste : ramassage (avec les items)
- Bruitages : pas, coup porté, coup reçu, ramassage, mort, musique
- Brouillard : états par case, zone carrée de rayon VisionRange


Hors priorités (palier 0.5 jusqu'à nouvel ordre) :
- Leaderboard local JSON, top 10
- Menu pause : état Pause ; Run -Pause-> Pause et Pause -Resume-> Run sans action sur la run ; Pause -Abandon-> Menu = annulation (aucun résultat écrit, pas de passage par le DeathState) ; nettoyage de la run à concevoir à ce moment-là
- Attaque à distance des monstres
- Mapper : les paliers à poids 0 ne sont pas transmis au BiomeLayersDto

---

## Paliers après le proto (GDD 10.3)

- Palier 1 : arme, armure, item nourriture -> PV, quelques runes, ceinture (+)
- Palier 2 : monnaie, marchands
- Palier 3 : lootables de score
- Palier 4 : grandes potions, plus de sorts
- Palier 5 : familiers
- Palier à définir : test de touche (Dex), support manette, refacto des inputs directionnels en actions Button plutôt que Value, tester alternative = Résolution simultanée du tour : décisions de toutes les créatures -> TurnResolved -> application des changements -> mise en scène (le joueur qui fuit un monstre adjacent prend un coup en passant), Identifiant unique sur Entity

## Hors scope pour le moment

Monnaie, marchands, équipement, bijoux, runes, grandes potions, item de transformation, familiers, artefacts, autres biomes (!=> MaJ points d'étage dans ScoreKeeper!), Odin, tactile, manette, mécaniques de biome, test de touche.
Hors scope définitif : interface de seed (saisie, affichage, partage).