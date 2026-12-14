using System;


namespace FutharksAdventure.Core
{
    /// <summary>
    /// Moves a creature by one tile. Refused (false) toward a non-walkable or occupied tile.
    /// </summary>
    public class MoveAction : GameAction
    {
        private readonly GridPosition _fromPosition;
        private readonly GridPosition _toPosition;
        private readonly OccupancyMap _occupancyMap;
        private readonly Creature _movingCreature;
        private readonly FloorGrid _grid;

        public MoveAction(Creature movingCreature, GridPosition fromPosition, GridPosition toPosition, FloorGrid floorGrid, OccupancyMap occupancyMap)
        {
            Guard.NotNull(movingCreature, nameof(movingCreature));
            Guard.NotNull(floorGrid, nameof(floorGrid));
            Guard.NotNull(occupancyMap, nameof(occupancyMap));

            _movingCreature = movingCreature;
            _grid = floorGrid;
            _occupancyMap = occupancyMap;
            _fromPosition = fromPosition;
            _toPosition = toPosition;
        }

        /// <exception cref="InvalidOperationException">The creature has moved since the action was created: outdated action.</exception>
        public override bool CanExecute()
        {
            if (_movingCreature.Position != _fromPosition)
                throw new InvalidOperationException("The starting position is no longer valid");

            return _grid.IsWalkable(_toPosition) && !_occupancyMap.IsOccupied(_toPosition);
        }

        protected override void Execute()
        {
            _occupancyMap.Move(_movingCreature, _toPosition);
        }
    }
}
