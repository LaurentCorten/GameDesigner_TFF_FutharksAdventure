using System;
using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// Decides the action of one enemy each turn: chases the player when it sees and can reach them, strolls otherwise.
    /// The behaviour is recalculated every turn (no stored state).
    /// </summary>
    public class EnemyBrain
    {
        private readonly EnemyBrainSettings _enemyBrainSettings;
        private readonly Random _random;
        private readonly Enemy _self;
        private readonly Player _player;
        private readonly FloorGrid _floorGrid;
        private readonly OccupancyMap _occupancyMap;
        private readonly IntentResolver _intentResolver;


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

            // Pick the behaviour: chase only if the player is seen and reachable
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

            // Weight the valid directions, then draw one
            List<Direction> validDirections = SelectValidDirections();

            List<(Direction direction, int weight)> weights = behaviour.EstablishWeightList(validDirections);

            // No valid pick: result stays None, which resolves into a StayAction
            WeightedRandom.TryPick(weights, _random, out result);

            return _intentResolver.ResolveMove(_self, result);
        }

        /// <summary>
        /// Square vision zone (Chebyshev distance), walls do not block the view.
        /// </summary>
        private bool IsPlayerInVisionRange()
        {
            int chebyshevDistance = Math.Max(Math.Abs(_player.Position.X - _self.Position.X), Math.Abs(_player.Position.Y - _self.Position.Y));

            if (chebyshevDistance <= _self.VisionRange)
                return true;

            return false;
        }

        /// <summary>
        /// Walkable neighbors not occupied by another enemy (the player's tile is kept: moving there attacks).
        /// Staying (None) is only allowed when the player is not adjacent.
        /// </summary>
        private List<Direction> SelectValidDirections()
        {
            bool isPlayerNext = false;
            List<Direction> result = new List<Direction>();

            foreach (Direction dir in DirectionExtensions.AllCardinals)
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
