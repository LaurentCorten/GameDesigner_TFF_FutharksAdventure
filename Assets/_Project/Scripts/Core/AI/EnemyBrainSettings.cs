


namespace FutharksAdventure.Core
{
    /// <summary>
    /// Movement probabilities (0-100) of an enemy. They are used as relative weights, so totals do not need to reach 100.
    /// Stroll values are relative to the enemy's heading; chase values to its distance to the player.
    /// </summary>
    public readonly struct EnemyBrainSettings
    {
        private const int MIN_PROBABILITY = 0;
        private const int MAX_PROBABILITY = 100;

        public int StrollForwardProbability { get; }
        public int StrollEachSideProbability { get; }
        public int StrollBackwardProbability { get; }
        public int StrollStayProbability { get; }
        public int ChaseCloserProbability { get; }
        public int ChaseStayProbability { get; }
        public int ChaseFurtherProbability { get; }

        public EnemyBrainSettings(int strollForward, int strollEachSide, int strollBackward, int strollStay, int chaseCloser, int chaseStay, int chaseFurther)
        {
            StrollForwardProbability = Guard.InRange
                (strollForward, MIN_PROBABILITY, MAX_PROBABILITY, nameof(strollForward));
            StrollEachSideProbability = Guard.InRange
                (strollEachSide, MIN_PROBABILITY, MAX_PROBABILITY, nameof(strollEachSide));
            StrollBackwardProbability = Guard.InRange
                (strollBackward, MIN_PROBABILITY, MAX_PROBABILITY, nameof(strollBackward));
            StrollStayProbability = Guard.InRange
                (strollStay, MIN_PROBABILITY, MAX_PROBABILITY, nameof(strollStay));
            ChaseCloserProbability = Guard.InRange
                (chaseCloser, MIN_PROBABILITY, MAX_PROBABILITY, nameof(chaseCloser));
            ChaseStayProbability = Guard.InRange
                (chaseStay, MIN_PROBABILITY, MAX_PROBABILITY, nameof(chaseStay));
            ChaseFurtherProbability = Guard.InRange
                (chaseFurther, MIN_PROBABILITY, MAX_PROBABILITY, nameof(chaseFurther));
        }
    }
}
