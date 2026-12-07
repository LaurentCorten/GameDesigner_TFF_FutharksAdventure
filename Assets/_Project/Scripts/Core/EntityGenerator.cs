using System;
using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    public class EntityGenerator
    {
        private FloorData _floorData;
        private OccupancyMap _occupancy;
        private IntentResolver _resolver;
        private Random _random;
        private BiomeLayersDto _biomeLayersDto;

        public EntityGenerator(FloorData floorData, OccupancyMap occupancy, IntentResolver resolver, Random random, BiomeLayersDto biomeLayersDto)
        {
            _floorData = floorData;
            _occupancy = occupancy;
            _resolver = resolver;
            _random = random;
            _biomeLayersDto = biomeLayersDto;
        }

        internal Player CreatePlayer(PlayerDto playerDto)
        {
            throw new NotImplementedException();
        }

        internal void PlacePlayer(Player player)
        {
            throw new NotImplementedException();
        }

        internal IReadOnlyList<EnemyBrain> CreateAndPlaceEnemies(Player player)
        {
            throw new NotImplementedException();
        }
    }
}
