using System;


namespace FutharksAdventure.Core
{
    public static class RoomCarver
    {
        /// <summary>
        /// Carves a room as Floor tiles only. Walls are added afterwards by <see cref="GridGenerator"/>.
        /// </summary>
        public static void CarveRoom(FloorGrid grid, RoomData roomData)
        {
            Guard.NotNull(grid, nameof(grid));

            int minX = roomData.MinX;
            int minY = roomData.MinY;
            int maxX = roomData.MaxX;
            int maxY = roomData.MaxY;

            if (!grid.IsInGrid(new GridPosition(minX, minY)) || !grid.IsInGrid(new GridPosition(maxX, maxY)))
                throw new ArgumentOutOfRangeException(nameof(roomData.Centre), "The room and its walls must fit inside the grid");

            for (int x = minX; x <= maxX; x++)
                for (int y = minY; y <= maxY; y++)
                {
                    grid.SetTileType(new GridPosition(x, y), TileType.Floor);
                }
        }
    }
}
