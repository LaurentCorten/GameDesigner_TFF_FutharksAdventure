


namespace FutharksAdventure.Core
{
    /// <summary>
    /// Anything that occupies a tile. Its position is only changed through the <see cref="OccupancyMap"/>.
    /// </summary>
    public abstract class Entity
    {
        public GridPosition Position { get; internal set; }
        public GridPosition LastPosition { get; internal set; }
    }
}
