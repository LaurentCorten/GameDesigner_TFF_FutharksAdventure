using FutharksAdventure.Core;
using TMPro;
using UnityEngine;

namespace FutharksAdventure.Game
{
    public class ScoreDisplay : MonoBehaviour
    {
        // --- Serialize Fields ---
        [SerializeField] private TextMeshProUGUI _scoreCounter;

        // --- private Fields ---
        private EventBus _eventBus;
        private ScoreKeeper _scoreKeeper;


        // --- Ctor ---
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

        // --- LifeCycle ---
        private void OnDestroy() => _eventBus?.Unsubscribe<ScoreChanged>(OnScoreChanged);

        // --- private Methods ---
        private void OnScoreChanged(ScoreChanged evt) => UpdateScoreDisplay();

        private void UpdateScoreDisplay() => _scoreCounter.text = _scoreKeeper.RunScore.ToString();
    }
}
