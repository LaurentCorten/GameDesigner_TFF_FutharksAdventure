using FutharksAdventure.Core;
using TMPro;
using UnityEngine;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// HUD of the run score, refreshed on each ScoreChanged.
    /// </summary>
    public class ScoreDisplay : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _scoreCounter;

        private EventBus _eventBus;
        private ScoreKeeper _scoreKeeper;


        public void Init(EventBus eventBus, ScoreKeeper scoreKeeper)
        {
            GameGuard.NotNull(_scoreCounter, nameof(_scoreCounter));
            GameGuard.NotNull(eventBus, nameof(eventBus));
            GameGuard.NotNull(scoreKeeper, nameof(scoreKeeper));

            _eventBus?.Unsubscribe<ScoreChanged>(OnScoreChanged);

            _eventBus = eventBus;
            _scoreKeeper = scoreKeeper;

            _eventBus.Subscribe<ScoreChanged>(OnScoreChanged);

            UpdateScoreDisplay();
        }

        private void OnDestroy() => _eventBus?.Unsubscribe<ScoreChanged>(OnScoreChanged);

        private void UpdateScoreDisplay() => _scoreCounter.text = _scoreKeeper.RunScore.ToString();

        private void OnScoreChanged(ScoreChanged evt) => UpdateScoreDisplay();
    }
}
