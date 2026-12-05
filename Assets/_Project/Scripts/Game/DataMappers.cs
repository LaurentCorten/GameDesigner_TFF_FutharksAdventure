using System;
using FutharksAdventure.Core;


namespace FutharksAdventure.Game
{
    internal static class DataMappers
    {
        public static bool TryExtractDataFromEnemyConfig(EnemyConfig enemyConfig, out Enemy enemy, out EnemyBrainSettings enemyBrainSettings, out EntityView enemyPrefab)
        {
            if (enemyConfig == null) throw new ArgumentNullException(nameof(enemyConfig));

            enemyBrainSettings = new EnemyBrainSettings
                (
                    enemyConfig.StrollForwardProbability,
                    enemyConfig.StrollEachSideProbability,
                    enemyConfig.StrollBackwardProbability,
                    enemyConfig.StrollStayProbability,
                    enemyConfig.ChaseCloserProbability,
                    enemyConfig.ChaseStayProbability,
                    enemyConfig.ChaseFurtherProbability
                );

            enemy = new Enemy
                (
                    enemyConfig.Name,
                    enemyConfig.MaxHealth,
                    enemyConfig.VisionRange,
                    enemyConfig.AttackDamage
                );

            enemyPrefab = enemyConfig.Prefab;

            return true;
        }

        public static BaseLayerDto ToBaseLayerDto(this BaseLayerConfig baseLayerConfig)
        {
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
