using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using NUnit.Framework;
using FutharksAdventure.Core;

namespace FutharksAdventure.Tests
{
    internal static class TestFloors
    {
        // Grille 5x5 : piece de sol 3x3 de (1,1) a (3,3), vide (Empty) autour
        public static FloorGrid CreateRoom3x3()
        {
            var grid = new FloorGrid(5, 5);
            RoomCarver.CarveRoom(grid, new RoomData(new GridPosition(2, 2), 3, 3));
            return grid;
        }

        // Grille 9x9 : piece de sol 7x7 de (1,1) a (7,7), centre (4,4), vide (Empty) autour
        public static FloorGrid CreateRoom7x7()
        {
            var grid = new FloorGrid(9, 9);
            RoomCarver.CarveRoom(grid, new RoomData(new GridPosition(4, 4), 7, 7));
            return grid;
        }

        // Grille 5x3 : couloir praticable de (1,1) a (3,1).
        // Tout le reste est Empty, donc non praticable.
        public static FloorGrid CreateCorridor3x1()
        {
            var grid = new FloorGrid(5, 3);
            for (int x = 1; x <= 3; x++)
                grid.SetTileType(new GridPosition(x, 1), TileType.Floor);
            return grid;
        }

        // Piece 7x7 coupee par un mur vertical en x = 4, de y = 1 a y = 6.
        // Seul passage entre les deux moities : la case (4,7), en haut.
        //
        //  y=7  . . . o . . .     o = passage
        //  y=6  . . . # . . .     # = mur
        //  ...  . . . # . . .
        //  y=1  . . . # . . .
        //       1 2 3 4 5 6 7  (x)
        public static FloorGrid CreateRoom7x7SplitByWall()
        {
            var grid = CreateRoom7x7();
            for (int y = 1; y <= 6; y++)
                grid.SetTileType(new GridPosition(4, y), TileType.Wall);
            return grid;
        }

        // Grille 9x5 : deux pieces 3x3 sans passage, separées par une colonne vide (Empty) en x = 4.
        // Piece A : sol de (1,1) a (3,3). Piece B : sol de (5,1) a (7,3).
        public static FloorGrid CreateTwoUnconnectedRooms()
        {
            var grid = new FloorGrid(9, 5);
            RoomCarver.CarveRoom(grid, new RoomData(new GridPosition(2, 2), 3, 3));
            RoomCarver.CarveRoom(grid, new RoomData(new GridPosition(6, 2), 3, 3));
            return grid;
        }

        // Grille 16x9 : deux pieces 3x3 reliees par un couloir en y = 4.
        // Piece A centree en (4,4) : x de 3 a 5. Piece B centree en (11,4) : x de 10 a 12.
        // Portes : milieux des cotes. Cases eligibles (hors portes) : centre + 4 coins de chaque piece.
        // Distance BFS entre une case eligible de A et une de B : de 7 a 11.
        public static FloorGrid CreateTwoRoomsWithCorridor(out List<RoomData> rooms)
        {
            var grid = new FloorGrid(16, 9);
            rooms = new List<RoomData>
            {
                new RoomData(new GridPosition(4, 4), 3, 3),
                new RoomData(new GridPosition(11, 4), 3, 3)
            };
            foreach (RoomData room in rooms)
                RoomCarver.CarveRoom(grid, room);
            for (int x = 4; x <= 11; x++)
                grid.SetTileType(new GridPosition(x, 4), TileType.Floor);
            return grid;
        }

        /// <summary>
        /// Même grille que CreateTwoRoomsWithCorridor, sous forme d'étage complet (FloorData)
        /// avec entrée en (3,3) (coin bas-gauche de A) et sortie en (12,5) (coin haut-droit de B).
        /// 18 cases de pièce praticables (couloir exclu). Distances BFS depuis l'entrée :
        ///   pièce A : 0 (entrée), 1, 1, 2, 2, 2, 3, 3, 4 (coin (5,5)).
        ///   pièce B : 8 (porte (10,4)), 9, 9, 9, 10, 10, 10, 11, 11 (sortie comprise).
        /// </summary>
        public static FloorData CreateTwoRoomsFloorData()
        {
            var grid = CreateTwoRoomsWithCorridor(out List<RoomData> rooms);
            grid.SetEntryAndExit(new GridPosition(3, 3), new GridPosition(12, 5));
            return new FloorData(grid, rooms);
        }

