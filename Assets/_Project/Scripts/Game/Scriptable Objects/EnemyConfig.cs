using System;
using UnityEngine;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// All the data of one enemy type: stats, brain settings and prefab. The asset must be named "EnemyConfig_EnemyName".
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyConfig", menuName = "FutharksAdventure/EnemyConfig")]
    public class EnemyConfig : ScriptableObject
    {
        [Header("Enemy")]
        [SerializeField, Min(1)] private int _difficultyTier = 1;
        [SerializeField, Min(1)] private int _maxHealth = 5;
        [SerializeField, Min(1)] private int _visionRange = 6;
        [SerializeField, Min(0)] private int _attackDamage = 4;
        [SerializeField, Min(0)] private int _scoreValue = 34;

        [Header("EnemyBrain Settings")]
        [SerializeField, Range(0, 100)] private int _strollForwardProbability;
        [SerializeField, Range(0, 100)] private int _strollEachSideProbability;
        [SerializeField, Range(0, 100)] private int _strollBackwardProbability;
        [SerializeField, Range(0, 100)] private int _strollStayProbability;
        [SerializeField, Range(0, 100)] private int _chaseCloserProbability;
        [SerializeField, Range(0, 100)] private int _chaseStayProbability;
        [SerializeField, Range(0, 100)] private int _chaseFurtherProbability;

        [Header("Enemy Prefab")]
        [SerializeField] private EntityView _prefab;

        // --- Properties ---
        // -- Enemy --
        public int DifficultyTier => _difficultyTier;
        public int MaxHealth => _maxHealth;
        public int VisionRange => _visionRange;
        public int AttackDamage => _attackDamage;
        public int ScoreValue => _scoreValue;

        // -- EnemyBrain Settings --
        public int StrollForwardProbability => _strollForwardProbability;
        public int StrollEachSideProbability => _strollEachSideProbability;
        public int StrollBackwardProbability => _strollBackwardProbability;
        public int StrollStayProbability => _strollStayProbability;
        public int ChaseCloserProbability => _chaseCloserProbability;
        public int ChaseStayProbability => _chaseStayProbability;
        public int ChaseFurtherProbability => _chaseFurtherProbability;

        // -- Prefab --
        public EntityView Prefab => _prefab;

        // --- Life Cycle ---

        private void OnValidate() => ConfigValidator.TryMap(this, () => this.ToEnemyDto(out _));
    }
}
