using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using FutharksAdventure.Core;



namespace FutharksAdventure.Game
{
    /// <summary>
    /// Single entry point of the game (Composition Root):
    /// the only place that creates objects and wires them together.
    /// </summary>
    public class Bootstrap : MonoBehaviour
    {
        [Header("Display")]
        [SerializeField] private CinemachineCamera _cinemachineCamera;
        [SerializeField] private GridView _gridView;
        [SerializeField] private PlayerStatsDisplay _playerStatsDisplay;
        [SerializeField] private ThrowDisplay _throwDisplay;

        [Header("Prefabs")]
        [SerializeField] private EntityView _playerPrefab;
        [SerializeField] private Projectile _projectilePrefab;

        [Header("Fichiers Config")]
        [SerializeField] private PlayerConfig _playerConfig;
        [SerializeField] private BaseLayerConfig _baseLayerConfig;

        [Header("TEMPORARY DEBUG")]
        [SerializeField] private EnemyConfig _mockEnemyConfig;
        [SerializeField] private int _runSeed;
        [SerializeField, Min(1)] private int _floorNumber = 1;
        [SerializeField] private int _floorSeed;
        private Enemy _mockEnemy;
        private EntityView _enemyPrefab;


        private FutharksInputMap _inputMap;
        private System.Random _random;
        private EventBus _eventBus;
        private OccupancyMap _occupancyMap;
        private DamageHandler _damageHandler;
        private FloorData _floorData;
        private FloorGrid _floorGrid;
        private Player _player;
        private TargetSelector _targetSelector;
        private IntentResolver _intentResolver;
        private List<EnemyBrain> _enemyBrains = new();
        private TurnManager _turnManager;
        private InputController _inputController;


        private void Awake()
        {
            ValidateSerializedFields();

            _inputMap = new FutharksInputMap();
            
            PickRunSeedIfNeeded(); // TEMPORARY

            _floorSeed = FloorSeed.Derive(_runSeed, _floorNumber);
            _random = new System.Random(_floorSeed);

            _eventBus = new EventBus();
            _occupancyMap = new OccupancyMap(_eventBus);
            _damageHandler = new DamageHandler(_eventBus, _occupancyMap);
            _floorData = GridGenerator.GenerateFloor(_baseLayerConfig.ToBaseLayerDto(), _random);
            _floorGrid = _floorData.FloorGrid;
            InstantiatePlayer(); //TEMPORARY
            _targetSelector = new TargetSelector(_floorGrid, _occupancyMap);
            _intentResolver = new IntentResolver(_floorGrid, _occupancyMap, _eventBus, _damageHandler, _targetSelector);
            GenerateMockEnemyList(); //TEMPORARY
            _turnManager = new TurnManager(_player, _intentResolver, _eventBus, _damageHandler, _enemyBrains);
            _inputController = new InputController(_inputMap, _turnManager);
            _playerStatsDisplay.Init(_eventBus, _player);
            _throwDisplay.Init(_projectilePrefab, _eventBus, _gridView);
        }

        private void Start()
        {
            _gridView.Render(_floorGrid);
            _inputController.Enable();
            Debug.Log($"Run Seed = {_runSeed} - FloorSeed Seed = {_floorSeed}");
        }

        private void OnDestroy()
        {
            _inputController.Disable();
            _inputMap.Dispose();
        }

        private void ValidateSerializedFields()
        {
            GameGuard.NotNull(_cinemachineCamera, nameof(_cinemachineCamera));
            GameGuard.NotNull(_gridView, nameof(_gridView));
            GameGuard.NotNull(_playerStatsDisplay, nameof(_playerStatsDisplay));
            GameGuard.NotNull(_throwDisplay, nameof(_throwDisplay));

            GameGuard.NotNull(_playerPrefab, nameof(_playerPrefab));
            GameGuard.NotNull(_projectilePrefab, nameof(_projectilePrefab));
            
            GameGuard.NotNull(_playerConfig, nameof(_playerConfig));
            GameGuard.NotNull(_baseLayerConfig, nameof(_baseLayerConfig));
        }

        private void InstantiatePlayer()
        {
            _player = new Player(_playerConfig.MaxHealth, _playerConfig.Food, _playerConfig.Hatchets, _playerConfig.VisionRange, _playerConfig.AttackDamage);

            #region TEMPORARY: Initialisation du player
            _occupancyMap.Place(_player, _floorGrid.GetEntryPosition());
            EntityView playerEntityView = Instantiate(_playerPrefab);
            playerEntityView.Init(_player, _eventBus, _gridView);
            _cinemachineCamera.Target.TrackingTarget = playerEntityView.transform;
            #endregion
        }

        // TEMPORARY: hard-coded test floor, replaced by the procedural generator in Phase 5
        private static FloorGrid BuildTestFloor()
        {
            // Instantiate a grid big enough
            var floor = new FloorGrid(21, 11);

            // Carve the 2 rooms in it
            RoomCarver.CarveRoom(floor, new RoomData(new GridPosition(4, 5), 7, 7));
            RoomCarver.CarveRoom(floor, new RoomData(new GridPosition(16, 5), 7, 5));

            // Carve the link between them
            for (int x = 8; x < 13; x++)
            { 
                floor.SetTileType(new GridPosition(x, 5), TileType.Floor);
            }

            return floor;
        }

        private void GenerateMockEnemyList()
        {
            EnemyBrainSettings enemyBrainSettings;
            bool extractionSuccess = DataMappers.TryExtractDataFromEnemyConfig(_mockEnemyConfig, out _mockEnemy, out enemyBrainSettings, out _enemyPrefab);
            if (!extractionSuccess) throw new InvalidOperationException($"erreur silencieuse dans l'extraction du SO EnemyConfig de {_mockEnemyConfig.Name}");

            _occupancyMap.Place(_mockEnemy, new GridPosition(_player.Position.X + 8, _player.Position.Y));
            EntityView mockEnemyEntityView = Instantiate(_enemyPrefab);
            mockEnemyEntityView.Init(_mockEnemy, _eventBus, _gridView);

            EnemyBrain mockEnemyBrain = new EnemyBrain(_mockEnemy, _player, _floorGrid, _occupancyMap, _intentResolver, _random, enemyBrainSettings);

            _enemyBrains.Add(mockEnemyBrain);
        }

        private void PickRunSeedIfNeeded()
        {
            if (_runSeed == 0)
            {
                System.Random random = new System.Random();
                _runSeed = random.Next(1, int.MaxValue); 
            }
        }
    }
}