        // Grille 6x6 en T : seules 5 cases sont praticables, tout le reste est Empty.
        // La grille déborde d'une case autour du T pour que tous les voisins restent dans la grille.
        // Deux ennemis en W et E n'ont qu'une seule case qui les rapproche : C.
        //
        //  y=5  . . . . . .
        //  y=4  . . W C E .     W = (2,4), C = (3,4), E = (4,4)
        //  y=3  . . . P . .     P = joueur au depart (3,3)
        //  y=2  . . . o . .     o = case de repli du joueur (3,2)
        //  y=1  . . . . . .
        //  y=0  . . . . . .
        //       0 1 2 3 4 5  (x)
        public static FloorGrid CreateTJunction()
        {
            var grid = new FloorGrid(6, 6);
            grid.SetTileType(new GridPosition(3, 2), TileType.Floor);
            grid.SetTileType(new GridPosition(3, 3), TileType.Floor);
            grid.SetTileType(new GridPosition(2, 4), TileType.Floor);
            grid.SetTileType(new GridPosition(3, 4), TileType.Floor);
            grid.SetTileType(new GridPosition(4, 4), TileType.Floor);
            return grid;
        }
    }

    /// <summary>
    /// Fabrique d'objets pour les tests : si un constructeur change,
    /// on ne corrige qu'ici.
    /// </summary>
    internal static class TestFactory
    {
        public const string DEFAULT_ENEMY_NAME = "TestEnemy";
        public const int DEFAULT_ENEMY_SCORE_VALUE = 10;
        public const int DEFAULT_FLOOR_COMPLETION_POINTS = 50;

        public static Player CreatePlayer(
            int maxHealth = 10,
            int food = 10,
            int hatchets = 3,
            int visionRange = 6,
            int atkDmg = 4)
        {
            return new Player(maxHealth, food, hatchets, visionRange, atkDmg);
        }

        public static Enemy CreateEnemy(
            int maxHealth = 10,
            int visionRange = 6,
            int atkDmg = 3,
            string name = DEFAULT_ENEMY_NAME,
            int difficultyTier = 1,
            int scoreValue = DEFAULT_ENEMY_SCORE_VALUE)
        {
            return new Enemy(name, difficultyTier, maxHealth, visionRange, atkDmg, scoreValue);
        }

        public static PlayerDto CreatePlayerDto(
            int maxHealth = 17,
            int food = 150,
            int hatchets = 3,
            int visionRange = 6,
            int atkDmg = 4)
        {
            return new PlayerDto(maxHealth, food, hatchets, visionRange, atkDmg);
        }

        /// <summary>Sans réglages de cerveau fournis : CreateBrainSettings() (tout à 0).</summary>
        public static EnemyDto CreateEnemyDto(
            string name = DEFAULT_ENEMY_NAME,
            int difficultyTier = 1,
            int maxHealth = 10,
            int visionRange = 6,
            int atkDmg = 3,
            EnemyBrainSettings? brainSettings = null,
            int scoreValue = DEFAULT_ENEMY_SCORE_VALUE)
        {
            return new EnemyDto(name, difficultyTier, maxHealth, visionRange, atkDmg,
                scoreValue, brainSettings ?? CreateBrainSettings());
        }

        /// <summary>
        /// Biome par défaut : densité 10 %, distance min à l'entrée 3,
        /// un seul ennemi (CreateEnemyDto(), palier 1), poids [(1, 100)],
        /// DEFAULT_FLOOR_COMPLETION_POINTS points par étage passé.
        /// </summary>
        public static BiomeLayersDto CreateBiomeLayersDto(
            int enemyDensity = 10,
            int entryMinSpawnDistance = 3,
            List<EnemyDto> enemyPool = null,
            List<(int difficultyTier, int weight)> tiersWeight = null,
            int floorCompletionPoints = DEFAULT_FLOOR_COMPLETION_POINTS)
        {
            return new BiomeLayersDto(
                enemyDensity,
                entryMinSpawnDistance,
                floorCompletionPoints,
                enemyPool ?? new List<EnemyDto> { CreateEnemyDto() },
                tiersWeight ?? new List<(int difficultyTier, int weight)> { (1, 100) });
        }

