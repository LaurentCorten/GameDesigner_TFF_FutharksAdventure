


namespace FutharksAdventure.Core
{
    public readonly struct EnemyBrainSettings
    {
        private const int MIN_PROBABILITY = 0;
        private const int MAX_PROBABILITY = 100;

        public int StrollForwardProbability {get;}
        public int StrollLeftRightProbability {get;}
        public int StrollBackwardProbability {get;}
        public int StrollStayProbability {get;}
        public int ChaseCloserProbability {get;}
        public int ChaseStayProbability {get;}
        public int ChaseFurtherProbability { get;}

        public EnemyBrainSettings(int strollForward, int strollLeftRight, int strollBackward, int strollStay, int chaseCloser, int chaseStay, int chaseFurther)
        {
            StrollForwardProbability = Guard.InRange
                (strollForward, MIN_PROBABILITY, MAX_PROBABILITY, nameof(strollForward));
            StrollLeftRightProbability = Guard.InRange
                (strollLeftRight, MIN_PROBABILITY, MAX_PROBABILITY, nameof(strollLeftRight));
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
