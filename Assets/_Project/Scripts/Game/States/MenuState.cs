using FutharksAdventure.Core;
using System;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// Main menu state: shows the menu and turns its requests into a new run or quitting the app.
    /// </summary>
    public class MenuState : IState
    {
        private readonly MenuPanel _menuPanel;
        private readonly Action _quitGame;
        private readonly Action<GameTrigger> _fireTrigger;

        public MenuState(MenuPanel menuPanel, Action quitGame, Action<GameTrigger> fireTrigger)
        {
            GameGuard.NotNull(menuPanel, nameof(menuPanel));
            GameGuard.NotNull(quitGame, nameof(quitGame));
            GameGuard.NotNull(fireTrigger, nameof(fireTrigger));

            _menuPanel = menuPanel;
            _quitGame = quitGame;
            _fireTrigger = fireTrigger;
        }

        public void OnEnter()
        {
            _menuPanel.NewRunRequested += OnNewRunRequested;
            _menuPanel.QuitRequested += OnQuitRequested;

            _menuPanel.Show();
        }

        public void OnExit()
        {
            _menuPanel.Hide();

            _menuPanel.NewRunRequested -= OnNewRunRequested;
            _menuPanel.QuitRequested -= OnQuitRequested;
        }

        private void OnNewRunRequested()
        {
            _fireTrigger(GameTrigger.NewRun);
        }

        private void OnQuitRequested()
        {
            _quitGame();
        }
    }
}