        /// <summary>
        /// ScoreKeeper branché sur le bus, points d'étage déjà fixés
        /// (comme le fait le RunManager à chaque étage).
        /// </summary>
        public static ScoreKeeper CreateScoreKeeper(
            EventBus bus,
            int floorCompletionPoints = DEFAULT_FLOOR_COMPLETION_POINTS)
        {
            var scoreKeeper = new ScoreKeeper(bus);
            scoreKeeper.SetFloorCompletionPointsValue(floorCompletionPoints);
            return scoreKeeper;
        }

        /// <summary>
        /// Réglages de génération du proto par défaut : pièces de 3 à 7, 3x3 pièces,
        /// distance entrée-sortie >= 5, aucun croisement 1x1 (chances 0, max 2),
        /// 10 essais de génération.
        /// </summary>
        public static BaseLayerDto CreateBaseLayerDto(
            int minRoomSize = 3,
            int maxRoomSize = 7,
            int nbRoomsInLength = 3,
            int distanceMinEntryExit = 5,
            int chancesOf1x1 = 0,
            int maxNb1x1 = 2,
            int maxGenerationAttempts = 10)
        {
            return new BaseLayerDto(minRoomSize, maxRoomSize, nbRoomsInLength, distanceMinEntryExit,
                chancesOf1x1, maxNb1x1, maxGenerationAttempts);
        }

        /// <summary>
        /// Toutes les probabilités valent 0 par défaut :
        /// chaque test n'active que ce qu'il veut observer.
        /// </summary>
        public static EnemyBrainSettings CreateBrainSettings(
            int strollForward = 0,
            int strollEachSide = 0,
            int strollBackward = 0,
            int strollStay = 0,
            int chaseCloser = 0,
            int chaseStay = 0,
            int chaseFurther = 0)
        {
            return new EnemyBrainSettings(
                strollForward, strollEachSide, strollBackward, strollStay,
                chaseCloser, chaseStay, chaseFurther);
        }
    }

    /// <summary>
    /// Petit monde de test deja assemble : grille, carte des occupants, bus,
    /// gestion des degats, selection de cible, resolver, joueur place.
    /// Le TurnManager est construit au premier acces, avec les ennemis actifs
    /// places jusque-la (meme ordre que dans le jeu : ennemis d'abord, TurnManager ensuite).
    /// Si l'assemblage change (nouvelle dependance), on ne corrige qu'ici.
    /// </summary>
    internal class TestWorld
    {
        public FloorGrid Grid { get; }
        /// <summary>Étage complet (pièces, entrée, sortie) : seulement via CreateForFloor.</summary>
        public FloorData FloorData { get; private set; }
        public OccupancyMap Occupancy { get; }
        public EventBus Bus { get; }
        public DamageHandler DamageHandler { get; }
        public TargetSelector TargetSelector { get; }
        public IntentResolver Resolver { get; }
        public Player Player { get; }

        /// <summary>L'unique instance de hasard partagee par tous les cerveaux du monde.</summary>
        public Random Random { get; }

        private readonly List<EnemyBrain> _enemyBrains = new List<EnemyBrain>();
        private TurnManager _turnManager;

        /// <summary>
        /// Construit au premier acces : placer les ennemis actifs AVANT de l'utiliser.
        /// </summary>
        public TurnManager TurnManager =>
            _turnManager ??= new TurnManager(Player, Resolver, Bus, DamageHandler, _enemyBrains);

        private TestWorld(FloorGrid grid, Player player, Random random)
        {
            Grid = grid;
            Player = player;
            Random = random;
            Bus = new EventBus();
            Occupancy = new OccupancyMap(Bus);
            DamageHandler = new DamageHandler(Bus, Occupancy);
            TargetSelector = new TargetSelector(Grid, Occupancy);
            Resolver = new IntentResolver(Grid, Occupancy, Bus, DamageHandler, TargetSelector);
        }

        /// <summary>
        /// Cree le monde et place le joueur. Sans joueur fourni,
        /// utilise TestFactory.CreatePlayer() avec ses valeurs par defaut.
        /// Sans hasard fourni, utilise FakeRandom(0) (premiere option de poids non nul).
        /// </summary>
        public static TestWorld Create(FloorGrid grid, GridPosition playerPosition, Player player = null, Random random = null)
        {
            var world = new TestWorld(grid, player ?? TestFactory.CreatePlayer(), random ?? new FakeRandom(0));
            world.Occupancy.Place(world.Player, playerPosition);
            return world;
        }

