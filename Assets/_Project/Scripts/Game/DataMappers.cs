using System;
using FutharksAdventure.Core;
using System.Collections.Generic;


namespace FutharksAdventure.Game
{
    internal static class DataMappers
    {
        public static BiomeLayersDto ToBiomeLayersDto(this BiomeLayersConfig biomeLayersConfig, int floorNumber, out IReadOnlyList<EntityView> enemyPrefabs)
        {
            GameGuard.NotNull(biomeLayersConfig, nameof(biomeLayersConfig));
            if (1 > floorNumber) throw new ArgumentOutOfRangeException(nameof(floorNumber));

            List<EnemyDto> enemyPool = new();
            List<EntityView> enemyViews = new();
            List<(int difficultyTier, int weight)> tiersWeight = new();

            foreach (EnemyConfig enemy in biomeLayersConfig.EnemyPool)
            {
                EntityView enemyPrefab;
                EnemyDto enemyDto = enemy.ToEnemyDto(out enemyPrefab);

                enemyPool.Add(enemyDto);
                enemyViews.Add(enemyPrefab);
            }

            FloorTiersWeight TiersWeights = biomeLayersConfig.AllFloorsTiersWeightsLists[floorNumber-1];
            foreach (TierWeightCouple item in TiersWeights.OneFloorTiersWeightCouples)
            {
                tiersWeight.Add((item.DifficultyTier, item.Weight));
            }

            enemyPrefabs = enemyViews;
            
            return new BiomeLayersDto(
                biomeLayersConfig.EnemyDensity,
                biomeLayersConfig.EntryMinSpawnDistance,
                enemyPool,
                tiersWeight
                );
        }

        public static PlayerDto ToPlayerDto (this PlayerConfig playerConfig)
        {
            GameGuard.NotNull(playerConfig, nameof(playerConfig));

            return new PlayerDto(
                playerConfig.MaxHealth,
                playerConfig.Food,
                playerConfig.Hatchets,
                playerConfig.VisionRange,
                playerConfig.AttackDamage
                );
        }


        public static EnemyDto ToEnemyDto (this EnemyConfig enemyConfig, out EntityView enemyPrefab)
        {
            GameGuard.NotNull(enemyConfig,nameof(enemyConfig));

            enemyPrefab = enemyConfig.Prefab;

            return new EnemyDto
                (
                    enemyConfig.Name,
                    enemyConfig.DifficultyTier,
                    enemyConfig.MaxHealth,
                    enemyConfig.VisionRange,
                    enemyConfig.AttackDamage,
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
    }
}
