using FutharksAdventure.Core;
using System;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// In-run state: shows the HUD and enables the gameplay input while a run is going on.
    /// </summary>
    public class RunState : IState
    {
        // --- Private Fields ---
        private readonly HudPanel _hudPanel;
        private readonly InputController _inputController;
        private readonly Action<GameTrigger> _fireTrigger;
        private readonly Func<RunManager> InstantiateRunManager;


        // --- Ctor ---
        public RunState(HudPanel hudPanel, InputController inputController, Action<GameTrigger> fireTrigger, Func<RunManager> instantiateRunManager)
        {
            GameGuard.NotNull(hudPanel, nameof(hudPanel));
            GameGuard.NotNull(inputController, nameof(inputController));
            GameGuard.NotNull(fireTrigger, nameof(fireTrigger));
            GameGuard.NotNull(instantiateRunManager, nameof(instantiateRunManager));

            _hudPanel = hudPanel;
            _inputController = inputController;
            _fireTrigger = fireTrigger;
            InstantiateRunManager = instantiateRunManager;
        }

        // --- Public Methods ---
        public void OnEnter()
        {
            _hudPanel.Show();
            _inputController.Enable();
        }

        public void OnExit()
        {
            _inputController.Disable();
            _hudPanel.Hide();
        }

        /// <summary>
        /// Creates and starts a new run. Meant to be the action of the transition into this state when coming from Main Menu, not part of OnEnter.
        /// </summary>
        public void CreateRun()
        {
            RunManager runManager = InstantiateRunManager();
            runManager.RunEnded += OnRunEnded;
            runManager.StartRun();
        }

        // --- Private Methods ---
        // -- CallBacks --
        private void OnRunEnded()
        {
            _fireTrigger(GameTrigger.PlayerDied);
        }
    }
}
