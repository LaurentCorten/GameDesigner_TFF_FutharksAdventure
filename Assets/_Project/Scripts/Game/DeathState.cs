using FutharksAdventure.Core;
using System;
using UnityEngine;

namespace FutharksAdventure.Game
{
    public class DeathState : IState
    {
        private readonly DeathPanel _deathPanel;
        private readonly RunResultHolder _runResultHolder;
        private readonly Action<GameTrigger> _fireTrigger;

        public DeathState(DeathPanel deathPanel, RunResultHolder runResultHolder, Action<GameTrigger> fireTrigger)
        {
            GameGuard.NotNull(deathPanel, nameof(deathPanel));
            GameGuard.NotNull(runResultHolder, nameof(runResultHolder));
            GameGuard.NotNull(fireTrigger, nameof(fireTrigger));

            _deathPanel = deathPanel;
            _runResultHolder = runResultHolder;
            _fireTrigger = fireTrigger;
        }

        public void OnEnter()
        {
            _deathPanel.BackToMenuRequested += OnBackToMenuRequested;
            _deathPanel.FillResultsIn(_runResultHolder.RunResult);
            _deathPanel.Show();
        }

        public void OnExit()
        {
            _deathPanel.Hide();
            _deathPanel.BackToMenuRequested -= OnBackToMenuRequested;
        }

        private void OnBackToMenuRequested()
        {
            _fireTrigger(GameTrigger.BackToMenu);
        }
    }
}
