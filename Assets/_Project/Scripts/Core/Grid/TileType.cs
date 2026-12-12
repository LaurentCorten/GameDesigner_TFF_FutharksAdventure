namespace FutharksAdventure.Core
{
    /// <summary>
    /// Type of a tile. <see cref="Empty"/> is also the void between rooms and anything out of the grid.
    /// </summary>
    public enum TileType
    {
        Empty,
        Floor,
        Wall,
        Exit,
        Entry
    }
}
