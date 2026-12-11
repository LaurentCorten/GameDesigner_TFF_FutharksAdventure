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
        [SerializeField] private int _forcedRunSeed = 0;
        [SerializeField, Min(0)] private int _startingFloor = 0;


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


        // --- LifeCycle ---
        private void Awake()
        {
            ValidateSerializedFields();
        }

        private void Start()
        {
            _inputMap = new FutharksInputMap();
            _inputController = new InputController(_inputMap);
            RunResultHolder runResultHolder = new();
            StateMachine<IState, GameTrigger> stateMachine = new();

            PickRunSeedIfNeeded();

            Action quitGame = () =>
            {
                #if UNITY_EDITOR
                EditorApplication.ExitPlaymode();
                #endif
                Application.Quit();
            };

            Action<GameTrigger> fireTrigger = 
                gameTrigger => stateMachine.Fire(gameTrigger);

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
                    runResultHolder, 
                    _forcedRunSeed, 
                    _startingFloor
                    );

            RunState runState = new RunState(_hudPanel, _inputController, fireTrigger, instantiateRunManager);
            MenuState menuState = new MenuState(_menuPanel, quitGame, fireTrigger);
            DeathState deathState = new DeathState(_deathPanel, runResultHolder, fireTrigger);

            stateMachine.In(menuState)
                .On(GameTrigger.NewRun)
                .Goto(runState)
                .Execute(runState.CreateRun);
            stateMachine.In(runState)
                .On(GameTrigger.PlayerDied)
                .Goto(deathState);
            stateMachine.In(deathState)
                .On(GameTrigger.BackToMenu)
                .Goto(menuState);
            stateMachine.Start(menuState);
        }

        private void OnDestroy()
        {
            _inputController?.Disable();
            _inputMap?.Dispose();
        }


        // --- Private Methods ---
        private void PickRunSeedIfNeeded()
        {
            if (_forcedRunSeed == 0)
            {
                System.Random random = new System.Random();
                _forcedRunSeed = random.Next(1, int.MaxValue); 
            }
        }
    }
}