


namespace FutharksAdventure.Core
{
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

    public readonly struct TurnResolved { }

    public readonly struct FoodChanged
    {
        public int Current { get; }

        public FoodChanged(int current)
        {  Current = current; }
    }

    public readonly struct HatchetsChanged
    {
        public int Current { get; }

        public HatchetsChanged(int current)
        { Current = current; }
    }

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

    public readonly struct EnemyDied
    {
        public Enemy Enemy { get; }

        public EnemyDied(Enemy enemy)
        {
            Enemy = enemy;
        }
    }

    public readonly struct FloorCompleted { }

    public readonly struct ScoreChanged { }

}
