using System;


namespace FutharksAdventure.Core
{
    public class Enemy : Creature
    {
        public string Name { get; }

        public Enemy(string name, int maxHealth, int visionRange, int atkDmg) : base(maxHealth, visionRange, atkDmg)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));

            Name = name;
        }
    }
}
