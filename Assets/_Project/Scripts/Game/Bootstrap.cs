using FutharksAdventure.Core;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;



namespace FutharksAdventure.Game
{
    /// <summary>
    /// Single entry point of the game (Composition Root):
    /// the only place that creates objects and wires them together.
    /// </summary>
    public class Bootstrap : MonoBehaviour
    {
        [Header("Display/Views")]
        [SerializeField] private CinemachineCamera _cinemachineCamera;
        [SerializeField] private GridView _gridView;
        [SerializeField] private OccupancyView _occupancyView;
        [SerializeField] private PlayerStatsDisplay _playerStatsDisplay;
        [SerializeField] private ThrowDisplay _throwDisplay;

        [Header("Prefabs")]
        [SerializeField] private Projectile _projectilePrefab;

        [Header("Fichiers Config")]
        [SerializeField] private PlayerConfig _playerConfig;
        [SerializeField] private BaseLayerConfig _baseLayerConfig;
        [SerializeField] private BiomeLayersConfig _biomeLayersConfig;

        [Header("TEMPORARY DEBUG")]
        [SerializeField] private int _runSeed;
        [SerializeField, Min(1)] private int _floorNumber = 1;
        [SerializeField] private int _floorSeed;

        private void ValidateSerializedFields()
        {
            GameGuard.NotNull(_cinemachineCamera, nameof(_cinemachineCamera));
            GameGuard.NotNull(_gridView, nameof(_gridView));
            GameGuard.NotNull(_occupancyView, nameof(_occupancyView));
            GameGuard.NotNull(_playerStatsDisplay, nameof(_playerStatsDisplay));
            GameGuard.NotNull(_throwDisplay, nameof(_throwDisplay));

            GameGuard.NotNull(_projectilePrefab, nameof(_projectilePrefab));
            
            GameGuard.NotNull(_playerConfig, nameof(_playerConfig));
            GameGuard.NotNull(_baseLayerConfig, nameof(_baseLayerConfig));
            GameGuard.NotNull(_biomeLayersConfig, nameof(_biomeLayersConfig));
        }

        private FutharksInputMap _inputMap;
        private System.Random _random;
        private EventBus _eventBus;
        private OccupancyMap _occupancyMap;
        private DamageHandler _damageHandler;
        private FloorData _floorData;
        private FloorGrid _floorGrid;
        private IReadOnlyDictionary<string, EntityView> _enemyPrefabs;
        private EntityGenerator _entityGenerator;
        private Player _player;
        private EntityView _playerPrefab;
        private TargetSelector _targetSelector;
        private IntentResolver _intentResolver;
        private IReadOnlyList<EnemyBrain> _enemyBrains;
        private TurnManager _turnManager;
        private InputController _inputController;


        private void Awake()
        {
            ValidateSerializedFields();
        }

        private void Start()
        {
            _inputMap = new FutharksInputMap();
            
            PickRunSeedIfNeeded(); // TEMPORARY
            _floorSeed = FloorSeed.Derive(_runSeed, _floorNumber);
            _random = new System.Random(_floorSeed);

            _eventBus = new EventBus();
            _occupancyMap = new OccupancyMap(_eventBus);
            _damageHandler = new DamageHandler(_eventBus, _occupancyMap);

            _floorData = GridGenerator.GenerateFloor(_baseLayerConfig.ToBaseLayerDto(), _random);
            _floorGrid = _floorData.FloorGrid;
            
            _targetSelector = new TargetSelector(_floorGrid, _occupancyMap);
            _intentResolver = new IntentResolver(_floorGrid, _occupancyMap, _eventBus, _damageHandler, _targetSelector);
            
            _entityGenerator = new(_floorData, _occupancyMap, _intentResolver, _random, _biomeLayersConfig.ToBiomeLayersDto(_floorNumber, out _enemyPrefabs));
            
            _player ??= _entityGenerator.CreatePlayer(_playerConfig.ToPlayerDto(out _playerPrefab));

            _occupancyView.Init(_eventBus, _gridView, _playerPrefab, _enemyPrefabs);

            _entityGenerator.PlacePlayer(_player);
            EntityView playerEntityView = _occupancyView.GetEntityView(_player);
            _cinemachineCamera.Target.TrackingTarget = playerEntityView.transform;

            _enemyBrains = _entityGenerator.CreateAndPlaceEnemies(_player);

            _turnManager = new TurnManager(_player, _intentResolver, _eventBus, _damageHandler, _enemyBrains);

            _inputController = new InputController(_inputMap);
            _playerStatsDisplay.Init(_eventBus, _player);
            _throwDisplay.Init(_projectilePrefab, _eventBus, _gridView);

            _gridView.Render(_floorGrid);
            _inputController.SetTurnManagerRef(_turnManager);
            _inputController.Enable();
            Debug.Log($"Run Seed = {_runSeed} - FloorSeed Seed = {_floorSeed}");
        }

        private void OnDestroy()
        {
            _inputController?.Disable();
            _inputMap?.Dispose();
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