using System;
using System.Collections.Generic;
using System.Linq;



namespace FutharksAdventure.Core
{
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
        /// Chaque palier listé : poids >= 0 et au moins un ennemi dans le pool.
        /// Le total des poids doit être > 0.
        /// L'unicité des paliers est garantie par le mapper (palier = index + 1).
        /// </summary>
        private static void CheckTiersWeightContentValidity(List<(int difficultyTier, int weight)> tiersWeight, List<EnemyDto> enemyPool)
        {
            if (0 == tiersWeight.Count)
                throw new ArgumentException("Il faut au moins 1 palier dans la liste", nameof(tiersWeight));

            // Paliers disponibles dans le pool, rangés une seule fois.
            HashSet<int> availableTiers = new();
            foreach (EnemyDto enemy in enemyPool)
                availableTiers.Add(enemy.DifficultyTier);

            int totalWeight = 0;

            foreach ((int difficultyTier, int weight) in tiersWeight)
            {
                if (0 > weight)
                    throw new ArgumentOutOfRangeException(nameof(tiersWeight), weight, $"Le palier {difficultyTier} a un poids négatif");

                if (!availableTiers.Contains(difficultyTier))
                    throw new ArgumentException($"Le palier {difficultyTier} n'a pas d'ennemi associé", nameof(tiersWeight));

                totalWeight += weight;
            }

            if (0 >= totalWeight)
                throw new ArgumentException("Au moins 1 palier doit avoir un poids > 0", nameof(tiersWeight));
        }
    }
}
