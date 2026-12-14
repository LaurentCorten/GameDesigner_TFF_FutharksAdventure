using System;
using System.Collections.Generic;

namespace FutharksAdventure.Core
{
    /// <summary>
    /// Weighted random selection ("roulette wheel"):
    /// the higher an option's weight, the more likely it is to be picked.
    /// </summary>
    public static class WeightedRandom
    {
        /// <summary>
        /// Picks one option according to its weight.
        /// Returns false (result = default) if the list is empty or all weights are 0.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">A weight is negative.</exception>
        public static bool TryPick<T>(IReadOnlyList<(T Item, int Weight)> options, Random random, out T result)
        {
            Guard.NotNull(options, nameof(options));
            Guard.NotNull(random, nameof(random));

            // 1. Check the weights and compute the total
            int total = 0;
            foreach (var option in options)
            {
                if (option.Weight < 0)
                    throw new ArgumentOutOfRangeException(nameof(options), "A weight cannot be negative");
                total += option.Weight;
            }

            result = default;
            if (total == 0) return false;

            // 2. Roll a number between 0 and total - 1
            int roll = random.Next(total);

            // 3. Walk the options: each one "consumes" its share of the roll
            foreach (var option in options)
            {
                if (roll < option.Weight)
                {
                    result = option.Item;
                    return true;
                }
                roll -= option.Weight;
            }

            // Impossible if the total is right: reveals a bug
            throw new InvalidOperationException("The roll exceeded the total weight");
        }
    }
}