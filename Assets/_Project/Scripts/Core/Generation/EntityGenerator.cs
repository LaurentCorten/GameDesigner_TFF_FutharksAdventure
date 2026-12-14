using System;
using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// Populates a floor: places the player on the entry, then creates, places and wires the enemies.
    /// A new instance is created for each floor.
    /// </summary>
    public class EntityGenerator
    {
        private readonly FloorData _floorData;
        private readonly BiomeLayersDto _biomeLayersDto;
        private readonly Random _random;
        private readonly OccupancyMap _occupancyMap;
        private readonly IntentResolver _intentResolver;

        public EntityGenerator(FloorData floorData, OccupancyMap occupancyMap, IntentResolver intentResolver, Random random, BiomeLayersDto biomeLayersDto)
        {
            Guard.NotNull(floorData.FloorGrid, nameof(floorData));
            Guard.NotNull(occupancyMap, nameof(occupancyMap));
            Guard.NotNull(intentResolver, nameof(intentResolver));
            Guard.NotNull(random, nameof(random));
            Guard.NotNull(biomeLayersDto.EnemyPool, nameof(biomeLayersDto));

            _floorData = floorData;
            _occupancyMap = occupancyMap;
            _intentResolver = intentResolver;
            _random = random;
            _biomeLayersDto = biomeLayersDto;
        }

        public static Player CreatePlayer(PlayerDto playerDto)
        {
            return new Player(
                playerDto.MaxHealth,
                playerDto.Food,
                playerDto.Hatchets,
                playerDto.VisionRange,
                playerDto.AttackDamage
                );
        }

        public void PlacePlayer(Player player)
        {
            Guard.NotNull(player, nameof(player));

            _occupancyMap.Place(player, _floorData.FloorGrid.GetEntryPosition());
        }

        /// <summary>
        /// Creates and places the floor's enemies, far enough from the entry. Returns their brains in turn order.
        /// </summary>
        public IReadOnlyList<EnemyBrain> CreateAndPlaceEnemies(Player player)
        {
            Guard.NotNull(player, nameof(player));

            List<EnemyBrain> enemyBrains = new();

            // 1 - Extract and prepare the data
            ComputeData(out List<GridPosition> validPositions, out int nbEnemies, out Dictionary<int, List<EnemyDto>> enemyTierList);
            validPositions.Shuffle(_random);

            // 2 - For each enemy to create:
            for (int i = 0; i < nbEnemies; i++)
            {
                // 2.1 - Draw the tier (weighted)
                if (!WeightedRandom.TryPick(_biomeLayersDto.TiersWeight, _random, out int enemyTier))
                    throw new InvalidOperationException("WeightedRandom on TiersWeight failed!");

                // 2.2 - Pick an archetype in this tier (uniform)
                List<EnemyDto> inTierEnemies = enemyTierList[enemyTier];
                int index = _random.Next(0, inTierEnemies.Count);
                EnemyDto enemyDto = inTierEnemies[index];

                // 2.3 - Create the enemy from its archetype
                Enemy enemy = new Enemy(
                    enemyDto.Name,
                    enemyDto.DifficultyTier,
                    enemyDto.MaxHealth,
                    enemyDto.VisionRange,
                    enemyDto.AttackDamage,
                    enemyDto.ScoreValue);

                // 2.4 - Place the enemy
                if (0 >= validPositions.Count) throw new InvalidOperationException("No valid position left to place the enemy!");
                _occupancyMap.Place(enemy, validPositions[0]);
                validPositions.RemoveAt(0);

                // 2.5 - Create its EnemyBrain and add it to the list
                EnemyBrain enemyBrain = new EnemyBrain(
                    enemy,
                    player,
                    _floorData.FloorGrid,
                    _occupancyMap,
                    _intentResolver,
                    _random,
                    enemyDto.EnemyBrainSettings
                    );

                enemyBrains.Add(enemyBrain);
            }

            // 3 - Return the brains
            return enemyBrains;
        }

        private void ComputeData(out List<GridPosition> validPositions, out int nbEnemies, out Dictionary<int, List<EnemyDto>> enemyTierList)
        {
            DistanceMap entryDistanceMap;
            validPositions = new();
            enemyTierList = new();

            // 1.1 - Bake the DistanceMap from the entry
            entryDistanceMap = DistanceMap.Bake(_floorData.FloorGrid, _floorData.FloorGrid.GetEntryPosition());

            // 1.2 - List the eligible tiles (inside rooms, far enough from the entry)
            foreach (RoomData room in _floorData.RoomsData)
            {
                for (int x = room.MinX; x <= room.MaxX; x++)
                    for (int y = room.MinY; y <= room.MaxY; y++)
                    {
                        GridPosition testedPosition = new GridPosition(x, y);
                        if (entryDistanceMap.GetTileValue(testedPosition) >= _biomeLayersDto.EntryMinSpawnDistance)
                            validPositions.Add(testedPosition);
                    }
            }

            // 1.3 - Number of enemies (truncated, at least 1 if the density is > 0)
            nbEnemies = validPositions.Count * _biomeLayersDto.EnemyDensity / 100;
            if (0 == nbEnemies && 0 < validPositions.Count && 0 < _biomeLayersDto.EnemyDensity)
                nbEnemies = 1;

            // 1.4 - Group the floor's enemies by tier
            foreach ((int tier, int weight) kvp in _biomeLayersDto.TiersWeight)
            {
                enemyTierList.Add(kvp.tier, new List<EnemyDto>());
            }

            foreach (EnemyDto enemyType in _biomeLayersDto.EnemyPool)
            {
                if (enemyTierList.ContainsKey(enemyType.DifficultyTier))
                {
                    enemyTierList[enemyType.DifficultyTier].Add(enemyType);
                }
            }
        }
    }
}
