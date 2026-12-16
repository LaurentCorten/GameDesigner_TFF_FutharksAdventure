


namespace FutharksAdventure.Core
{
    // Events published on the EventBus.

    public readonly struct EntityPlaced
    {

        public Entity Entity { get; }
        public GridPosition GridPosition { get; }

        public EntityPlaced(Entity entity, GridPosition gridPosition)
        {
            Entity = entity;
            GridPosition = gridPosition;
        }
    }

    public readonly struct EntityMoved
    {
        public Entity Entity { get; }
        public GridPosition From { get; }
        public GridPosition To { get; }

        public EntityMoved(Entity entity, GridPosition from, GridPosition to)
        {
            Entity = entity;
            From = from;
            To = to;
        }
    }

    public readonly struct EntityRemoved
    {

        public Entity Entity { get; }

        public EntityRemoved(Entity entity)
        {
            Entity = entity;
        }
    }

    /// <summary>
    /// The whole turn is resolved (player, turn cost, enemies): always the last event of a turn.
    /// </summary>
    public readonly struct TurnResolved { }

    public readonly struct FoodChanged
    {
        public int Current { get; }

        public FoodChanged(int current)
        { Current = current; }
    }

    public readonly struct HatchetsChanged
    {
        public int Current { get; }

        public HatchetsChanged(int current)
        { Current = current; }
    }

    /// <summary>
    /// Published before the damage is applied, so the target is still alive when it is received.
    /// </summary>
    public readonly struct HatchetThrown
    {

        public Creature Thrower { get; }
        public Creature Target { get; }

        public HatchetThrown(Creature thrower, Creature target)
        {
            Thrower = thrower;
            Target = target;
        }
    }

    /// <summary>
    /// Amount = Change applied (negative for a loss), including the overkill part. Current and max health are read on the Creature.
    /// </summary>
    public readonly struct HealthChanged
    {
        public Creature Creature { get; }
        public int Amount { get; }

        public HealthChanged(Creature creature, int amount)
        {
            Creature = creature;
            Amount = amount;
        }
    }

    public readonly struct PlayerDied { }

    /// <summary>
    /// Carries the dead enemy (score, and later its loot). The enemy is already removed from the map.
    /// </summary>
    public readonly struct EnemyDied
    {
        public Enemy Enemy { get; }

        public EnemyDied(Enemy enemy)
        {
            Enemy = enemy;
        }
    }

    /// <summary>
    /// The player reached the exit of the floor.
    /// </summary>
    public readonly struct FloorCompleted { }

    /// <summary>
    /// A new floor is built and ready to be played.
    /// </summary>
    public readonly struct FloorStarted
    {
        public int FloorNumber { get; }

        public FloorStarted(int floorNumber)
        {
            FloorNumber = floorNumber;
        }
    }

    /// <summary>
    /// The new score is read on the ScoreKeeper.
    /// </summary>
    public readonly struct ScoreChanged { }

}
