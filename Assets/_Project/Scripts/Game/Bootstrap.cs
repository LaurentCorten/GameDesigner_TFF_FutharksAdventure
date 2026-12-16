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
    /// Single entry point of the game (Composition Root): creates the app-wide objects, wires the game states, then hands over to the state machine.
    /// </summary>
    public class Bootstrap : MonoBehaviour
    {
        // --- Private Fields ---
        // -- Serialized --
        [Header("Display/Views")]
        [SerializeField] private CinemachineCamera _cinemachineCamera;
        [SerializeField] private GridView _gridView;
        [SerializeField] private OccupancyView _occupancyView;
        [SerializeField] private ThrowView _throwView;
        [SerializeField] private DamageFeedbackView _damageFeedbackView;
        [SerializeField] private PlayerHurtFlash _playerHurtFlash;
        [SerializeField] private PlayerStatsDisplay _playerStatsDisplay;
        [SerializeField] private ScoreDisplay _scoreDisplay;
        [SerializeField] private MenuPanel _menuPanel;
        [SerializeField] private DeathPanel _deathPanel;
        [SerializeField] private FloorBanner _floorBanner;
        [SerializeField] private HudPanel _hudPanel;

        [Header("Prefabs")]
        [SerializeField] private Projectile _projectilePrefab;
        [SerializeField] private FloatingText _floatingTextPrefab;


        [Header("Configs")]
        [SerializeField] private PlayerConfig _playerConfig;
        [SerializeField] private BaseLayerConfig _baseLayerConfig;
        [SerializeField] private BiomeLayersConfig _biomeLayersConfig;

        [Header("DEBUG")]
        [SerializeField] private int _forcedRunSeed = 0;
        [SerializeField, Min(0)] private int _startingFloor = 0;

        // -- Generated --
        private FutharksInputMap _inputMap;
        private InputController _inputController;


        // --- Life Cycle ---
        private void Awake()
        {
            ValidateSerializedFields();
        }

        private void Start()
        {
            // App-wide objects
            _inputMap = new FutharksInputMap();
            _inputController = new InputController(_inputMap);
            RunResultHolder runResultHolder = new();
            StateMachine<IState, GameTrigger> stateMachine = new();

            // Delegates given to the states
            Action quitGame = () =>
            {
#if UNITY_EDITOR
                EditorApplication.ExitPlaymode();
#endif
                Application.Quit();
            };

            Action<GameTrigger> fireTrigger =
                gameTrigger => stateMachine.Fire(gameTrigger);

            // Reads the DEBUG fields on each new run; they are ignored outside debug builds
            Func<RunManager> instantiateRunManager = () =>
                new RunManager(
                    _cinemachineCamera,
                    _gridView,
                    _occupancyView,
                    _throwView,
                    _damageFeedbackView,
                    _playerHurtFlash,
                    _playerStatsDisplay,
                    _scoreDisplay,
                    _floorBanner,
                    _projectilePrefab,
                    _floatingTextPrefab,
                    _playerConfig,
                    _baseLayerConfig,
                    _biomeLayersConfig,
                    _inputController,
                    runResultHolder,
                    Debug.isDebugBuild ? _forcedRunSeed : 0,
                    Debug.isDebugBuild ? _startingFloor : 0
                    );

            // States and transitions
            MenuState menuState = new MenuState(_menuPanel, quitGame, fireTrigger);
            RunState runState = new RunState(_hudPanel, _inputController, fireTrigger, instantiateRunManager);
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

        private void ValidateSerializedFields()
        {
            GameGuard.NotNull(_cinemachineCamera, nameof(_cinemachineCamera));
            GameGuard.NotNull(_gridView, nameof(_gridView));
            GameGuard.NotNull(_occupancyView, nameof(_occupancyView));
            GameGuard.NotNull(_throwView, nameof(_throwView));
            GameGuard.NotNull(_damageFeedbackView, nameof(_damageFeedbackView));
            GameGuard.NotNull(_playerHurtFlash, nameof(_playerHurtFlash));
            GameGuard.NotNull(_playerStatsDisplay, nameof(_playerStatsDisplay));
            GameGuard.NotNull(_scoreDisplay, nameof(_scoreDisplay));
            GameGuard.NotNull(_menuPanel, nameof(_menuPanel));
            GameGuard.NotNull(_deathPanel, nameof(_deathPanel));
            GameGuard.NotNull(_hudPanel, nameof(_hudPanel));
            GameGuard.NotNull(_floorBanner, nameof(_floorBanner));

            GameGuard.NotNull(_projectilePrefab, nameof(_projectilePrefab));
            GameGuard.NotNull(_floatingTextPrefab, nameof(_floatingTextPrefab));

            GameGuard.NotNull(_playerConfig, nameof(_playerConfig));
            GameGuard.NotNull(_baseLayerConfig, nameof(_baseLayerConfig));
            GameGuard.NotNull(_biomeLayersConfig, nameof(_biomeLayersConfig));
        }
    }
}
