using FutharksAdventure.Core;
using System;

namespace FutharksAdventure.Game
{
    public class RunState : IState
    {
        // --- Private Fields ---
        private readonly HudPanel _hudPanel;
        private readonly InputController _inputController;
        private readonly Action<GameTrigger> _fireTrigger;
        private readonly Func<RunManager> _instantiateRunManager;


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
            _instantiateRunManager = instantiateRunManager;
        }

        // --- public Methods ---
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

        public void CreateRun() 
        {
            RunManager runManager = _instantiateRunManager();
            runManager.RunEnded += OnRunEnded;
            runManager.StartRun();
        }

        private void OnRunEnded()
        {
            _fireTrigger(GameTrigger.PlayerDied);
        }
    }
}
