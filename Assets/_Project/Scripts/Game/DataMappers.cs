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
            GameGuard.NotNull(enemyConfig.Prefab, nameof(enemyConfig.Prefab));

            enemyPrefab = enemyConfig.Prefab;

            const string NAME_SEPARATOR = "_";
            string fileName = enemyConfig.name;
            int separatorIndex = fileName.LastIndexOf(NAME_SEPARATOR);
            if (separatorIndex == -1)
                throw new ArgumentOutOfRangeException(nameof(separatorIndex), $"Il semble que le nom du monstre ne contienne pas le marqueur de split \"{NAME_SEPARATOR}\"");

            string enemyName = fileName.Substring(separatorIndex + NAME_SEPARATOR.Length);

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

        public static BiomeLayersDto ToBiomeLayersDto(this BiomeLayersConfig biomeLayersConfig, int floorNumber, out IReadOnlyDictionary<string, EntityView> enemyPrefabs)
        {
            GameGuard.NotNull(biomeLayersConfig, nameof(biomeLayersConfig));
            if (1 > floorNumber) throw new ArgumentOutOfRangeException(nameof(floorNumber));
            if (0 == biomeLayersConfig.AllFloorsTiersWeightsLists.Count)
                throw new ArgumentException("Il faut au moins une liste de poids d'étage", nameof(biomeLayersConfig));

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

            // TEMPORARY! : TiersWeights valide uniquement pour le config hardcodée du proto !
            int floorIndex = Math.Min(floorNumber, biomeLayersConfig.AllFloorsTiersWeightsLists.Count) - 1;
            FloorTiersWeight tiersWeights = biomeLayersConfig.AllFloorsTiersWeightsLists[floorIndex];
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
