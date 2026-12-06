using System;
using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    public readonly struct BiomeLayersDto
    {
        private const int MIN_DENSITY = 0;
        private const int MAX_DENSITY = 100;

        public int EnemyDensity { get; }
        public int EntryMinSpawnDistance { get; }
        public List<EnemyDto> EnemyPool { get; }
        public List<(int difficultyTier, int weight)> TiersWeight { get; }

        public BiomeLayersDto(int enemyDensity, int entryMinSpawnDistance, List<EnemyDto> enemyPool, List<(int difficultyTier, int weight)> tiersWeight)
        {
            Guard.InRange(enemyDensity, MIN_DENSITY, MAX_DENSITY, nameof(enemyDensity));
            if (1 > entryMinSpawnDistance) throw new ArgumentOutOfRangeException(nameof(entryMinSpawnDistance));
            Guard.NotNull(enemyPool, nameof(enemyPool));
            Guard.NotNull(tiersWeight, nameof(tiersWeight));
            CheckTiersWeightContentValidity(tiersWeight, enemyPool);

            EnemyDensity = enemyDensity;
            EntryMinSpawnDistance = entryMinSpawnDistance;
            EnemyPool = enemyPool;
            TiersWeight = tiersWeight;
        }

        private static void CheckTiersWeightContentValidity(List<(int difficultyTier, int weight)> tiersWeight, List<EnemyDto> enemyPool)
        {
            int totalWeight = 0;
            List<int> presentTiers = new();

            if (0 >= tiersWeight.Count)
                throw new ArgumentException("Il faut au moins 1 item dans la liste", nameof(tiersWeight));


            foreach ((int difficultyTier, int weight) item in tiersWeight)
            {
                if (0 > item.weight) throw new ArgumentOutOfRangeException("Un des items de la liste à un weight négatif !");
                totalWeight += item.weight;

                presentTiers.Add(item.difficultyTier);
            }

            if (0 >= totalWeight)
                throw new ArgumentException("Au moins 1 des items de la liste doit avoir weight > 0", nameof(tiersWeight));

            foreach (var tier in presentTiers)
            {
                bool isTierRepresented = false;
                foreach (var enemy in enemyPool)
                {
                    if (tier == enemy.DifficultyTier)
                    {
                        isTierRepresented = true; 
                    }
                }
                if (!isTierRepresented) throw new ArgumentException($"Le Tier {tier} n'a pas d'ennemi associé");
            }
        }
    }
}
