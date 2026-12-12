# FUTHARK'S ADVENTURE - Roadmap Proto (v3)

Base : GDD octobre 2026 (chapitre 10), revue le 08/12/2026.
Echeance : ~~slice fonctionnelle le 01/12/2026, produit fini le 15/12/2026.~~ Un bon proto jouable (palier 0), echeance dure le 15/12/2026.
Budget : ~10-15 h/semaine jusqu'au 22/11, ~30 h/semaine du 23/11 au 07/12, ~70 h du 08/12 au 15/12.

Legende :
[ ] a faire | [x] fait
(T) test unitaire EditMode | (V) verification visuelle en Play mode | (D) decision a prendre
(+) "si le temps le permet" : hors noyau garanti, reporte sans regret

## Regles de travail

- Chaque phase produit quelque chose de JOUABLE avant de passer a la suivante.
- Regles du jeu en C# pur (Core) testees ; MonoBehaviours = colle fine ; donnees dans des ScriptableObjects.
- Communication logique -> affichage par evenements (pas de dependance directe).
- Point d'entree unique : scene Bootstrap + Composition Root (seul endroit qui fait les new).
- Les [A DEFINIR] du GDD sont tranches au moment ou ils deviennent necessaires, ou au playtest.
- Checkpoint : si J2 n'est pas atteint le 15/11, on revoit le perimetre.
- Checkpoint : si la Phase 5 n'est pas terminee le 04/12, on re-revoit le perimetre. -> Fait le 08/12 (Phase 5 terminee le 07/12) : boss et items sortis du palier 0.

---

## Planning (revision du 08/12)

| Palier | Contenu | Echeance |
|---|---|---|
| 0 - Proto | Ennemis, etages generes, etages successifs infinis, State Machine, mort, score, build | 15/12 (dure) |
| 0.5 - Polish | Evaluation du temps restant, puis priorites classees (voir Palier 0.5) | Si temps restant avant le 15/12 |
| 1 a 5 | Paliers du GDD 10.3 | Apres le proto |

| Phase | Bloc | Estimation | Dates visees |
|---|---|---|---|
| 4 | Ennemis | ~15 h | 26/11 - 30/11 [termine] |
| 5 | Generation | ~12 h | 01/12 - 07/12 [termine] |
| 6 | RunManager et etages successifs | ~10 h | 08/12 - 09/12  [termine] |
| 7 | State Machine, mort et score | ~10 h | 10/12 - 11/12  [termine] |
| 8 | Build test, debug et equilibrage approximatif | ~2 h | 11/12 [termine] |
| 9 | Petit polish et première release | ~10 h | 12/12 |
| + | Rescope des éléments du palier 0.5 selon les priorites | reste (~30 h) | 13/12 - 15/12 |

---

## Phase 1 - Setup du projet [termine]

- [x] Projet Unity 6, Git, packages, arborescence, Assembly Definitions FutharksAdventure.{Core, Game, Tests}
- [x] (T) Les tests EditMode se lancent
- [x] Scene Bootstrap + script Bootstrap (Composition Root minimal)

---

## Phase 2 - Grille, affichage et tour par tour (S1) -> J1 [termine]

Objectif : un carre qui se deplace sur une grille, un tour a la fois, camera qui le suit.

### 2.1 Modele de grille (Core) [termine]
- [x] GridPosition, TileType, FloorGrid
- [x] (T) Tests verts

### 2.2 Vue de grille (Game) [termine]
- [x] GridView : dessine TOUTE la FloorGrid dans un Tilemap (placeholders carres de couleur)
- [x] Etage de test code en dur (en attendant la generation procedurale de la Phase 5)
- [x] Convention : 1 case = 1 unite Unity
- [x] Camera fixe cadrant l'etage de test (le suivi du joueur arrive en 2.4)
- [x] Hors grille : fond uni (case Empty)
- [x] (V) l’etage de test s’affiche en entier, correctement oriente

