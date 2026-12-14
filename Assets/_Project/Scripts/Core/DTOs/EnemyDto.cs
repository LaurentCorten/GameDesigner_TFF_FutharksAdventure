using System;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// Validated data needed to create an <see cref="Enemy"/>.
    /// </summary>
    public readonly struct EnemyDto
    {
        public string Name { get; }
        public int DifficultyTier { get; }
        public int MaxHealth { get; }
        public int VisionRange { get; }
        public int AttackDamage { get; }
        public int ScoreValue { get; }

        public EnemyBrainSettings EnemyBrainSettings { get; }

        public EnemyDto(string name, int difficultyTier, int maxHealth, int visionRange, int attackDamage, int scoreValue, EnemyBrainSettings enemyBrainSettings)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));
            if (1 > difficultyTier) throw new ArgumentOutOfRangeException(nameof(difficultyTier));
            if (1 > maxHealth) throw new ArgumentOutOfRangeException(nameof(maxHealth));
            if (1 > visionRange) throw new ArgumentOutOfRangeException(nameof(visionRange));
            if (0 > attackDamage) throw new ArgumentOutOfRangeException(nameof(attackDamage));
            if (0 > scoreValue) throw new ArgumentOutOfRangeException(nameof(scoreValue));


            Name = name;
            DifficultyTier = difficultyTier;
            MaxHealth = maxHealth;
            VisionRange = visionRange;
            AttackDamage = attackDamage;
            ScoreValue = scoreValue;

            EnemyBrainSettings = enemyBrainSettings;
        }
    }
}
