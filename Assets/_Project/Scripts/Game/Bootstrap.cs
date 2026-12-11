using FutharksAdventure.Core;
using System;
using Unity.Cinemachine;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif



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
        [SerializeField] private MenuPanel _menuPanel;
        [SerializeField] private DeathPanel _deathPanel;
        [SerializeField] private HudPanel _hudPanel;

        [Header("Prefabs")]
        [SerializeField] private Projectile _projectilePrefab;

        [Header("Fichiers Config")]
        [SerializeField] private PlayerConfig _playerConfig;
        [SerializeField] private BaseLayerConfig _baseLayerConfig;
        [SerializeField] private BiomeLayersConfig _biomeLayersConfig;

        [Header("TEMPORARY DEBUG")]
        [SerializeField] private int _runSeed;
        [SerializeField, Min(1)] private int _startingFloor = 1;


        private void ValidateSerializedFields()
        {
            GameGuard.NotNull(_cinemachineCamera, nameof(_cinemachineCamera));
            GameGuard.NotNull(_gridView, nameof(_gridView));
            GameGuard.NotNull(_occupancyView, nameof(_occupancyView));
            GameGuard.NotNull(_playerStatsDisplay, nameof(_playerStatsDisplay));
            GameGuard.NotNull(_scoreDisplay, nameof(_scoreDisplay));
            GameGuard.NotNull(_throwDisplay, nameof(_throwDisplay));
            GameGuard.NotNull(_menuPanel, nameof(_menuPanel));
            GameGuard.NotNull(_deathPanel, nameof(_deathPanel));
            GameGuard.NotNull(_hudPanel, nameof(_hudPanel));

            GameGuard.NotNull(_projectilePrefab, nameof(_projectilePrefab));
            
            GameGuard.NotNull(_playerConfig, nameof(_playerConfig));
            GameGuard.NotNull(_baseLayerConfig, nameof(_baseLayerConfig));
            GameGuard.NotNull(_biomeLayersConfig, nameof(_biomeLayersConfig));
        }

        private FutharksInputMap _inputMap;
        private InputController _inputController;
        private RunManager _runManager;
        private RunState _runState;
        private MenuState _menuState;
        private DeathState _deathState;
        private StateMachine<IState, GameTrigger> _stateMachine;
        private RunResultHolder _runResultHolder;


        // --- LifeCycle ---
        private void Awake()
        {
            ValidateSerializedFields();
        }

        private void Start()
        {
            _inputMap = new FutharksInputMap();
            _inputController = new InputController(_inputMap);
            _runResultHolder = new();
            _stateMachine = new();

            PickRunSeedIfNeeded();

            Action quitGame = () =>
            {
                #if UNITY_EDITOR
                EditorApplication.ExitPlaymode();
                #endif
                Application.Quit();
            };

            Action<GameTrigger> fireTrigger = 
                gameTrigger => _stateMachine.Fire(gameTrigger);

            Func<RunManager> instantiateRunManager = () => 
                new RunManager(
                    _cinemachineCamera,
                    _gridView, _occupancyView,
                    _playerStatsDisplay,
                    _scoreDisplay, _throwDisplay,
                    _projectilePrefab, _playerConfig,
                    _baseLayerConfig,
                    _biomeLayersConfig, 
                    _inputController, 
                    _runResultHolder, 
                    _runSeed, 
                    _startingFloor
                    );

            _runState = new RunState(_hudPanel, _inputController, fireTrigger, instantiateRunManager);
            _menuState = new MenuState(_menuPanel, quitGame, fireTrigger);
            _deathState = new DeathState(_deathPanel, _runResultHolder, fireTrigger);

            _stateMachine.In(_menuState)
                .On(GameTrigger.NewRun)
                .Goto(_runState)
                .Execute(_runState.CreateRun);
            _stateMachine.In(_runState)
                .On(GameTrigger.PlayerDied)
                .Goto(_deathState);
            _stateMachine.In(_deathState)
                .On(GameTrigger.BackToMenu)
                .Goto(_menuState);
            _stateMachine.Start(_menuState);
        }

        private void OnDestroy()
        {
            _inputController?.Disable();
            _inputMap?.Dispose();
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