using System;


namespace FutharksAdventure.Core
{
    /// <summary>
    /// Hostile creature controlled by an <see cref="EnemyBrain"/>.
    /// </summary>
    public class Enemy : Creature
    {
        public string Name { get; }
        public int DifficultyTier { get; }
        public int ScoreValue { get; }

        public Enemy(string name, int difficultyTier, int maxHealth, int visionRange, int atkDmg, int scoreValue) : base(maxHealth, visionRange, atkDmg)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));
            if (1 > difficultyTier) throw new ArgumentOutOfRangeException(nameof(difficultyTier));
            if (0 > scoreValue) throw new ArgumentOutOfRangeException(nameof(scoreValue));

            Name = name;
            DifficultyTier = difficultyTier;
            ScoreValue = scoreValue;
        }
    }
}
