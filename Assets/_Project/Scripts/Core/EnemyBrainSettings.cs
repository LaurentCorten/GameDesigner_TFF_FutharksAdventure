using System;
using System.Runtime.InteropServices;



namespace FutharksAdventure.Core
{
    public class EnemyBrainSettings
    {
        private readonly int _strollForward;
        private readonly int _strollLeftRight;
        private readonly int _strollBackward;
        private readonly int _strollStay;
        private readonly int _chaseCloser;
        private readonly int _chaseStay;
        private readonly int _chaseFurther;

        public int StrollForwardProbability => _strollForward;
        public int StrollLeftRightProbability => _strollLeftRight;
        public int StrollBackwardProbability => _strollBackward;
        public int StrollStayProbability => _strollStay;
        public int ChaseCloserProbability => _chaseCloser;
        public int ChaseStayProbability => _chaseStay;
        public int ChaseFurtherProbability => _chaseFurther;

        public EnemyBrainSettings(int strollForward, int strollLeftRight, int strollBackward, int strollStay, int chaseCloser, int chaseStay, int chaseFurther)
        {
            if (strollForward < 0 || strollForward > 100)
                throw new ArgumentOutOfRangeException(nameof(strollForward), "La valeur doit dans [0, 100]");
            if (strollLeftRight < 0 || strollLeftRight > 100)
                throw new ArgumentOutOfRangeException(nameof(strollLeftRight), "La valeur doit dans [0, 100]");
            if (strollBackward < 0 || strollBackward > 100)
                throw new ArgumentOutOfRangeException(nameof(strollBackward), "La valeur doit dans [0, 100]");
            if (strollStay < 0 || strollStay > 100)
                throw new ArgumentOutOfRangeException(nameof(strollStay), "La valeur doit dans [0, 100]");
            if (chaseCloser < 0 || chaseCloser > 100)
                throw new ArgumentOutOfRangeException(nameof(chaseCloser), "La valeur doit dans [0, 100]");
            if (chaseStay < 0 || chaseStay > 100)
                throw new ArgumentOutOfRangeException(nameof(chaseStay), "La valeur doit dans [0, 100]");
            if (chaseFurther < 0 || chaseFurther > 100)
                throw new ArgumentOutOfRangeException(nameof(chaseFurther), "La valeur doit dans [0, 100]");

            _strollForward = strollForward;
            _strollLeftRight = strollLeftRight;
            _strollBackward = strollBackward;
            _strollStay = strollStay;
            _chaseCloser = chaseCloser;
            _chaseStay = chaseStay;
            _chaseFurther = chaseFurther;
        }
    }
}
