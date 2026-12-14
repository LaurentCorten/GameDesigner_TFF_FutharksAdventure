using FutharksAdventure.Core;
using System;
using System.Collections.Generic;


namespace FutharksAdventure.Game
{
    /// <summary>
    /// Converts the Configs (ScriptableObjects) into Core DTOs, and hands out the matching prefabs on the side.
    /// </summary>
    internal static class DataMappers
    {
        public static PlayerDto ToPlayerDto(this PlayerConfig playerConfig, out EntityView playerPrefab)
        {
            GameGuard.NotNull(playerConfig, nameof(playerConfig));
            GameGuard.NotNull(playerConfig.PlayerPrefab, nameof(playerConfig.PlayerPrefab));

            playerPrefab = playerConfig.PlayerPrefab;

            return new PlayerDto(
                playerConfig.MaxHealth,
                playerConfig.Food,
                playerConfig.Hatchets,
                playerConfig.VisionRange,
                playerConfig.AttackDamage
                );
        }

        /// <summary>
        /// The asset must be named "Prefix_EnemyName": the part after the last "_" becomes the enemy name.
        /// </summary>
        /// <exception cref="ArgumentException">The asset name contains no "_".</exception>
        public static EnemyDto ToEnemyDto(this EnemyConfig enemyConfig, out EntityView enemyPrefab)
        {
            GameGuard.NotNull(enemyConfig, nameof(enemyConfig));
            GameGuard.NotNull(enemyConfig.Prefab, nameof(enemyConfig.Prefab));

            enemyPrefab = enemyConfig.Prefab;

            const string NAME_SEPARATOR = "_";
            string fileName = enemyConfig.name;
            int separatorIndex = fileName.LastIndexOf(NAME_SEPARATOR);
            if (separatorIndex == -1)
                throw new ArgumentException($"The enemy name does not seem to contain the split marker \"{NAME_SEPARATOR}\"");

            string enemyName = fileName.Substring(separatorIndex + NAME_SEPARATOR.Length);

            return new EnemyDto
                (
                    enemyName,
                    enemyConfig.DifficultyTier,
                    enemyConfig.MaxHealth,
                    enemyConfig.VisionRange,
                    enemyConfig.AttackDamage,
                    enemyConfig.ScoreValue,
                    new EnemyBrainSettings
                    (
                        enemyConfig.StrollForwardProbability,
                        enemyConfig.StrollEachSideProbability,
                        enemyConfig.StrollBackwardProbability,
                        enemyConfig.StrollStayProbability,
                        enemyConfig.ChaseCloserProbability,
                        enemyConfig.ChaseStayProbability,
                        enemyConfig.ChaseFurtherProbability
                    )
                );
        }

        public static BaseLayerDto ToBaseLayerDto(this BaseLayerConfig baseLayerConfig)
        {
            GameGuard.NotNull(baseLayerConfig, nameof(baseLayerConfig));

            return new BaseLayerDto(
                baseLayerConfig.MinRoomSize,
                baseLayerConfig.MaxRoomSize,
                baseLayerConfig.NbRoomsInLength,
                baseLayerConfig.DistanceMinEntryExit,
                baseLayerConfig.ChancesOf1x1,
                baseLayerConfig.MaxNb1x1,
                baseLayerConfig.MaxGenerationAttempts
                );
        }

        /// <summary>
        /// Builds the DTO for the given floor. Any floor >= 1 is valid: beyond the configured lists, the last one is reused.
        /// </summary>
        public static BiomeLayersDto ToBiomeLayersDto(this BiomeLayersConfig biomeLayersConfig, int floorNumber, out IReadOnlyDictionary<string, EntityView> enemyPrefabs)
        {
            GameGuard.NotNull(biomeLayersConfig, nameof(biomeLayersConfig));
            if (1 > floorNumber) throw new ArgumentOutOfRangeException(nameof(floorNumber));
            if (0 == biomeLayersConfig.WeightsByTierLists.Count)
                throw new ArgumentException("At least one floor weight list is required");

            List<EnemyDto> enemyPool = new();
            Dictionary<string, EntityView> enemyPrefabsByName = new();
            List<(int difficultyTier, int weight)> tiersWeight = new();

            foreach (EnemyConfig enemy in biomeLayersConfig.EnemyPool)
            {
                EnemyDto enemyDto = enemy.ToEnemyDto(out EntityView enemyPrefab);

                if (!enemyPrefabsByName.TryAdd(enemyDto.Name, enemyPrefab))
                    throw new ArgumentException(
                        $"Two enemies share the name \"{enemyDto.Name}\" in {biomeLayersConfig.name}",
                        nameof(biomeLayersConfig));

                enemyPool.Add(enemyDto);
            }

            int floorIndex = Math.Min(floorNumber, biomeLayersConfig.WeightsByTierLists.Count) - 1;
            WeightsByTier weightsByTier = biomeLayersConfig.WeightsByTierLists[floorIndex];

            // Tier = index in the list + 1
            for (int i = 0; i < weightsByTier.WeightsByTierList.Count; i++)
            {
                tiersWeight.Add((i + 1, weightsByTier.WeightsByTierList[i]));
            }

            enemyPrefabs = enemyPrefabsByName;

            return new BiomeLayersDto(
                biomeLayersConfig.EnemyDensity,
                biomeLayersConfig.EntryMinSpawnDistance,
                biomeLayersConfig.FloorCompletionPoints,
                enemyPool,
                tiersWeight
                );
        }
    }
}
