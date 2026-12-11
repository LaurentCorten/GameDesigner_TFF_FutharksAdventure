using FutharksAdventure.Core;
using System;
using System.Collections.Generic;
using Unity.Cinemachine;

namespace FutharksAdventure.Game
{
    public class RunManager
    {
        // --- Private Fields ---
           
            // --- Recieved ---
        private readonly CinemachineCamera _cinemachineCamera;
        private readonly GridView _gridView;
        private readonly OccupancyView _occupancyView;
        private readonly PlayerStatsDisplay _playerStatsDisplay;
        private readonly ScoreDisplay _scoreDisplay;
        private readonly ThrowDisplay _throwDisplay;
        private readonly Projectile _projectilePrefab;
        private readonly PlayerConfig _playerConfig;
        private readonly BaseLayerConfig _baseLayerConfig;
        private readonly BiomeLayersConfig _biomeLayersConfig;
        private readonly InputController _inputController;
        private readonly RunResultHolder _runResultHolder;
        private readonly int _forcedRunSeed;
        private readonly int _startingFloor;

            // --- Generated ---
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
        public RunManager(CinemachineCamera cinemachineCamera, GridView gridView, OccupancyView occupancyView, PlayerStatsDisplay playerStatsDisplay, ScoreDisplay scoreDisplay, ThrowDisplay throwDisplay, Projectile projectilePrefab, PlayerConfig playerConfig, BaseLayerConfig baseLayerConfig, BiomeLayersConfig biomeLayersConfig, InputController inputController, RunResultHolder runResultHolder, int forcedRunSeed, int startingFloor)
        {
            GameGuard.NotNull(cinemachineCamera, nameof(cinemachineCamera));
            GameGuard.NotNull(gridView, nameof(gridView));
            GameGuard.NotNull(occupancyView, nameof(occupancyView));
            GameGuard.NotNull(playerStatsDisplay, nameof(playerStatsDisplay));
            GameGuard.NotNull(scoreDisplay, nameof(scoreDisplay));
            GameGuard.NotNull(throwDisplay, nameof(throwDisplay));
            GameGuard.NotNull(projectilePrefab, nameof(projectilePrefab));
            GameGuard.NotNull(playerConfig, nameof(playerConfig));
            GameGuard.NotNull(baseLayerConfig, nameof(baseLayerConfig));
            GameGuard.NotNull(biomeLayersConfig, nameof(biomeLayersConfig));
            GameGuard.NotNull(inputController, nameof(inputController));
            GameGuard.NotNull(runResultHolder, nameof(runResultHolder));
            if (0 > startingFloor) throw new ArgumentOutOfRangeException(nameof(startingFloor), "L'étage de départ doit être plus grand ou égal à 0 !");

            _cinemachineCamera = cinemachineCamera;
            _gridView = gridView;
            _occupancyView = occupancyView;
            _playerStatsDisplay = playerStatsDisplay;
            _scoreDisplay = scoreDisplay;
            _throwDisplay = throwDisplay;
            _projectilePrefab = projectilePrefab;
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
            _eventBus = new EventBus();
            _scoreKeeper = new ScoreKeeper(_eventBus);
            _floorNumber = _startingFloor;
            _player = EntityGenerator.CreatePlayer(_playerConfig.ToPlayerDto(out _playerPrefab));
            _scoreDisplay.Init(_eventBus, _scoreKeeper);
            _playerStatsDisplay.Init(_eventBus, _player);
            _throwDisplay.Init(_projectilePrefab, _eventBus, _gridView);

            SetRunSeed();
            SetFloorNumber();
            SubscribeToRunEvents();
            BuildFloor();
        }

        // --- Private Methods ---
        private void BuildFloor()
        {
            BiomeLayersDto biomeLayersDto = _biomeLayersConfig.ToBiomeLayersDto(_floorNumber, out IReadOnlyDictionary<string, EntityView> enemyPrefabs);
            _scoreKeeper.SetFloorCompletionPointsValue(biomeLayersDto.FloorCompletionPoints);
            _floorSeed = FloorSeed.Derive(_runSeed, _floorNumber);
            System.Random random = new System.Random(_floorSeed);
            OccupancyMap occupancyMap = new OccupancyMap(_eventBus);
            DamageHandler damageHandler = new DamageHandler(_eventBus, occupancyMap);

            FloorData floorData = GridGenerator.GenerateFloor(_baseLayerConfig.ToBaseLayerDto(), random);
            _floorGrid = floorData.FloorGrid;

            TargetSelector targetSelector = new TargetSelector(_floorGrid, occupancyMap);
            IntentResolver intentResolver = new IntentResolver(_floorGrid, occupancyMap, _eventBus, damageHandler, targetSelector);

            EntityGenerator entityGenerator = new(floorData, occupancyMap, intentResolver, random, biomeLayersDto);

            _occupancyView.Init(_eventBus, _gridView, _playerPrefab, enemyPrefabs);

            entityGenerator.PlacePlayer(_player);
            EntityView playerEntityView = _occupancyView.GetEntityView(_player);
            _cinemachineCamera.Target.TrackingTarget = playerEntityView.transform;
            _cinemachineCamera.PreviousStateIsValid = false;

            IReadOnlyList<EnemyBrain> enemyBrains = entityGenerator.CreateAndPlaceEnemies(_player);

            TurnManager turnManager = new TurnManager(_player, intentResolver, _eventBus, damageHandler, enemyBrains);
            _inputController.SetTurnManagerRef(turnManager);
            _gridView.Render(_floorGrid);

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
            } else {
                _runSeed = _forcedRunSeed;
            }
        }

        private void SetFloorNumber()
        {
            if (_forcedRunSeed == 0)
            {
                _floorNumber = 1;
            } else {
                _floorNumber = _startingFloor;
            }
        }

            // --- CallBacks ---
        private void OnTurnResolved(TurnResolved evt)
        {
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

        private void EditRunResults()
        {
            RunResultDto runResult = new(_scoreKeeper.RunScore, _floorNumber, _runSeed);
            _runResultHolder.RunResult = runResult;
        }
    }
}