### 2.3 Systeme de tours (Core) [termine]
- [x] (D) Seance de conception : tours, actions, deplacement, occupation des cases (avant tout code)
- [x] Direction : enum 4 directions cardinales + conversion en decalage GridPosition
- [x] EventBus : instance injectee (pas statique), Subscribe / Unsubscribe / Publish generiques
- [x] Entity (abstraite, setter de Position internal ; convention : seule OccupancyMap la modifie) + Player (vide pour l'instant)
- [x] OccupancyMap : couche des occupants, seule a modifier la position des entites
- [x] GameAction (abstraite) : CanExecute() public, TryExecute() avec garde, Execute() protege
- [x] MoveAction : case praticable et libre, sinon refus sans tour ; publie EntityMoved
- [x] IntentResolver : traduit une intention en action (direction -> MoveAction en 2.3)
- [x] TurnManager : action acceptee = tour resolu, publie TurnResolved ; refus = rien ne se passe
- [x] (T) Direction, EventBus, OccupancyMap, MoveAction, IntentResolver, TurnManager

### 2.4 Input, affichage des entites, camera, Bootstrap [termine]
- [x] Input Actions asset - Action Map Gameplay : Move, RangedAttack
- [x] Lecture de l'input (clavier : fleches / ZQSD / WASD / pave num) ; la logique ne connait que des actions abstraites
- [x] EntityView : composant generique d'affichage d'une entite (joueur pour l'instant), deplacement instantane
- [x] Camera qui suit le joueur (cinemachine);
- [x] Bootstrap : cree la grille, le joueur, l'input, le TurnManager, les vues, et les relie
- [x] (V) Le carre se deplace case par case, bloque par les murs, la camera le suit

### 2.5 Review de fin de phase [termine]
- [x] Review globale de la structure, des scripts et des tests
- [x] (T) IntentResolverTests reactives ; asmdef Tests renomme FutharksAdventure.Tests
- [x] EventBus : double abonnement ignore, handler null refuse
- [x] MoveAction : invariant "position de depart" verifie dans CanExecute (exception = bug, pas regle de jeu)
- [x] Gardes null des constructeurs (MoveAction, IntentResolver, TurnManager) ; taille de FloorGrid > 0
- [x] Gardes des scripts Game : Bootstrap, GridView, TileSetConfig, EntityView, InputController
- [x] (T) Tests de gardes complementaires (EventBus, MoveAction, IntentResolver, TurnManager, FloorGrid, OccupancyMap, RoomCarver, Direction)
- [x] Conventions : `is null` en C# pur, `== null` pour UnityEngine.Object ; style NUnit Assert.That
- Reportes : input en Button (palier), conversion GridPosition -> monde (au prochain besoin), ratio de la Game view (Palier 0.5, Pixel Perfect Camera), repasse de proprete (Phase 9)

---

## Phase 3 - Le joueur (S2) [termine]

### 3.1 Stats et ressources [termine]
- [x] Creature : Entity (Core) : PV, PV max, VisionRange, TakeDamage, IsDead (deduit des PV)
- [x] Player : Creature : nourriture, hachettes, TryConsumeFood
- [x] (D) VisionRange porte par Creature : remplace detectionDistance des ennemis
- [x] PlayerConfig (SO) lu par Bootstrap : PV 17, nourriture 150, hachettes 3, VisionRange 6
- [x] Cout du tour : -1 nourriture ; a 0 : -1 PV par tour (le tour qui mange la derniere nourriture ne coute pas de PV)
- [x] Evenements FoodChanged (Current), HealthChanged (Creature, Amount), PlayerDied
- [x] Ordre : EntityMoved -> FoodChanged | HealthChanged -> PlayerDied -> TurnResolved
- [x] Garde : joueur mort -> SubmitMove refuse silencieusement
- [x] (T) Consommation, famine, mort par famine sans ennemi ; TestFactory.CreatePlayer pour les tests
- [x] (D) Techno UI : uGUI (Canvas + TextMeshPro)
- [x] (D) Orchestration du tour : etapes explicites dans TurnManager (action -> cout du tour -> TurnResolved)
- [x] HUD : squelette du HUD final ; PV, nourriture, hachettes rafraichis sur TurnResolved
- [x] (V) PV et nourriture evoluent a l'ecran a chaque tour, famine visible

### 3.2 Combat [termine]
- [x] (D) Ou vit la logique "degats + HealthChanged + PlayerDied" (aujourd'hui privee dans TurnManager) pour qu'AttackAction la reutilise
- [x] Attaque melee : MoveAction vers une case ennemie => AttackAction
- [x] Degats fixes, toujours touche (le test de touche est un ajout de palier)
- [x] ThrowAction + selection automatique de cible (regles GDD 4.5) :
      alignement 4 axes, portee = VisionRange (carre), ligne de visee non bloquee par un mur,
      pas de case adjacente, plus proche, egalite -> cible precedente, sinon moins de PV
      (D) egalite de PV aussi : premier de la liste
- [x] Aucune cible ou stock vide : action refusee, aucun tour, aucune hachette perdue
- [x] (D) Entree du TurnManager : une methode Submit par action ~~ou Submit(intent)~~
- [x] HUD : le compteur de hachettes (deja affiche) diminue au lancer
- [x] (V) Le stock de hachettes diminue a l'ecran, refus ~~visible~~ sans tour consomme
- [x] (T) Un test par regle du tableau 4.5

(L'ancienne 3.3 "Potion et inventaire" est fusionnee dans la Phase 7 - Items.)

---

## Phase 4 - Ennemis [termine]

### 4.1 Decisions [termine]
- [x] (D) Ordre du tour : action du joueur (couts preleves a l'usage) -> cout du tour -> ennemis dans l'ordre de la liste -> TurnResolved
- [x] (D) Deroule sequentiel garde pour le proto : un joueur qui fuit n'est plus adjacent quand le monstre joue (resolution simultanee reportee, voir paliers)
- [x] (D) Les ennemis utilisent les memes GameAction que le joueur (MoveAction, AttackAction, StayAction)
- [x] (D) Deplacement : BFS sur les murs seulement (les autres creatures sont ignorees pour le calcul) ; cases occupees par une autre creature que la cible ecartees avant le tirage ; aucune option : rester sur place (StayAction)
- [x] (D) Liste des ennemis : List<EnemyBrain> dans le TurnManager (chaque cerveau expose Self), passee au constructeur, construite en debut d'etage ; ennemis morts sautes (IsDead), purges en fin de tour ; AddEnemy si besoin (Phase 5)
- [x] (D) Hasard : une seule instance de System.Random injectee (anticipation de la Phase 5)
- [ ] (D) PROVISOIRE, a reconfirmer en 4.3 : joueur mort pendant la phase ennemie => arret de la phase ennemie ; sinon TryExecute false d'une action ennemie = bug (exception), pas de nouvel essai ; un seul PlayerDied

### 4.2 IA des ennemis (Core) - feature/enemy-ai [termine]
- [x] WeightedRandom.TryPick (selection ponderee) : poids int, 0 valide, negatif = exception, liste vide ou total 0 = false
- [x] DistanceMap.Bake (BFS depuis la cible, seuls les murs bloquent) ; GetTileValue ; GetDirectionsValues (None + 4 cardinales, exception depuis la cible ou une case U) ; Pathfinder supprime
- [x] Direction.None (= 0, decalage (0,0)) ; AllCardinals derive de l'enum, sans None
- [x] Entity.LastPosition ecrite par l'OccupancyMap (Place, Move, Stay) ; cap = Position - LastPosition
- [x] StayAction : rester est un choix (toujours acceptee, aucun evenement, efface le cap), creee par ResolveMove(None)
- [x] EnemyBrainSettings (readonly struct) : 7 probabilites [0,100] (StrollForward, StrollEachSide, StrollBackward, StrollStay, ChaseCloser, ChaseStay, ChaseFurther)
- [x] EnemyBrain (pattern Strategy, IEnemyBrain abandonnee) : Decide() -> GameAction ; Chase si le joueur est dans le carre de rayon VisionRange (Chebyshev, murs ignores) ET accessible, sinon Stroll ; cible adjacente => pas de Stay ; un seul tirage pondere ; total 0 => Stay
- [x] ChaseBehaviour : categories closer / stay / further (d-1 / d / d+1), parts exactes sans division
- [x] StrollBehaviour : forward / chaque cote / backward / stay selon le cap ; sans cap : cardinales libres a egalite, Stay a 0 (jamais deux Stay d'affilee, sauf si bloque)
- [x] Guard (Core, internal) : NotNull, InRange
- [x] (T) WeightedRandom, DistanceMap, Direction, OccupancyMap (LastPosition), StayAction, IntentResolver (None),
      EnemyBrainSettings, EnemyBrain (detection, attaque, proportions exactes, cases occupees, cap)
- Reportes : BrainContext (behaviours sans etat, crees une seule fois) ; migration des gardes vers Guard (Phase 9)

### 4.3 Tour des ennemis (Core) - feature/enemy-turn [termine]
- [x] Phase ennemie dans le TurnManager : Decide() puis TryExecute() pour chaque cerveau, dans l'ordre de la liste
- [x] Bootstrap : instance de System.Random, un EnemyBrain par ennemi (EnemyBrainSettings par defaut via MockEnemyConfig)
- [x] (D) Reconfirmer la gestion provisoire de l'echec d'une action ennemie (voir 4.1)
- [x] (T) Les ennemis jouent apres le cout du tour et avant TurnResolved ; aucun ennemi ne joue si l'action du joueur est refusee
- [x] (T) Deux ennemis frappent un joueur mourant dans le meme tour : un seul PlayerDied (condition = passage vivant -> mort)
- [x] (T) Ennemi mort en cours de tour : saute, puis purge de la liste
- [x] (T) Conflit de case : le premier de la liste gagne

### 4.4 Mort des ennemis - feature/enemy-views [termine]
- [x] EnemyDied (porte l'instance d'Enemy) publie par le DamageHandler a la mort d'un ennemi ; ordre : HealthChanged -> retrait de l'OccupancyMap -> EnemyDied ; PlayerDied inchange ; points de score en Phase 8
- [x] EntityView reutilisee pour les ennemis : apparition, deplacement, disparition a la mort (Destroy, TEMPORARY)
- [x] (T) EnemyDied publie une seule fois, jamais pour le joueur ; case deja libre et position conservee a la reception

### 4.5 Donnees des ennemis - feature/enemy-data [termine]
- [x] EnemyConfig (SO, un asset par monstre, ex-MockEnemyConfig) : nom, PV, degats, VisionRange, les 7 probabilites ([Range(0,100)]), prefab de vue ; score et drop ajoutes le moment venu (Phases 7 et 8)
- [x] Enemy.Name (Core) ; DataMappers (Game, statique) : EnemyConfig -> Enemy + EnemyBrainSettings + prefab
- [x] Prefab de base Enemy + un Prefab Variant par type
- [x] 2 types de monstres garantis aux stats distinctes ; 3e type (+)

### 4.6 Projectile - feature/throw-view [termine]
- [x] (D) Projectile quasi instantane, sans blocage de l'input (reactivite avant tout)
- [x] HatchetThrown (Thrower, Target) publie par ThrowAction avant les degats
- [x] ThrowDisplay (abonne a HatchetThrown) instancie un Projectile : positions copiees a la reception, oriente vers la cible, detruit a l'arrivee
- [x] GameGuard (Game) : garde null qui utilise le == de Unity pour les UnityEngine.Object, ?? sinon
- [x] (T) HatchetThrown publie une fois, avant HealthChanged / EnemyDied, jamais sur un refus

### 4.7 Validation [termine]
- [x] (V) Combat jouable a l'ecran, famine fonctionnelle, un monstre peut etre seme

---

## Phase 5 - Generation procedurale [termine]

### 5.1 Decisions [termine]
- [x] (D) Etage de taille fixe 23x23 = 3 x taille max de piece (7) + 2 murs de bordure ; centres fixes (4, 11, 18), taille calculee depuis la config
- [x] (D) Pieces : largeur et hauteur impaires tirees separement et uniformement dans {3, 5, 7}, ou piece 1x1 avec une probabilite parametrable
- [x] (D) Gabarit : 9 centres + 12 couloirs droits en Floor, puis pieces creusees autour des centres (Floor uniquement), puis post-process Empty -> Wall (toute case Empty voisine, 8 directions, d'une case praticable)
- [x] (D) Wall reste dans le Core ; la Rule Tile ne gere que l'aspect des murs (palier 0.5)
- [x] (D) Fusion visuelle : deux pieces de 7 face a face se touchent sans mur ; elles restent deux pieces distinctes pour les calculs ; max 2 pieces par bloc fusionne (+, sinon palier)
- [x] (D) Entree et sortie : pieces differentes, jamais dans un couloir ni sur une porte (case de la piece devant un couloir), distance BFS >= distance min (inclusive, 5 au depart)
- [x] (D) Monstres : densite en % (int) des cases eligibles, division entiere, minimum 1 si densite > 0 et au moins une case eligible ; eligibles = cases de piece (portes et sortie comprises), hors couloirs et croisements 1x1, distance BFS a l'entree >= EntryMinSpawnDistance (inclusive, 3 au depart) ; ensuite deplacement libre sur tout le praticable
- [x] (D) DifficultyTier absolu porte par EnemyConfig, EnemyDto et Enemy (score, tables de loot) ; chaque biome a son pool d'EnemyConfig ; plusieurs monstres par palier autorises ; tirage pondere du palier, puis tirage uniforme parmi les monstres du palier
- [x] (D) Poids par palier : une liste de poids par etage dans BiomeLayersConfig, palier = index + 1 ; au-dela de la derniere liste, la derniere est reutilisee ; le mapper choisit celle de l'etage, le DTO ne porte que la liste courante ; a terme : formule incrementale
- [x] (D) Seed de run tiree au lancement, seed serialisee pour le debug ; un Random par etage, cree depuis la seed d'etage et partage par tout l'etage (generation, IA...) ; derivation sans seeds d'etage consecutives (premier sur l'etage ou Random maitre, choix au codage)
- [x] (D) Le Core ne recoit que des DTO (BaseLayerDto, BiomeLayersDto, PlayerDto, EnemyDto) ; SO et prefabs restent cote Game ; le nom du monstre est extrait du nom de l'asset par le mapper
- [x] (D) Validation des Config : OnValidate passe par le mapper et les gardes des DTO (ConfigValidator), aucune regle dupliquee
- [x] (D) OccupancyMap publie EntityPlaced / EntityMoved / EntityRemoved ; OccupancyView ecoute ces 3 evenements, instancie et pilote les EntityView (devenues passives), prefab retrouve par nom (Dictionary nom -> prefab) ; détruira toutes les vues au changement d'étage ; la vue du joueur est réinstanciée à son placement (caméra rebranchée), au changement d'etage (Phase 6)
- [x] (D) Joueur cree une seule fois par run, place sur l'entree a chaque etage
- [x] (D) Destruction de la vue d'un ennemi mort : ~~EntityView (actuel, TEMPORARY) ou~~ OccupancyView

### 5.2 Generation de la grille (Core) - feature/floor-generation [termine]
- [x] RoomCarver.CarveRoom(grid, RoomData) : Floor uniquement, deterministe (murs et Sides retires), primitive generique
- [x] RoomData (centre + taille, Contains, IsDoor) ; FloorData (grille + pieces)
- [x] FloorGrid : entree/sortie stockees (SetEntryAndExit internal, GetEntryPosition / GetExitPosition),
      SetTileType refuse Entry/Exit et l'ecriture sur ces cases
- [x] BaseLayerDto (gardes : tailles impaires, min <= max, au moins 2 pieces restantes, essais >= 1)
- [x] GridGenerator.GenerateFloor : ComputeData, SetBaseLayer, PickRoomSizes, CarveRooms, SetWalls, TryPickEntryAndExitTiles
      - croisement 1x1 = pas une piece (chances + max par etage)
      - entree/sortie : parcours melange (Fisher-Yates, SystemTypeExtensions.Shuffle), sans boucle de reessai, distance BFS >= minimum
      - aucune paire possible => l'etage complet est regenere, jusqu'a MaxGenerationAttempts, puis exception
- [x] FloorSeed.Derive(runSeed, floorNumber)
- [x] (T) RoomCarver, RoomData, FloorGrid, BaseLayerDto, FloorData
- [x] (T) Etapes du generateur une par une (GridGeneratorStepsTests)
- [x] (T) 1000 seeds (GridGeneratorTests) : taille, gabarit, tailles de pieces, croisements, murs (aucun Wall isole, aucun Empty contre une case praticable), une seule entree et une seule sortie dans deux pieces differentes, hors portes, sortie atteignable a distance >= minimum, meme seed = meme etage
- [x] (T) Seeds d'etage deterministes, differentes et non consecutives

### 5.3 Config de la grille (Game) [termine]
- [x] BaseLayerConfig (SO) + mapper -> BaseLayerDto
- [x] Bootstrap : GridGenerator remplace BuildTestFloor, seed de run tiree au lancement
- [x] (V) Un etage genere s'affiche, different a chaque seed, identique a seed egale

### 5.4 Generation des entites (Core) - feature/entity-generator [termine]
- [x] Enemy.DifficultyTier ; EnemyDto ; PlayerDto ; BiomeLayersDto (copie defensive, IReadOnlyList, gardes des paliers)
- [x] Refacto : OccupancyMap publie EntityPlaced(Entity, GridPosition), EntityMoved(Entity, From, To), EntityRemoved(Entity)
- [x] EntityGenerator (une instance par etage) : CreatePlayer, PlacePlayer, CreateAndPlaceEnemies(Player) -> IReadOnlyList<EnemyBrain>
      - cases eligibles via les RoomData de FloorData et une DistanceMap depuis l'entree
      - positions melangees une fois, sans boucle de reessai ; manque de positions = bug (exception)
      - le joueur-cible est passe en parametre, pas stocke (cible non figee a terme)
- [x] (T) DTO : gardes de PlayerDto, EnemyDto, BiomeLayersDto
- [x] (T) Joueur cree sans etre place, place sur l'entree, EntityPlaced publie, stats conservees d'un etage a l'autre
- [x] (T) Nombre d'ennemis = densite x cases eligibles (petit etage fixe + 100 seeds) ; positions eligibles, libres et distinctes ; paliers tires selon les poids (poids 0 jamais tire), tirage uniforme dans un palier ; un cerveau et un EntityPlaced par ennemi
- [x] (T) Toutes les entites placees par le generateur sont sur une case praticable (1000 seeds) ; meme seed = memes ennemis

### 5.5 Donnees de biome (Game) - fusionne dans feature/entity-generator [termine]
- [x] EnemyConfig : DifficultyTier ; nom extrait du nom de l'asset (apres le dernier "_")
- [x] BiomeLayersConfig (SO) : EnemyPool, densite, distance min a l'entree, une liste de poids par etage (palier = index + 1)
- [x] Mappers : BiomeLayersConfig + numero d'etage -> BiomeLayersDto + Dictionary nom -> prefab (noms en double refuses) ; PlayerConfig -> PlayerDto ; prefab obligatoire
- [x] ConfigValidator : OnValidate de tous les Config via les mappers (erreur cliquable dans la console)
- [x] (D) Palier = index + 1 dans la liste de poids ; offset de palier par biome (biome 2, hors scope)

### 5.6 Vues des entites et Bootstrap (Game) - feature/occupancy-view [termine]
- [x] OccupancyView : ecoute EntityPlaced / EntityMoved / EntityRemoved, instancie (prefab par nom) et pilote les EntityView (joueur compris)
- [x] EntityView passive : plus d'abonnement au bus
- [x] Bootstrap : nouvel ordre de construction (EntityGenerator, joueur cree si absent), mock enemy supprime
- [x] (V) Un etage genere complet se joue : joueur sur l'entree, monstres repartis, combat fonctionnel

---

## Phase 6 - RunManager et etages successifs [termine]

### 6.1 Decisions [termine]
- [x] (D) Bootstrap = demarrage seulement : Init des GameObjects de la scene dans le bon ordre, puis passe la main a la State Machine (pas de passage tout-prefab) ; en Phase 6, en attendant la State Machine, le Bootstrap lance directement la run (TEMPORARY)
- [x] (D) La run appartient a l'etat Run : RunState.Enter() la cree via une fabrique fournie par le Bootstrap, RunState.Exit() l'abandonne => durée de vie du RunManager = une run (on recree plutot que de nettoyer)
- [x] (D) RunManager cote Game, classe C# simple (pas de MonoBehaviour) : coordinateur qui delegue et parle directement aux vues, a la camera, a l'input et aux mappers ; construction de l'etage dans une methode privee BuildFloor() (extraction en classe du Core reportee au palier 0.5, avec l'etage de boss)
- [x] (D) Pas de retour aux etages precedents ; chaque etage est entierement recree (references perdues, GC)
- [x] (D) Durees de vie :
      - App : State Machine, InputMap, InputController, Canvas/HUD, GridView, camera
      - Run : RunManager, EventBus, Player, seed de run, compteur d'etage
      - Init du HUD et de ThrowDisplay une fois dans StartRun, Init de l'OccupancyView rappele a chaque etage, meme procedure qu'au premier (gardes -> desabonnement de l'ancien bus -> assignations -> abonnement) ; l'OccupancyView nettoie ses vues dans son Init
      - Etage : Random, seed d'etage, FloorData/FloorGrid, OccupancyMap, DamageHandler, TargetSelector, IntentResolver, EntityGenerator, cerveaux, TurnManager
- [x] (D) Un EventBus par run ; seuls les objets de duree de vie >= run s'y abonnent (aucune classe d'etage ne s'abonne) ; tout le monde peut publier
- [x] (D) Init des vues : desabonnement de l'ancien bus (_eventBus?.Unsubscribe) avant de prendre le nouveau
- [x] (D) InputController : TurnManager retire du ctor, SetTurnManagerRef appele a chaque etage ; Input Map Gameplay active seulement dans l'etat Run (Phase 7)
- [x] (D) Fin de tour : le RunManager ecoute TurnResolved, un seul point de decision : joueur mort ? -> fin de run ; sinon joueur sur la sortie ? -> etage suivant ; sinon on continue (la phase ennemie s'arrete deja a la mort, option A)
- [x] (D) Pas de blocage d'input pendant la transition (tout est synchrone) ; blocage avec les animations au palier 0.5
- [x] (D) Fin de run signalee au RunState par un callback / event C# du RunManager (pas par le bus de run)
- [x] (D) Pas d'etat dans le RunManager (pas de victoire au palier 0) ; etages infinis, boss reporte au palier 0.5
- [x] (D) Changement d'etage : reset de l'OccupancyView via Init, GridView.Render, camera rebranchee sur la nouvelle vue du joueur, SetTurnManagerRef ; projectiles en vol laisses tels quels

### 6.2 Preparation au changement d'etage (Game) - refactor/floor-lifetime [termine]
- [x] InputController : SetTurnManagerRef, plus de TurnManager au ctor
- [x] OccupancyView, PlayerStatsDisplay, ThrowDisplay : Init rappelable (desabonnement de l'ancien bus)
- [x] OccupancyView : destruction de toutes les vues (fin d'etage)
- [x] (V) Le jeu tourne comme avant (aucune regression)

### 6.3 RunManager (Game) - feature/run-manager [termine]
- [x] RunManager : debut de run (bus, joueur, seed de run, Init des vues de run), BuildFloor(), ecoute de TurnResolved, changement d'etage, events C# pour prevenir le Bootstrap des changements d'etage et de la fin de run
- [x] Bootstrap : allege, lance la run en TEMPORARY (remplace par le RunState en Phase 7)
- [x] (V) Marcher sur la sortie genere l'etage suivant, stats du joueur conservees, camera et input suivent
- [x] (V) Mort : plus aucun input accepte, la fin de run est signalee (log en attendant la Phase 7)
- [x] (+) Panneau de debug : seed de run, seed d'etage, numero d'etage

---

## Phase 7 - State Machine, mort et score [termine]

### 7.1 Decisions [termine]
- [x] (D) State Machine generique en C# pur (Core), testee : StateMachine<TState, TTrigger> + interface IState (OnEnter / OnExit) ; etats = classes cote Game
- [x] (D) Table de transitions (etat courant + trigger -> etat cible), configuree au boot par le Bootstrap avec une syntaxe fluide (In / On / Goto / Execute) ; le Bootstrap ne fait que brancher, puis Start(Menu), puis plus rien
- [x] (D) Les etats ne se connaissent pas : ils recoivent seulement Fire (Action<GameTrigger>) ; triggers nommes d'apres ce qui s'est passe (NewRun, PlayerDied, BackToMenu ; plus tard Pause, Resume, Abandon)
- [x] (D) Actions de transition (anticipation validee pour le menu pause) : OnEnter / OnExit = ce qui est vrai quelle que soit la fleche ; ce qui depend du chemin est attache a la fleche (Menu -NewRun-> Run : creer la run)
- [x] (D) Ordre d'execution d'un Fire : OnExit de l'etat quitte -> action de transition -> OnEnter de l'etat cible
- [x] (D) Transition inconnue = exception ; Fire appele pendant une transition (OnExit, action, OnEnter) = exception
- [x] (D) Etats : Menu, Run, Death ; RunState cree la run via une fabrique (Func<RunManager>) fournie par le Bootstrap, sans garder le RunManager ; transition a la mort immediate (synchrone)
- [x] (D) Quitter n'est pas un trigger : Action injectee dans le MenuState (Application.Quit + arret du Play mode dans l'editeur, #if UNITY_EDITOR)
- [x] (D) RunResultHolder (duree App) : enveloppe creee au boot et injectee dans le RunManager, qui y ecrit le RunResultDto (Score, FloorReached, Seed) a la mort ; lu par le DeathState dans OnEnter ; un abandon (futur) n'ecrit rien
- [x] (D) Une seule scene, panneaux UI affiches / masques par les etats ; menu = panneau opaque ; ecran de mort = pop-up centrale par-dessus le dernier etage fige (les vues ne sont pas detruites, l'Init de l'OccupancyView fait le menage a la run suivante)
- [x] (D) Input : Gameplay active dans Run.OnEnter, desactive dans Run.OnExit ; menus a la souris via l'EventSystem (pas de map UI, clavier hors scope)
- [x] (D) Nouvelle seed a chaque run, tiree par le RunManager ; debug du Bootstrap : seed forcee != 0 => meme seed a chaque run ; etage de depart != 0 => depart force a cet etage
- [x] (D) Score : ScoreValue propre a chaque ennemi (EnemyConfig -> EnemyDto -> Enemy) ; points par etage passe propres au biome (BiomeLayersConfig) ; l'etage de la mort ne rapporte rien
- [x] (D) Classes : RunManager (coordinateur, n'additionne rien) + ScoreKeeper (Core, duree run, abonne au bus a EnemyDied et FloorCompleted, publie ScoreChanged) + ScoreDisplay (Game, ecoute ScoreChanged) ; StatsTracker plus tard, separe (SRP)
- [x] (D) FloorCompleted publie sur le bus par le RunManager quand le joueur atteint la sortie ; points d'etage transmis au ScoreKeeper par le RunManager a chaque BuildFloor (SetFloorCompletionPointsValue)

### 7.2 State Machine (Core) - feature/state-machine [termine]
- [x] IState (OnEnter / OnExit)
- [x] StateMachine<TState, TTrigger> : configuration fluide (In / On / Goto / Execute), Start, Fire, Current
- [x] (T) Start appelle OnEnter de l'etat initial
- [x] (T) Transition valide : ordre OnExit -> action -> OnEnter, Current mis a jour
- [x] (T) Transition sans action
- [x] (T) Trigger inconnu pour l'etat courant => exception
- [x] (T) Fire pendant OnExit / action / OnEnter => exception

### 7.3 Score (Core) - feature/score [termine]
- [x] ScoreValue : EnemyConfig -> EnemyDto -> Enemy (gardes et OnValidate comme le reste)
- [x] Points d'etage : BiomeLayersConfig -> DTO
- [x] Evenements FloorCompleted et ScoreChanged
- [x] ScoreKeeper : abonne a EnemyDied et FloorCompleted, publie ScoreChanged
- [x] ScoreDisplay dans le HUD : Init (bus de run, valeur initiale), reagit a ScoreChanged
- [x] RunManager : publie FloorCompleted, cree le ScoreKeeper et Init le ScoreDisplay dans StartRun
- [x] (T) Score : kills, etages passes, etage de la mort non compte, ScoreChanged publie
- [x] (V) Le score monte en tuant un monstre et en prenant la sortie

### 7.4 Etats et UI (Game) - feature/game-states [termine]
- [x] RunResultDto (readonly struct : Score, FloorReached, Seed) + RunResultHolder (Core)
- [x] GameTrigger (Game) : NewRun, PlayerDied, BackToMenu
- [x] Panneaux (MonoBehaviour) : MenuPanel et DeathPanel (Show / Hide, events C# des boutons), HudPanel (Show / Hide)
- [x] MenuState : panneau opaque, boutons Nouvelle run (Fire NewRun) et Quitter (Action injectee)
- [x] RunState : fabrique de run fournie au boot, CreateRun attache a la fleche NewRun, abonnement a RunEnded => Fire PlayerDied, HUD et input Gameplay on / off
- [x] DeathState : pop-up centrale, resultat lu dans le RunResultHolder, bouton Retour au menu (Fire BackToMenu)
- [x] RunManager : ecrit le RunResultDto dans le holder a la mort, tire la seed de run a chaque StartRun ; ChangingFloor supprime
- [x] Bootstrap : creation des etats, table de transitions, Start(Menu) ; suppression du lancement TEMPORARY de la Phase 6 et du panneau de debug
- [x] (V) Menu -> Run -> mort -> pop-up -> Menu -> nouvelle run : tout est remis a zero (stats, score, etage, seed)
- [x] (V) Plusieurs runs enchainees sans relancer le jeu
- [x] (V) Quitter fonctionne dans l'editeur

---

## Phase 8 - Build test, debug et equilibrage [termine]

- [x] Build PC teste (pas seulement l'editeur)
- [x] Debug des bloquants
- [x] Equilibrage approximatif via les SO (sans items : nourriture et hachettes de depart, PV, VisionRange, densites, stats des monstres)
- [x] (V) Criteres du GDD 10.4 valides, hors leaderboard, boss et items

---

## Phase 9 - Petit polish et première release -> PROTO (fin du palier 0)

- [ ] Repasse de proprete : TEMPORARY, gardes, using, documentation du code, accents dans la roadmap, repasse du GDD, ReadMe
- [ ] Merge dev → main et Release GitHub

---

## Palier 0.5 - Descoped features

Etape 1 : evaluer le temps restant, puis classer et implanter les priorites suivantes.

Priorites (a classer) :
- Boss : etage de boss (une grande piece, le boss garde la sortie), boss = gros monstre, victoire ; extraction de la construction d'etage (BuildFloor) en classe du Core
- Sprites : pack d'assets, tuiles, joueur, monstres, sortie, loot, icones HUD ; Pixels Per Unit ; Pixel Perfect Camera
- Animations : deplacement / attaque, blocage de l'input pendant les animations, projectile synchronise avec la mise en scene, HUD verifie avec les animations
- Items de base : nourriture et hachettes au sol pour recharger les stocks, potion de vie au sol en usage direct (ramassage = consommation) (contenu de l'ancienne Phase 8 Items, version sans inventaire)
- Autres items : inventaire en file de 3 emplacements, drops de monstres...
- Retours visuels : degats, mort, ramassage, textes contextuels
- Bruitages : pas, coup porte, coup recu, ramassage, mort, musique
- Brouillard : etats par case, zone carree de rayon VisionRange

Hors priorites (palier 0.5 jusqu'a nouvel ordre) :
- Leaderboard local JSON, top 10
- Menu pause : etat Pause ; Run -Pause-> Pause et Pause -Resume-> Run sans action sur la run ; Pause -Abandon-> Menu = annulation (aucun resultat ecrit, pas de passage par le DeathState) ; nettoyage de la run a concevoir a ce moment-la
- Attaque a distance des monstres
- Mapper : les paliers a poids 0 ne sont pas transmis au BiomeLayersDto

---

## Paliers apres le proto (GDD 10.3)

- Palier 1 : arme, armure, item nourriture -> PV, quelques runes, ceinture (+)
- Palier 2 : monnaie, marchands
- Palier 3 : lootables de score
- Palier 4 : grandes potions, plus de sorts
- Palier 5 : familiers
- Palier a definir : test de touche (Dex), support manette, refacto des inputs directionnels en actions Button plutot que Value, tester alternative = Resolution simultanee du tour : decisions de toutes les creatures -> TurnResolved -> application des changements -> mise en scene (le joueur qui fuit un monstre adjacent prend un coup en passant), Identifiant unique sur Entity

## Hors scope pour le moment

Monnaie, marchands, equipement, bijoux, runes, grandes potions, item de transformation, familiers, artefacts, autres biomes (!=> MaJ points d'etage dans ScoreKeeper!), Odin, tactile, manette, mecaniques de biome, test de touche.
Hors scope definitif : interface de seed (saisie, affichage, partage).