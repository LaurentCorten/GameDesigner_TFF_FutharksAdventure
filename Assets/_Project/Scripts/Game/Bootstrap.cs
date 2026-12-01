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
        [SerializeField] private GridView _gridView;
        [SerializeField] private EntityView _playerPrefab;
        [SerializeField] private CinemachineCamera _cinemachineCamera;
        [SerializeField] private PlayerConfig _playerConfig;
        [SerializeField] private PlayerStatsDisplay _playerStatsDisplay;
        [SerializeField] private ThrowDisplay _throwDisplay;
        [SerializeField] private Projectile _projectilePrefab;



        [Header("TEMPORARY DEBUG")]
        [SerializeField] private EnemyConfig _mockEnemyConfig;
        [SerializeField] private int _seed;
        private Enemy _mockEnemy;


        private EventBus _eventBus;
        private FutharksInputMap _inputMap;
        private FloorGrid _floorGrid;
        private Player _player;
        private EntityView _enemyPrefab;
        private OccupancyMap _occupancyMap;
        private IntentResolver _intentResolver;
        private TurnManager _turnManager;
        private InputController _inputController;
        private DamageHandler _damageHandler;
        private TargetSelector _targetSelector;
        private List<EnemyBrain> _enemyBrains = new();
        private System.Random _random;


        private void Awake()
        {
            ValidateSerializedFields();

            _inputMap = new FutharksInputMap();
            _random = new System.Random(_seed);

            _eventBus = new EventBus();
            _occupancyMap = new OccupancyMap();
            _damageHandler = new DamageHandler(_eventBus, _occupancyMap);
            _floorGrid = BuildTestFloor();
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
        }

        private void OnDestroy()
        {
            _inputController.Disable();
            _inputMap.Dispose();
        }

        private void ValidateSerializedFields()
        {
            GameGuard.NotNull(_gridView, nameof(_gridView));
            GameGuard.NotNull(_playerPrefab, nameof(_playerPrefab));
            GameGuard.NotNull(_cinemachineCamera, nameof(_cinemachineCamera));
            GameGuard.NotNull(_playerConfig, nameof(_playerConfig));
            GameGuard.NotNull(_playerStatsDisplay, nameof(_playerStatsDisplay));
            GameGuard.NotNull(_throwDisplay, nameof(_throwDisplay));
            GameGuard.NotNull(_projectilePrefab, nameof(_projectilePrefab));
        }

        private void InstantiatePlayer()
        {
            _player = new Player(_playerConfig.MaxHealth, _playerConfig.Food, _playerConfig.Hatchets, _playerConfig.VisionRange, _playerConfig.AttackDamage);

            #region TEMPORARY: Initialisation du player
            GridPosition entryGridPosition = GetEntryPosition();
            _occupancyMap.Place(_player, entryGridPosition);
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
            RoomCarver.CarveRoom(floor, new GridPosition(4, 5), 5, 5, Sides.East);
            RoomCarver.CarveRoom(floor, new GridPosition(16, 5), 7, 3, Sides.West);

            // Carve the link between them
            for (int x = 8; x < 12; x++)
            { 
                floor.SetTileType(new GridPosition(x, 4), TileType.Wall);
                floor.SetTileType(new GridPosition(x, 5), TileType.Floor);
                floor.SetTileType(new GridPosition(x, 6), TileType.Wall);
            }

            // Carve Entry and Exit
            floor.SetTileType(new GridPosition(3, 5), TileType.Entry);
            floor.SetTileType(new GridPosition(18, 5), TileType.Exit);

            return floor;
        }

        private GridPosition GetEntryPosition()
        {
            for (int x = 0; x < _floorGrid.Width; x++)
                for (int y = 0; y < _floorGrid.Height; y++)
                {
                    TileType tileType = _floorGrid.GetTileType(new GridPosition(x, y));
                    if(tileType == TileType.Entry)
                    {
                        return new GridPosition(x, y);
                    }
                }
            throw new InvalidOperationException("Pas de TileType.Entry dans le grid !");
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
    }
}