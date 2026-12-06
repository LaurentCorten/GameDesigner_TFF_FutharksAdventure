using System;
using UnityEngine;

namespace FutharksAdventure.Game
{
    [CreateAssetMenu(fileName = "EnemyConfig", menuName = "FutharksAdventure/EnemyConfig")]
    public class EnemyConfig : ScriptableObject
    {
        [Header("Enemy")]
        [SerializeField]            private string _name;
        [SerializeField, Min(1)]    private int _difficultyTier = 1;
        [SerializeField, Min(1)]    private int _maxHealth = 5;
        [SerializeField, Min(1)]    private int _visionRange = 6;
        [SerializeField, Min(0)]    private int _attackDamage = 4;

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

        // --- Enemy ---
        public string Name => _name;
        public int DifficultyTier => _difficultyTier;
        public int MaxHealth => _maxHealth;
        public int VisionRange => _visionRange;
        public int AttackDamage => _attackDamage;

        // --- EnemyBrain Settings ---
        public int StrollForwardProbability => _strollForwardProbability;
        public int StrollEachSideProbability => _strollEachSideProbability;
        public int StrollBackwardProbability => _strollBackwardProbability;
        public int StrollStayProbability => _strollStayProbability;
        public int ChaseCloserProbability => _chaseCloserProbability;
        public int ChaseStayProbability => _chaseStayProbability;
        public int ChaseFurtherProbability => _chaseFurtherProbability;

        // --- EnemyPrefab ---
        public EntityView Prefab => _prefab;

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));
        }
    }
}
