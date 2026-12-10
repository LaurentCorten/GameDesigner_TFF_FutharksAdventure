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
        [SerializeField] private ScoreDisplay _scoreDisplay;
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
        [SerializeField] private int _currentFloor;
        [SerializeField] private int _floorSeed;

        private void ValidateSerializedFields()
        {
            GameGuard.NotNull(_cinemachineCamera, nameof(_cinemachineCamera));
            GameGuard.NotNull(_gridView, nameof(_gridView));
            GameGuard.NotNull(_occupancyView, nameof(_occupancyView));
            GameGuard.NotNull(_playerStatsDisplay, nameof(_playerStatsDisplay));
            GameGuard.NotNull(_scoreDisplay, nameof(_scoreDisplay));
            GameGuard.NotNull(_throwDisplay, nameof(_throwDisplay));

            GameGuard.NotNull(_projectilePrefab, nameof(_projectilePrefab));
            
            GameGuard.NotNull(_playerConfig, nameof(_playerConfig));
            GameGuard.NotNull(_baseLayerConfig, nameof(_baseLayerConfig));
            GameGuard.NotNull(_biomeLayersConfig, nameof(_biomeLayersConfig));
        }

        private FutharksInputMap _inputMap;
        private InputController _inputController;
        private RunManager _runManager;


        // --- LifeCycle ---
        private void Awake()
        {
            ValidateSerializedFields();
        }

        private void Start()
        {
            _inputMap = new FutharksInputMap();
            _inputController = new InputController(_inputMap);

            PickRunSeedIfNeeded(); // TEMPORARY

            _runManager = new RunManager(_cinemachineCamera, _gridView, _occupancyView, _playerStatsDisplay, _scoreDisplay, _throwDisplay, _projectilePrefab, _playerConfig, _baseLayerConfig, _biomeLayersConfig, _inputController, _runSeed, _startingFloor);
            _runManager.RunEnded += OnRunEnded;
            _runManager.ChangingFloor += OnChangingFloor;
            _runManager.StartRun();
            _inputController.Enable();
        }

        private void OnDestroy()
        {
            _inputController?.Disable();
            _inputMap?.Dispose();
        }


        // --- Callbacks
        private void OnRunEnded()
        {
            _inputController?.Disable();
            Debug.Log($"Run Ended !");
            _runManager.RunEnded -= OnRunEnded;
            _runManager.ChangingFloor -= OnChangingFloor;
        }

        private void OnChangingFloor()
        {
            _currentFloor = _runManager.FloorNumber;
            _floorSeed = _runManager.FloorSeedValue;
            Debug.Log($"RunSeed = {_runSeed} - Floor = {_currentFloor} - FloorSeed = {_floorSeed}");
        }


        // --- Private Methods ---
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