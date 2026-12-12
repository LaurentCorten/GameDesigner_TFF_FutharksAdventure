namespace FutharksAdventure.Core
{
    /// <summary>
    /// Turns an intent (a direction, a throw) into the matching <see cref="GameAction"/>.
    /// </summary>
    public class IntentResolver
    {
        private readonly FloorGrid _grid;
        private readonly OccupancyMap _occupancyMap;
        private readonly EventBus _eventBus;
        private readonly DamageHandler _damageHandler;
        private readonly TargetSelector _targetSelector;


        public IntentResolver(FloorGrid grid, OccupancyMap occupancyMap, EventBus eventBus, DamageHandler damageHandler, TargetSelector targetSelector)
        {
            _grid = Guard.NotNull(grid, nameof(grid));
            _occupancyMap = Guard.NotNull(occupancyMap, nameof(occupancyMap));
            _eventBus = Guard.NotNull(eventBus, nameof(eventBus));
            _damageHandler = Guard.NotNull(damageHandler, nameof(damageHandler));
            _targetSelector = Guard.NotNull(targetSelector, nameof(targetSelector));
        }

        /// <summary>
        /// None = stay, free tile = move, creature = attack, anything else = refused.
        /// </summary>
        public GameAction ResolveMove(Creature creature, Direction direction)
        {
            Guard.NotNull(creature, nameof(creature));

            if (direction is Direction.None)
                return new StayAction(creature, _occupancyMap);

            GridPosition targetPosition = creature.Position + direction.ToGridOffset();
            Entity occupant = _occupancyMap.GetEntity(targetPosition);

            if (occupant is null)
                return new MoveAction(creature, creature.Position, targetPosition, _grid, _occupancyMap);

            if (occupant is Creature target)
                return new AttackAction(_damageHandler, creature, target, creature.Position, targetPosition);

            return new RefusedAction();
        }

        /// <summary>
        /// Only the player can throw for now: any other thrower gets a <see cref="RefusedAction"/>.
        /// </summary>
        public GameAction ResolveThrow(Creature thrower)
        {
            Guard.NotNull(thrower, nameof(thrower));

            if (thrower is Player player)
                return new ThrowAction(_eventBus, _targetSelector, _damageHandler, player);

            return new RefusedAction();
        }
    }
}
