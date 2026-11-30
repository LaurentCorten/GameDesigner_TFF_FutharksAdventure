


namespace FutharksAdventure.Core
{
    public abstract class Entity
    {
        public GridPosition Position { get; internal set; }

        public GridPosition LastPosition { get; internal set; }
    }
}
