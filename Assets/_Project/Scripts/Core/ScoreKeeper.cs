using System;

namespace FutharksAdventure.Core
{
    public class ScoreKeeper
    {
        // --- private fields ---
        private EventBus _eventBus;
        private int _floorValue;
        private int _runScore = 0;


        // --- Properties
        public int RunScore => _runScore;

        // --- Ctor ---
        public ScoreKeeper(EventBus eventBus)
        {
            Guard.NotNull(eventBus, nameof(eventBus));
            _eventBus = eventBus;

            _eventBus.Subscribe<FloorCompleted>(OnFloorCompleted);
            _eventBus.Subscribe<EnemyDied>(OnEnemyDied);
        }

        // --- private Methods ---
        private void OnFloorCompleted(FloorCompleted evt)
        {
            _runScore += _floorValue;
            _eventBus?.Publish(new ScoreChanged());
        }

        private void OnEnemyDied(EnemyDied evt)
        {
            _runScore += evt.Enemy.ScoreValue;
            _eventBus?.Publish(new ScoreChanged());
        }

        // --- public Methods ---
        public void SetFloorCompletionPointsValue(int floorValue)
        {
            if (0 > floorValue)
                throw new ArgumentOutOfRangeException(nameof(floorValue), "La valeur de score d'étage doit être plus grande que 0 !");
            _floorValue = floorValue;
        }

    }
}
