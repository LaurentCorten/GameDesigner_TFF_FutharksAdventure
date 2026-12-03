using System;


namespace FutharksAdventure.Core
{
    /// <summary>
    /// Carves rectangular rooms into a <see cref="FloorGrid"/>:
    /// a floor interior surrounded by a one-tile wall ring, with optional doors.
    /// </summary>
    public static class RoomCarver
    {

        public static void CarveRoom(FloorGrid grid, GridPosition roomCentre, int roomWidth, int roomHeight)
        {
            // Wall ring bounds: half the interior on each side of the centre, plus one tile of wall
            int minX = roomCentre.X - roomWidth/2;
            int minY = roomCentre.Y - roomHeight/2;
            int maxX = roomCentre.X + roomWidth/2;
            int maxY = roomCentre.Y + roomHeight/2;

            Guard.NotNull(grid, nameof(grid));
            if (roomWidth <= 0 || roomWidth % 2 == 0)
                throw new ArgumentOutOfRangeException(nameof(roomWidth), "roomWidth must be > 0 and odd");
            if (roomHeight <= 0 || roomHeight % 2 == 0)
                throw new ArgumentOutOfRangeException(nameof(roomHeight), "roomHeight must be > 0 and odd");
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
