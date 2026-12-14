using System;

namespace FutharksAdventure.Core
{
    /// <summary>
    /// Keeps the score of the current run: enemy kills and completed floors (the floor of death gives nothing).
    /// </summary>
    public class ScoreKeeper
    {
        // --- Private Fields ---
        private int _floorCompletionPoints = 0;
        private int _runScore = 0;
        private readonly EventBus _eventBus;


        // --- Properties ---
        public int RunScore => _runScore;

        // --- Ctor ---
        public ScoreKeeper(EventBus eventBus)
        {
            Guard.NotNull(eventBus, nameof(eventBus));
            _eventBus = eventBus;

            _eventBus.Subscribe<FloorCompleted>(OnFloorCompleted);
            _eventBus.Subscribe<EnemyDied>(OnEnemyDied);
        }


        // --- Public Methods ---

        /// <summary>
        /// Points given by the next completed floor. Set again each time a floor is built.
        /// </summary>
        public void SetFloorCompletionPointsValue(int floorCompletionPoints)
        {
            if (0 > floorCompletionPoints)
                throw new ArgumentOutOfRangeException(nameof(floorCompletionPoints), "The floor score value must be greater than or equal to 0!");
            _floorCompletionPoints = floorCompletionPoints;
        }

        // --- Private Methods ---
        // -- CallBacks --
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

    }
}
