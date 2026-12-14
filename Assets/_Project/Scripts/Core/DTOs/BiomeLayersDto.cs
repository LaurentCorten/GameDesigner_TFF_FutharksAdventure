using System;
using System.Collections.Generic;
using System.Linq;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// Validated biome settings for one floor: enemy density, enemy pool and difficulty tier weights.
    /// </summary>
    public readonly struct BiomeLayersDto
    {
        private const int MIN_DENSITY = 0;
        private const int MAX_DENSITY = 100;

        public int EnemyDensity { get; }
        public int EntryMinSpawnDistance { get; }
        public int FloorCompletionPoints { get; }
        public IReadOnlyList<EnemyDto> EnemyPool { get; }
        public IReadOnlyList<(int difficultyTier, int weight)> TiersWeight { get; }

        public BiomeLayersDto(int enemyDensity, int entryMinSpawnDistance, int floorCompletionPoints, List<EnemyDto> enemyPool, List<(int difficultyTier, int weight)> tiersWeight)
        {
            Guard.InRange(enemyDensity, MIN_DENSITY, MAX_DENSITY, nameof(enemyDensity));
            if (1 > entryMinSpawnDistance) throw new ArgumentOutOfRangeException(nameof(entryMinSpawnDistance));
            if (0 > floorCompletionPoints) throw new ArgumentOutOfRangeException(nameof(floorCompletionPoints));
            Guard.NotNull(enemyPool, nameof(enemyPool));
            Guard.NotNull(tiersWeight, nameof(tiersWeight));
            CheckTiersWeightContentValidity(tiersWeight, enemyPool);

            EnemyDensity = enemyDensity;
            EntryMinSpawnDistance = entryMinSpawnDistance;
            FloorCompletionPoints = floorCompletionPoints;
            EnemyPool = enemyPool.ToList();
            TiersWeight = tiersWeight.ToList();
        }

        /// <summary>
        /// Each listed tier must have a weight >= 0 and at least one enemy in the pool, and the total weight must be > 0.
        /// Tier uniqueness is guaranteed by the mapper (tier = index + 1).
        /// </summary>
        private static void CheckTiersWeightContentValidity(List<(int difficultyTier, int weight)> tiersWeight, List<EnemyDto> enemyPool)
        {
            if (0 == tiersWeight.Count)
                throw new ArgumentException("At least one tier is required", nameof(tiersWeight));

            // Tiers that have at least one enemy
            HashSet<int> availableTiers = new();
            foreach (EnemyDto enemy in enemyPool)
                availableTiers.Add(enemy.DifficultyTier);

            int totalWeight = 0;

            // Check each tier and sum the weights
            foreach ((int difficultyTier, int weight) in tiersWeight)
            {
                if (0 > weight)
                    throw new ArgumentOutOfRangeException(nameof(tiersWeight), weight, $"Tier {difficultyTier} has a negative weight");

                if (!availableTiers.Contains(difficultyTier))
                    throw new ArgumentException($"Tier {difficultyTier} has no enemy in the pool", nameof(tiersWeight));

                totalWeight += weight;
            }

            if (0 >= totalWeight)
                throw new ArgumentException("At least one tier must have a weight > 0", nameof(tiersWeight));
        }
    }
}
