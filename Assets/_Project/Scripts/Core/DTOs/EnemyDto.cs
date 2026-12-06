using System;



namespace FutharksAdventure.Core
{
    public readonly struct EnemyDto
    {
        private const int MIN_PROBABILITY = 0;
        private const int MAX_PROBABILITY = 100;

        // --- Enemy ---
        public string Name {get;}
        public int DifficultyTier {get;}
        public int MaxHealth {get;}
        public int VisionRange {get;}
        public int AttackDamage { get; }

        public EnemyBrainSettings EnemyBrainSettings { get; }

        // ctor
        public EnemyDto(string name, int difficultyTier, int maxHealth, int visionRange, int attackDamage, EnemyBrainSettings enemyBrainSettings)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));
            if (1 > difficultyTier) throw new ArgumentOutOfRangeException(nameof(difficultyTier));
            if (1 > maxHealth) throw new ArgumentOutOfRangeException(nameof(maxHealth));
            if (1 > visionRange) throw new ArgumentOutOfRangeException(nameof(visionRange));
            if (0 > attackDamage) throw new ArgumentOutOfRangeException(nameof(attackDamage));


            Name = name;
            DifficultyTier = difficultyTier;
            MaxHealth = maxHealth;
            VisionRange = visionRange;
            AttackDamage = attackDamage;

            EnemyBrainSettings = enemyBrainSettings;
        }
    }
}
