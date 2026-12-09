using FutharksAdventure.Core;
using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem.XInput;
using static UnityEditor.Experimental.GraphView.GraphView;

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
        private readonly ThrowDisplay _throwDisplay;
        private readonly Projectile _projectilePrefab;
        private readonly PlayerConfig _playerConfig;
        private readonly BaseLayerConfig _baseLayerConfig;
        private readonly BiomeLayersConfig _biomeLayersConfig;
        private readonly InputController _inputController;
        private readonly int _runSeed;
        private readonly int _startingFloor;

            // --- Generated ---
        private int _floorNumber;
        private int _floorSeed;
        private System.Random _random;
        private EventBus _eventBus;
        private Player _player;
        private EntityView _playerPrefab;
        private IReadOnlyDictionary<string, EntityView> _enemyPrefabs;
        FloorGrid _floorGrid;


        // --- Properties ---
        public int RunSeed => _runSeed;
        public int FloorNumber => _floorNumber;
        public int FloorSeedValue => _floorSeed;
        public EventBus EventBus => _eventBus;


        // --- Ctor ---
        public RunManager(CinemachineCamera cinemachineCamera, GridView gridView, OccupancyView occupancyView, PlayerStatsDisplay playerStatsDisplay, ThrowDisplay throwDisplay, Projectile projectilePrefab, PlayerConfig playerConfig, BaseLayerConfig baseLayerConfig, BiomeLayersConfig biomeLayersConfig, InputController inputController, int runSeed, int startingFloor = 1)
        {
            GameGuard.NotNull(cinemachineCamera, nameof(cinemachineCamera));
            GameGuard.NotNull(gridView, nameof(gridView));
            GameGuard.NotNull(occupancyView, nameof(occupancyView));
            GameGuard.NotNull(playerStatsDisplay, nameof(playerStatsDisplay));
            GameGuard.NotNull(throwDisplay, nameof(throwDisplay));
            GameGuard.NotNull(projectilePrefab, nameof(projectilePrefab));
            GameGuard.NotNull(playerConfig, nameof(playerConfig));
            GameGuard.NotNull(baseLayerConfig, nameof(baseLayerConfig));
            GameGuard.NotNull(biomeLayersConfig, nameof(biomeLayersConfig));
            GameGuard.NotNull(inputController, nameof(inputController));
            if (1 > startingFloor) throw new ArgumentOutOfRangeException(nameof(startingFloor), "L'étage de départ, si fourni, doit être strictement plus grand que 0 !");

            _cinemachineCamera = cinemachineCamera;
            _gridView = gridView;
            _occupancyView = occupancyView;
            _playerStatsDisplay = playerStatsDisplay;
            _throwDisplay = throwDisplay;
            _projectilePrefab = projectilePrefab;
            _playerConfig = playerConfig;
            _baseLayerConfig = baseLayerConfig;
            _biomeLayersConfig = biomeLayersConfig;
            _inputController = inputController;
            _runSeed = runSeed;
            _startingFloor = startingFloor;
        }


        // --- Public Methods ---
        public void StartRun()
        {
            _floorNumber = _startingFloor;
            _random = new System.Random(_floorSeed);
            _eventBus = new EventBus();
            _throwDisplay.Init(_projectilePrefab, _eventBus, _gridView);
            _player = EntityGenerator.CreatePlayer(_playerConfig.ToPlayerDto(out _playerPrefab));
            _playerStatsDisplay.Init(_eventBus, _player);

            SubscribeToRunEvents();
            BuildFloor();
        }

        // --- Private Methods ---
        private void BuildFloor()
        {
            _floorSeed = FloorSeed.Derive(_runSeed, _floorNumber);
            OccupancyMap occupancyMap = new OccupancyMap(_eventBus);
            DamageHandler damageHandler = new DamageHandler(_eventBus, occupancyMap);

            FloorData floorData = GridGenerator.GenerateFloor(_baseLayerConfig.ToBaseLayerDto(), _random);
            _floorGrid = floorData.FloorGrid;

            TargetSelector targetSelector = new TargetSelector(_floorGrid, occupancyMap);
            IntentResolver intentResolver = new IntentResolver(_floorGrid, occupancyMap, _eventBus, damageHandler, targetSelector);

            EntityGenerator entityGenerator = new(floorData, occupancyMap, intentResolver, _random, _biomeLayersConfig.ToBiomeLayersDto(_floorNumber, out _enemyPrefabs));


            _occupancyView.Init(_eventBus, _gridView, _playerPrefab, _enemyPrefabs);

            entityGenerator.PlacePlayer(_player);
            EntityView playerEntityView = _occupancyView.GetEntityView(_player);
            _cinemachineCamera.Target.TrackingTarget = playerEntityView.transform;

            IReadOnlyList<EnemyBrain> enemyBrains = entityGenerator.CreateAndPlaceEnemies(_player);

            TurnManager turnManager = new TurnManager(_player, intentResolver, _eventBus, damageHandler, enemyBrains);
            _inputController.SetTurnManagerRef(turnManager);
            _gridView.Render(_floorGrid);

        }

        private void SubscribeToRunEvents()
        {
            _eventBus.Subscribe<TurnResolved>(OnTurnResolved);
        }

        private void UnsubscribeToRunEvents()
        {
            throw new NotImplementedException();
        }

            // --- CallBacks ---
        private void OnTurnResolved(TurnResolved evt)
        {
            if (_player.IsDead)
                _eventBus.Publish(new RunEnded());
            else if (_floorGrid.GetExitPosition() == _player.Position)
            {
                _floorNumber++;
                BuildFloor();
            }
        }
    }
}
