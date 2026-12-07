using System;
using FutharksAdventure.Core;
using System.Collections.Generic;


namespace FutharksAdventure.Game
{
    internal static class DataMappers
    {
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

            string separator = "_";
            int separatorIndex = enemyConfig.name.LastIndexOf("_");
            if (separatorIndex == -1)
                throw new ArgumentOutOfRangeException(nameof(separatorIndex), $"Il semble que le nom du monstre ne contienne pas le marqueur de split \"{separator}\"");

            string enemyName = enemyConfig.name.Substring(separatorIndex + separator.Length);

            return new EnemyDto
                (
                    enemyName,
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

        // TEMPORARY! : TiersWeights non protégé et valide uniquement pour le config hardcodée du proto !
        public static BiomeLayersDto ToBiomeLayersDto(this BiomeLayersConfig biomeLayersConfig, int floorNumber, out IReadOnlyDictionary<string, EntityView> enemyPrefabs)
        {
            GameGuard.NotNull(biomeLayersConfig, nameof(biomeLayersConfig));
            if (1 > floorNumber) throw new ArgumentOutOfRangeException(nameof(floorNumber));

            List<EnemyDto> enemyPool = new();
            Dictionary<string, EntityView> enemyPrefabsByName = new();
            List<(int difficultyTier, int weight)> tiersWeight = new();

            foreach (EnemyConfig enemy in biomeLayersConfig.EnemyPool)
            {
                EnemyDto enemyDto = enemy.ToEnemyDto(out EntityView enemyPrefab);

                if (!enemyPrefabsByName.TryAdd(enemyDto.Name, enemyPrefab))
                    throw new ArgumentException(
                        $"Deux ennemis portent le nom « {enemyDto.Name} » dans {biomeLayersConfig.name}",
                        nameof(biomeLayersConfig));

                enemyPool.Add(enemyDto);
            }

            //! Attention ! Peut planter si floorNumber dépasse le nombre prévu d'étages !
            FloorTiersWeight tiersWeights = biomeLayersConfig.AllFloorsTiersWeightsLists[floorNumber-1];
            foreach (TierWeightCouple item in tiersWeights.OneFloorTiersWeightCouples)
            {
                tiersWeight.Add((item.DifficultyTier, item.Weight));
            }

            enemyPrefabs = enemyPrefabsByName;
            
            return new BiomeLayersDto(
                biomeLayersConfig.EnemyDensity,
                biomeLayersConfig.EntryMinSpawnDistance,
                enemyPool,
                tiersWeight
                );
        }
    }
}