        /// <summary>
        /// Monde construit sur un étage complet, joueur créé mais PAS placé
        /// (c'est le rôle de EntityGenerator.PlacePlayer).
        /// Sans hasard fourni : new Random(0). Pour reproduire le jeu, passer le même Random
        /// que celui qui a servi à générer l'étage.
        /// </summary>
        public static TestWorld CreateForFloor(FloorData floorData, Random random = null, Player player = null)
        {
            var world = new TestWorld(floorData.FloorGrid, player ?? TestFactory.CreatePlayer(), random ?? new Random(0));
            world.FloorData = floorData;
            return world;
        }

        /// <summary>Générateur d'entités branché sur l'étage et les instances de ce monde.</summary>
        public EntityGenerator CreateEntityGenerator(BiomeLayersDto biomeLayersDto)
        {
            return new EntityGenerator(FloorData, Occupancy, Resolver, Random, biomeLayersDto);
        }

        /// <summary>
        /// Ennemi INERTE : place sur la carte, sans cerveau, il ne joue jamais.
        /// Sert de cible ou d'obstacle. Sans cap : LastPosition == Position.
        /// </summary>
        public Enemy PlaceEnemy(GridPosition position, int maxHealth = 10, int atkDmg = 3, int visionRange = 6,
            int scoreValue = TestFactory.DEFAULT_ENEMY_SCORE_VALUE)
        {
            var enemy = TestFactory.CreateEnemy(maxHealth: maxHealth, visionRange: visionRange, atkDmg: atkDmg, scoreValue: scoreValue);
            Occupancy.Place(enemy, position);
            return enemy;
        }

        /// <summary>
        /// Ennemi ACTIF : place sur la carte, avec un cerveau ajoute a la liste du TurnManager.
        /// L'ordre des appels = l'ordre de jeu. Interdit apres le premier acces au TurnManager.
        /// </summary>
        public Enemy PlaceActiveEnemy(GridPosition position, EnemyBrainSettings settings,
            int maxHealth = 10, int atkDmg = 3, int visionRange = 6)
        {
            if (_turnManager != null)
                throw new InvalidOperationException(
                    "TestWorld : placer les ennemis actifs AVANT le premier acces au TurnManager");

            var enemy = PlaceEnemy(position, maxHealth, atkDmg, visionRange);
            _enemyBrains.Add(CreateBrain(enemy, settings, Random));
            return enemy;
        }

        /// <summary>
        /// Place un ennemi inerte sur "from" puis le déplace sur "to" :
        /// LastPosition = from, son cap est donc to - from.
        /// </summary>
        public Enemy PlaceEnemyWithHeading(GridPosition from, GridPosition to, int visionRange = 6)
        {
            var enemy = PlaceEnemy(from, visionRange: visionRange);
            Occupancy.Move(enemy, to);
            return enemy;
        }

        /// <summary>Cree le cerveau d'un ennemi, cible = le joueur du monde.</summary>
        public EnemyBrain CreateBrain(Enemy enemy, EnemyBrainSettings settings, Random random)
        {
            return new EnemyBrain(enemy, Player, Grid, Occupancy, Resolver, random, settings);
        }
    }

    /// <summary>
    /// Enregistre tous les événements de type T publiés sur un bus, dans l'ordre de réception.
    /// À créer APRÈS la mise en place du test pour ne garder que les événements de l'action testée.
    /// </summary>
    internal class EventRecorder<T> where T : struct
    {
        private readonly List<T> _received = new List<T>();

        public IReadOnlyList<T> Received => _received;
        public int Count => _received.Count;

        public EventRecorder(EventBus bus)
        {
            bus.Subscribe<T>(Record);
        }

        private void Record(T evt) => _received.Add(evt);
    }

    /// <summary>
    /// Exécute du code avec une limite de temps, sur un autre thread :
    /// si le code ne rend pas la main, le test échoue au lieu de bloquer Unity.
    /// Les exceptions levées par le code sont relancées telles quelles (Assert.Throws fonctionne).
    /// Si un test échoue par dépassement de temps, le thread continue de tourner :
    /// redémarrer Unity (ou recompiler) pour l'arrêter.
    /// </summary>
    internal static class TestTimeout
    {
        public const int DEFAULT_MILLISECONDS = 2000;

