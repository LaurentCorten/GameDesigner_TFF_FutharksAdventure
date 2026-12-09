using FutharksAdventure.Core;
using System;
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
        [SerializeField, Min(1)] private int _startingFloor = 1;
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
        private InputController _inputController;
        private RunManager _runManager;
        private EventBus _eventBus;


        private void Awake()
        {
            ValidateSerializedFields();
        }

        private void Start()
        {
            _inputMap = new FutharksInputMap();
            _inputController = new InputController(_inputMap);

            PickRunSeedIfNeeded(); // TEMPORARY
                                   //_floorSeed = FloorSeed.Derive(_runSeed, _floorNumber);
                                   //_random = new System.Random(_floorSeed);

            _runManager = new RunManager(_cinemachineCamera, _gridView, _occupancyView, _playerStatsDisplay, _throwDisplay, _projectilePrefab, _playerConfig, _baseLayerConfig, _biomeLayersConfig, _inputController, _runSeed, _startingFloor); 
            _runManager.StartRun();
            _inputController.Enable();

            // Temporary DEBUG
            _floorSeed = _runManager.FloorSeedValue;
            Debug.Log($"Run Seed = {_runManager.RunSeed} - FloorSeed Seed = {_floorSeed}");
            _eventBus = _runManager.EventBus;
            _eventBus.Subscribe<RunEnded>(OnRunEnded);
        }

        private void OnDestroy()
        {
            _inputController?.Disable();
            _inputMap?.Dispose();
        }

        private void OnRunEnded(RunEnded ended)
        {
            _inputController?.Disable();
            Debug.Log($"Run Ended !");
            _eventBus.Unsubscribe<RunEnded>(OnRunEnded);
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