using System;
using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    public class EnemyBrain
    {
        private readonly Enemy _self;
        private readonly Player _player;
        private readonly FloorGrid _floorGrid;
        private readonly OccupancyMap _occupancyMap;
        private readonly IntentResolver _intentResolver;
        private readonly Random _random;
        private readonly EnemyBrainSettings _enemyBrainSettings;

        private readonly ChaseBehaviour _chaseBehaviour;
        private readonly StrollBehaviour _strollBehaviour;
        private IBrainBehaviour _behaviour;

        public Enemy Self => _self;

        public EnemyBrain(Enemy self, Player player, FloorGrid floorGrid, OccupancyMap occupancyMap, IntentResolver intentResolver, Random random, EnemyBrainSettings enemyBrainSettings)
        {
            _self = Guard.NotNull(self, nameof(self));
            _player = Guard.NotNull(player, nameof(player));
            _floorGrid = Guard.NotNull(floorGrid, nameof(floorGrid));
            _occupancyMap = Guard.NotNull(occupancyMap, nameof(occupancyMap));
            _intentResolver = Guard.NotNull(intentResolver, nameof(intentResolver));
            _random = Guard.NotNull(random, nameof(random));
            _enemyBrainSettings = enemyBrainSettings;

            //_chaseBehaviour = new ChaseBehaviour(enemyBrainSettings);
            _strollBehaviour = new StrollBehaviour(enemyBrainSettings, self);
        }

        public GameAction Decide()
        {
            Direction result;
            DistanceMap distanceMap = DistanceMap.Bake(_floorGrid, _player.Position);

            if (IsPlayerInVisionRange() && distanceMap.GetTileValue(_self.Position) != -1)
                _behaviour = _chaseBehaviour;
            else
                _behaviour = _strollBehaviour;

            IReadOnlyList<(Direction direction, int weight)> weights = _behaviour.EstablishWeightList();

            WeightedRandom.TryPick(weights, _random, out result);

            return _intentResolver.ResolveMove(_self, result);
        }

        private bool IsPlayerInVisionRange()
        {
            throw new NotImplementedException();
        }
    }
}