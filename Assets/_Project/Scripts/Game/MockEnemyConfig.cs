using UnityEngine;

namespace FutharksAdventure.Game
{
    [CreateAssetMenu(fileName = "MockEnemyConfig", menuName = "FutharksAdventure/MockEnemyConfig")]
    public class MockEnemyConfig : ScriptableObject
    {
        [Header("Enemy")]
        [SerializeField, Min(1)] private int _maxHealth = 5;
        [SerializeField, Min(1)] private int _visionRange = 6;
        [SerializeField, Min(0)] private int _attackDamage = 4;

        [Header("Enemy Brain")]
        [SerializeField, Range(0, 100)] private int _strollForwardProbability;
        [SerializeField, Range(0, 100)] private int _strollEachSideProbability;
        [SerializeField, Range(0, 100)] private int _strollBackwardProbability;
        [SerializeField, Range(0, 100)] private int _strollStayProbability;
        [SerializeField, Range(0, 100)] private int _chaseCloserProbability;
        [SerializeField, Range(0, 100)] private int _chaseStayProbability;
        [SerializeField, Range(0, 100)] private int _chaseFurtherProbability;

        public int MaxHealth => _maxHealth;
        public int VisionRange => _visionRange;
        public int AttackDamage => _attackDamage;

        public int StrollForwardProbability => _strollForwardProbability;
        public int StrollEachSideProbability => _strollEachSideProbability;
        public int StrollBackwardProbability => _strollBackwardProbability;
        public int StrollStayProbability => _strollStayProbability;
        public int ChaseCloserProbability => _chaseCloserProbability;
        public int ChaseStayProbability => _chaseStayProbability;
        public int ChaseFurtherProbability => _chaseFurtherProbability;
    }
}