        public static T Run<T>(Func<T> func, int milliseconds = DEFAULT_MILLISECONDS)
        {
            Task<T> task = Task.Run(func);
            try
            {
                if (!task.Wait(milliseconds))
                    Assert.Fail($"Le code n'a pas rendu la main apres {milliseconds} ms");
            }
            catch (AggregateException e)
            {
                ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            }
            return task.Result;
        }

        public static void Run(Action action, int milliseconds = DEFAULT_MILLISECONDS)
        {
            Run(() => { action(); return true; }, milliseconds);
        }
    }

    /// <summary>
    /// Faux générateur aléatoire : Next(maxValue) renvoie toujours la valeur choisie.
    /// Les autres méthodes lèvent une exception pour imposer le contrat Next(maxValue).
    /// </summary>
    internal class FakeRandom : Random
    {
        private readonly int _value;

        /// <summary>Dernier maxValue reçu (-1 si Next n'a jamais été appelé).</summary>
        public int LastMaxValue { get; private set; } = -1;

        public FakeRandom(int value)
        {
            _value = value;
        }

        public override int Next(int maxValue)
        {
            LastMaxValue = maxValue;
            if (_value < 0 || _value >= maxValue)
                throw new InvalidOperationException(
                    $"FakeRandom mal configure : {_value} hors de [0, {maxValue}[");
            return _value;
        }

        public override int Next() =>
            throw new NotSupportedException("Utiliser Next(maxValue)");

        public override int Next(int minValue, int maxValue) =>
            throw new NotSupportedException("Utiliser Next(maxValue)");

        public override double NextDouble() =>
            throw new NotSupportedException("Utiliser Next(maxValue)");
    }


    // ============================================================
    // --- State Machine (Phase 7.2) ---
    // ============================================================

    /// <summary>Triggers de test : noms neutres, sans lien avec ceux du jeu.</summary>
    internal enum TestTrigger
    {
        Go,
        Back,
        Other
    }

    /// <summary>
    /// Faux état : écrit "Nom.Enter" / "Nom.Exit" dans un journal partagé
    /// (pour vérifier l'ordre des appels), puis exécute son hook s'il en a un
    /// (pour observer la machine PENDANT une transition, ou y tenter un Fire).
    /// </summary>
    internal class FakeState : IState
    {
        private readonly List<string> _log;

        public string Name { get; }
        public Action OnEnterHook { get; set; }
        public Action OnExitHook { get; set; }

        public FakeState(string name, List<string> log)
        {
            Name = name;
            _log = log;
        }

        public void OnEnter()
        {
            _log.Add($"{Name}.Enter");
            OnEnterHook?.Invoke();
        }

        public void OnExit()
        {
            _log.Add($"{Name}.Exit");
            OnExitHook?.Invoke();
        }

        public override string ToString() => Name;
    }

    /// <summary>
    /// Machine de test déjà assemblée : trois faux états A, B, C partageant un même journal,
    /// et une machine vide (aucune flèche : chaque test déclare celles dont il a besoin).
    /// Si la construction de la machine change, on ne corrige qu'ici.
    /// </summary>
    internal class StateMachineWorld
    {
        public const string ACTION_LOG = "Action";

        public List<string> Log { get; } = new List<string>();
        public FakeState A { get; }
        public FakeState B { get; }
        public FakeState C { get; }
        public StateMachine<FakeState, TestTrigger> Machine { get; }

        /// <summary>Action de transition qui écrit ACTION_LOG dans le journal.</summary>
        public Action LoggedAction => () => Log.Add(ACTION_LOG);

        private StateMachineWorld()
        {
            A = new FakeState("A", Log);
            B = new FakeState("B", Log);
            C = new FakeState("C", Log);
            Machine = new StateMachine<FakeState, TestTrigger>();
        }

        public static StateMachineWorld Create() => new StateMachineWorld();

        /// <summary>
        /// Démarre la machine dans A puis vide le journal :
        /// le test n'observe ensuite que ce qui suit le démarrage.
        /// Déclarer les flèches AVANT l'appel.
        /// </summary>
        public void StartInA()
        {
            Machine.Start(A);
            Log.Clear();
        }
    }
}