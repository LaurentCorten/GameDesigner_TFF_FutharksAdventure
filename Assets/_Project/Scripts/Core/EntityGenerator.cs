using System;
using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    public class EntityGenerator
    {
        private readonly FloorData _floorData;
        private readonly OccupancyMap _occupancyMap;
        private readonly IntentResolver _intentResolver;
        private readonly Random _random;
        private readonly BiomeLayersDto _biomeLayersDto;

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

        public IReadOnlyList<EnemyBrain> CreateAndPlaceEnemies(Player player)
        {
            Guard.NotNull(player, nameof(player));

            List<EnemyBrain> enemyBrains = new();
            
            // 1 - Extraire et traiter les données
            ComputeData(out List<GridPosition> validPositions, out int nbEnemies, out Dictionary<int, List<EnemyDto>> enemyTierList);
            validPositions.Shuffle(_random);

            // 2 - Autant de fois que le nombre d'ennemis déterminé :
            for (int i = 0; i < nbEnemies; i++)
            {
                // 2.1 - Déterminer le Tier (weightedRand)
                if (!WeightedRandom.TryPick(_biomeLayersDto.TiersWeight, _random, out int enemyTier))
                    throw new InvalidOperationException("WeightedRandom on TiersWeight failed!");

                // 2.2 - Sélectionner un archetype de ce Tier
                List<EnemyDto> inTierEnemies = enemyTierList[enemyTier];
                int index = _random.Next(0, inTierEnemies.Count);
                EnemyDto enemyDto = inTierEnemies[index];

                // 2.3 - Instancier une unité de classe correspondant à l'archétype
                Enemy enemy = new Enemy(
                    enemyDto.Name,
                    enemyDto.DifficultyTier,
                    enemyDto.MaxHealth,
                    enemyDto.VisionRange,
                    enemyDto.AttackDamage,
                    enemyDto.ScoreValue);

                // 2.4 - Placer l'ennemi
                if (0 >= validPositions.Count) throw new InvalidOperationException("il n'y a plus de position valide pour placer l'ennemi !");
                _occupancyMap.Place(enemy, validPositions[0]);
                validPositions.RemoveAt(0);

                // 2.5 - Instancier son EnemyBrain et l'ajouter à la BrainsList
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

            // 3 - Renvoyer la BrainsList
            return enemyBrains;
        }

        private void ComputeData(out List<GridPosition> validPositions, out int nbEnemies, out Dictionary<int, List<EnemyDto>> enemyTierList)
        {
            DistanceMap entryDistanceMap;
            validPositions = new();
            enemyTierList = new();

            // 1.1 - Faire tirer la DistanceMap de l'entrée
            entryDistanceMap = DistanceMap.Bake(_floorData.FloorGrid, _floorData.FloorGrid.GetEntryPosition());

            // 1.2 - Faire liste des cases éligibles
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

            // 1.3 - Calculer le nombre d'ennemis voulus
            nbEnemies = validPositions.Count * _biomeLayersDto.EnemyDensity / 100;
            if (0 == nbEnemies && 0 < validPositions.Count && 0 < _biomeLayersDto.EnemyDensity)
                nbEnemies = 1;

            // 1.4 - Faire un dictionnaire des ennemis par tier pour cet étage
            foreach( (int tier, int weight) kvp in _biomeLayersDto.TiersWeight)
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
