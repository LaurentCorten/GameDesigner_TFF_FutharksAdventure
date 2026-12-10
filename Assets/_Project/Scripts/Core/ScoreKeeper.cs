using System;

namespace FutharksAdventure.Core
{
    public class ScoreKeeper
    {
        // --- private fields ---
        private readonly EventBus _eventBus;
        private int _floorCompletionPoints = 0;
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
            _runScore += _floorCompletionPoints;
            _eventBus.Publish(new ScoreChanged());
        }

        private void OnEnemyDied(EnemyDied evt)
        {
            _runScore += evt.Enemy.ScoreValue;
            _eventBus.Publish(new ScoreChanged());
        }

        // --- public Methods ---
        public void SetFloorCompletionPointsValue(int floorCompletionPoints)
        {
            if (0 > floorCompletionPoints)
                throw new ArgumentOutOfRangeException(nameof(floorCompletionPoints), "La valeur de score d'étage doit être plus grande ou égale à 0 !");
            _floorCompletionPoints = floorCompletionPoints;
        }

    }
}
