using System;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// Validated starting stats of the <see cref="Player"/>.
    /// </summary>
    public readonly struct PlayerDto
    {
        public int MaxHealth { get; }
        public int Food { get; }
        public int Hatchets { get; }
        public int VisionRange { get; }
        public int AttackDamage { get; }

        public PlayerDto(int maxHealth, int food, int hatchets, int visionRange, int attackDamage)
        {
            if (1 > maxHealth) throw new ArgumentOutOfRangeException(nameof(maxHealth));
            if (0 > food) throw new ArgumentOutOfRangeException(nameof(food));
            if (0 > hatchets) throw new ArgumentOutOfRangeException(nameof(hatchets));
            if (1 > visionRange) throw new ArgumentOutOfRangeException(nameof(visionRange));
            if (0 > attackDamage) throw new ArgumentOutOfRangeException(nameof(attackDamage));

            MaxHealth = maxHealth;
            Food = food;
            Hatchets = hatchets;
            VisionRange = visionRange;
            AttackDamage = attackDamage;
        }
    }
}
