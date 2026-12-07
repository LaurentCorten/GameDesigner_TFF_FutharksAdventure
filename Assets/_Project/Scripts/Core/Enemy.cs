using System;


namespace FutharksAdventure.Core
{
    public class Enemy : Creature
    {
        public string Name { get; }
        public int DifficultyTier { get; }

        public Enemy(string name, int difficultyTier, int maxHealth, int visionRange, int atkDmg) : base(maxHealth, visionRange, atkDmg)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));
            if (difficultyTier < 1) throw new ArgumentOutOfRangeException(nameof(difficultyTier));

            Name = name;
            DifficultyTier = difficultyTier;
        }
    }
}
