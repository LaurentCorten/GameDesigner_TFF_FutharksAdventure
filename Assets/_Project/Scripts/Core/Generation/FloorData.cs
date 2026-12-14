using System.Collections.Generic;

namespace FutharksAdventure.Core
{
    /// <summary>
    /// Result of the grid generation: the tile layer and the rooms it contains (1x1 crossings are not rooms).
    /// </summary>
    public readonly struct FloorData
    {
        public FloorGrid FloorGrid { get; }
        public IReadOnlyList<RoomData> RoomsData { get; }

        public FloorData(FloorGrid floorGrid, List<RoomData> roomsData)
        {
            Guard.NotNull(floorGrid, nameof(floorGrid));
            Guard.NotNull(roomsData, nameof(roomsData));

            FloorGrid = floorGrid;
            RoomsData = roomsData;
        }
    }
}
