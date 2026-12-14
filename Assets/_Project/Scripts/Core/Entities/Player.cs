using System;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// The creature controlled by the player, with the food and hatchet resources.
    /// </summary>
    public class Player : Creature
    {

        public int Food { get; private set; }
        public int Hatchets { get; private set; }

        public Player(int maxHealth, int food, int hatchets, int visionRange, int atkDmg) : base(maxHealth, visionRange, atkDmg)
        {
            if (food < 0) throw new ArgumentOutOfRangeException(nameof(food));
            if (hatchets < 0) throw new ArgumentOutOfRangeException(nameof(hatchets));

            Food = food;
            Hatchets = hatchets;
        }

        public bool TryConsumeFood()
        {
            if (Food <= 0) return false;

            Food--;
            return true;
        }

        /// <exception cref="InvalidOperationException">No hatchet left: a throw should never have been accepted.</exception>
        public void ConsumeHatchet()
        {
            if (Hatchets <= 0) throw new InvalidOperationException("No hatchet left to consume");

            Hatchets--;
        }
    }
}
