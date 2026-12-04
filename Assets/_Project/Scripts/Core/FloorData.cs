using System;
using System.Collections.Generic;

namespace FutharksAdventure.Core
{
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
