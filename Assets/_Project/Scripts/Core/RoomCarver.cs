using System;


namespace FutharksAdventure.Core
{
    public static class RoomCarver
    {

        public static void CarveRoom(FloorGrid grid, GridPosition roomCentre, int roomWidth, int roomHeight)
        {
            Guard.NotNull(grid, nameof(grid));

            if (roomWidth <= 0 || roomWidth % 2 == 0)
                throw new ArgumentOutOfRangeException(nameof(roomWidth), "roomWidth must be > 0 and odd");
            if (roomHeight <= 0 || roomHeight % 2 == 0)
                throw new ArgumentOutOfRangeException(nameof(roomHeight), "roomHeight must be > 0 and odd");

            int minX = roomCentre.X - roomWidth/2;
            int minY = roomCentre.Y - roomHeight/2;
            int maxX = roomCentre.X + roomWidth/2;
            int maxY = roomCentre.Y + roomHeight/2;

            if (!grid.IsInGrid(new GridPosition(minX, minY)) || !grid.IsInGrid(new GridPosition(maxX, maxY)))
                throw new ArgumentOutOfRangeException(nameof(roomCentre), "The room and its walls must fit inside the grid");

            for (int x = minX; x <= maxX; x++)
                for (int y = minY; y <= maxY; y++)
                {
                        grid.SetTileType(new GridPosition(x, y), TileType.Floor);
                }
        }
    }
}
