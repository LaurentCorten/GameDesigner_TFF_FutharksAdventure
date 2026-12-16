using FutharksAdventure.Core;
using System;
using System.Collections.Generic;
using Unity.Cinemachine;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// Runs one run: creates its services, builds floor after floor, and raises <see cref="RunEnded"/> when the player dies, once the result is written.
    /// </summary>
    public class RunManager
    {
        // --- Private Fields ---
        // -- Received --
        private readonly int _forcedRunSeed;
        private readonly int _startingFloor;
        private readonly CinemachineCamera _cinemachineCamera;
        private readonly GridView _gridView;
        private readonly OccupancyView _occupancyView;
        private readonly ThrowView _throwView;
        private readonly DamageFeedbackView _damageFeedbackView;
        private readonly PlayerHurtFlash _playerHurtFlash;
        private readonly PlayerStatsDisplay _playerStatsDisplay;
        private readonly ScoreDisplay _scoreDisplay;
        private readonly FloorBanner _floorBanner;
        private readonly Projectile _projectilePrefab;
        private readonly FloatingText _floatingTextPrefab;
        private readonly PlayerConfig _playerConfig;
        private readonly BaseLayerConfig _baseLayerConfig;
        private readonly BiomeLayersConfig _biomeLayersConfig;
        private readonly InputController _inputController;
        private readonly RunResultHolder _runResultHolder;

        // -- Generated --
        private int _floorNumber;
        private int _floorSeed;
        private int _runSeed;
        private EventBus _eventBus;
        private Player _player;
        private EntityView _playerPrefab;
        private FloorGrid _floorGrid;
        private ScoreKeeper _scoreKeeper;


        // --- Properties ---
        public int RunSeed => _runSeed;
        public int FloorNumber => _floorNumber;
        public int FloorSeedValue => _floorSeed;


        // --- Events ---
        public event Action RunEnded;


        // --- Ctor ---

        /// <param name="forcedRunSeed">0 = random seed.</param>
        /// <param name="startingFloor">0 = floor 1.</param>
        public RunManager(CinemachineCamera cinemachineCamera, GridView gridView, OccupancyView occupancyView, ThrowView throwView, DamageFeedbackView damageFeedbackView, PlayerHurtFlash playerHurtFlash, PlayerStatsDisplay playerStatsDisplay, ScoreDisplay scoreDisplay, FloorBanner floorBanner, Projectile projectilePrefab, FloatingText floatingTextPrefab, PlayerConfig playerConfig, BaseLayerConfig baseLayerConfig, BiomeLayersConfig biomeLayersConfig, InputController inputController, RunResultHolder runResultHolder, int forcedRunSeed, int startingFloor)
        {
            GameGuard.NotNull(cinemachineCamera, nameof(cinemachineCamera));
            GameGuard.NotNull(gridView, nameof(gridView));
            GameGuard.NotNull(occupancyView, nameof(occupancyView));
            GameGuard.NotNull(throwView, nameof(throwView));
            GameGuard.NotNull(damageFeedbackView, nameof(damageFeedbackView));
            GameGuard.NotNull(playerHurtFlash, nameof(playerHurtFlash));
            GameGuard.NotNull(playerStatsDisplay, nameof(playerStatsDisplay));
            GameGuard.NotNull(scoreDisplay, nameof(scoreDisplay));
            GameGuard.NotNull(floorBanner, nameof(floorBanner));
            GameGuard.NotNull(projectilePrefab, nameof(projectilePrefab));
            GameGuard.NotNull(floatingTextPrefab, nameof(floatingTextPrefab));
            GameGuard.NotNull(playerConfig, nameof(playerConfig));
            GameGuard.NotNull(baseLayerConfig, nameof(baseLayerConfig));
            GameGuard.NotNull(biomeLayersConfig, nameof(biomeLayersConfig));
            GameGuard.NotNull(inputController, nameof(inputController));
            GameGuard.NotNull(runResultHolder, nameof(runResultHolder));
            if (0 > startingFloor) throw new ArgumentOutOfRangeException(nameof(startingFloor), "The starting floor must be greater than or equal to 0!");

            _cinemachineCamera = cinemachineCamera;
            _gridView = gridView;
            _occupancyView = occupancyView;
            _throwView = throwView;
            _damageFeedbackView = damageFeedbackView;
            _playerHurtFlash = playerHurtFlash;
            _playerStatsDisplay = playerStatsDisplay;
            _scoreDisplay = scoreDisplay;
            _floorBanner = floorBanner;
            _projectilePrefab = projectilePrefab;
            _floatingTextPrefab = floatingTextPrefab;
            _playerConfig = playerConfig;
            _baseLayerConfig = baseLayerConfig;
            _biomeLayersConfig = biomeLayersConfig;
            _inputController = inputController;
            _runResultHolder = runResultHolder;
            _forcedRunSeed = forcedRunSeed;
            _startingFloor = startingFloor;
        }


        // --- Public Methods ---
        public void StartRun()
        {
            // Run-wide objects: the bus, the score and the player live as long as the run
            _eventBus = new EventBus();
            _scoreKeeper = new ScoreKeeper(_eventBus);
            _player = EntityGenerator.CreatePlayer(_playerConfig.ToPlayerDto(out _playerPrefab));
            _throwView.Init(_eventBus, _gridView, _projectilePrefab);
            _damageFeedbackView.Init(_eventBus, _gridView, _occupancyView, _floatingTextPrefab);
            _playerHurtFlash.Init(_eventBus);
            _scoreDisplay.Init(_eventBus, _scoreKeeper);
            _playerStatsDisplay.Init(_eventBus, _player);
            _floorBanner.Init(_eventBus);

            SetRunSeed();
            SetFloorNumber();
            SubscribeToRunEvents();
            BuildFloor();
        }


        // --- Private Methods ---
        private void BuildFloor()
        {
            // Floor settings and floor-wide services
            BiomeLayersDto biomeLayersDto = _biomeLayersConfig.ToBiomeLayersDto(_floorNumber, out IReadOnlyDictionary<string, EntityView> enemyPrefabs);
            _scoreKeeper.SetFloorCompletionPointsValue(biomeLayersDto.FloorCompletionPoints);
            _floorSeed = FloorSeed.Derive(_runSeed, _floorNumber);
            System.Random random = new System.Random(_floorSeed);
            OccupancyMap occupancyMap = new OccupancyMap(_eventBus);
            DamageHandler damageHandler = new DamageHandler(_eventBus, occupancyMap);

            // Tile layer
            FloorData floorData = GridGenerator.GenerateFloor(_baseLayerConfig.ToBaseLayerDto(), random);
            _floorGrid = floorData.FloorGrid;

            TargetSelector targetSelector = new TargetSelector(_floorGrid, occupancyMap);
            IntentResolver intentResolver = new IntentResolver(_floorGrid, occupancyMap, _eventBus, damageHandler, targetSelector);

            EntityGenerator entityGenerator = new(floorData, occupancyMap, intentResolver, random, biomeLayersDto);

            // Views must listen before the entities are placed
            _occupancyView.Init(_eventBus, _gridView, _playerPrefab, enemyPrefabs);

            // Player and camera
            entityGenerator.PlacePlayer(_player);
            EntityView playerEntityView = _occupancyView.GetEntityView(_player);
            _cinemachineCamera.Target.TrackingTarget = playerEntityView.transform;
            _cinemachineCamera.PreviousStateIsValid = false;

            // Enemies and turns
            IReadOnlyList<EnemyBrain> enemyBrains = entityGenerator.CreateAndPlaceEnemies(_player);

            TurnManager turnManager = new TurnManager(_player, intentResolver, _eventBus, damageHandler, enemyBrains);
            _inputController.SetTurnManagerRef(turnManager);
            _gridView.Render(_floorGrid);
            _eventBus.Publish(new FloorStarted(_floorNumber));
        }

        private void SubscribeToRunEvents()
        {
            _eventBus.Subscribe<TurnResolved>(OnTurnResolved);
        }

        private void SetRunSeed()
        {
            if (_forcedRunSeed == 0)
            {
                System.Random random = new System.Random();
                _runSeed = random.Next(1, int.MaxValue);
            }
            else
            {
                _runSeed = _forcedRunSeed;
            }
        }

        private void SetFloorNumber()
        {
            if (_startingFloor == 0)
            {
                _floorNumber = 1;
            }
            else
            {
                _floorNumber = _startingFloor;
            }
        }

        private void EditRunResults()
        {
            RunResultDto runResult = new(_scoreKeeper.RunScore, _floorNumber, _runSeed);
            _runResultHolder.RunResult = runResult;
        }

        // -- CallBacks --
        private void OnTurnResolved(TurnResolved evt)
        {
            // Death first: dying on the exit does not complete the floor
            if (_player.IsDead)
            {
                EditRunResults();
                RunEnded?.Invoke();
            }

            else if (_floorGrid.GetExitPosition() == _player.Position)
            {
                _eventBus.Publish(new FloorCompleted());
                _floorNumber++;
                BuildFloor();
            }
        }
    }
}
