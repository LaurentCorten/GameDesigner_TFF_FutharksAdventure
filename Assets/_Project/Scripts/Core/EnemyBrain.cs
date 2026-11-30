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
        }

        public GameAction Decide()
        {
            IBrainBehaviour behaviour;
            DistanceMap distanceMap;
            Direction result;

            if (IsPlayerInVisionRange())
            {
                distanceMap = DistanceMap.Bake(_floorGrid, _player.Position);
                if (distanceMap.GetTileValue(_self.Position) != DistanceMap.UNREACHABLE)
                    behaviour = new ChaseBehaviour(_enemyBrainSettings, _self, distanceMap);
                else
                    behaviour = new StrollBehaviour(_enemyBrainSettings, _self);
            }
            else
            {
                behaviour = new StrollBehaviour(_enemyBrainSettings, _self);
            }

            List<Direction> validDirections = SelectValidDirections();

            List<(Direction direction, int weight)> weights = behaviour.EstablishWeightList(validDirections);

            WeightedRandom.TryPick(weights, _random, out result);

            return _intentResolver.ResolveMove(_self, result);
        }

        private bool IsPlayerInVisionRange()
        {
            int chebyshevDistance = Math.Max(Math.Abs(_player.Position.X - _self.Position.X), Math.Abs(_player.Position.Y - _self.Position.Y));
            
            if (chebyshevDistance <= _self.VisionRange)
                return true;

            return false;
        }

        private List<Direction> SelectValidDirections()
        {
            bool isPlayerNext = false;
            List<Direction> result = new List<Direction>();

            foreach(Direction dir in DirectionExtensions.AllCardinals)
            {
                GridPosition checkedPosition = _self.Position + dir.ToGridOffset();

                if (_occupancyMap.GetEntity(checkedPosition) is Player)
                    isPlayerNext = true;

                if (_floorGrid.IsWalkable(checkedPosition) && _occupancyMap.GetEntity(checkedPosition) is not Enemy)
                    result.Add(dir);
            }

            if (!isPlayerNext)
                result.Insert(0, Direction.None);

            return result;
        }
    }
}