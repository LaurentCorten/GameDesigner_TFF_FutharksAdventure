using System;
using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    internal readonly struct GridGeneratorData
    {
        public int FloorGridLength { get; }
        public GridPosition RoomCentresMinMax { get; }
        public int MaxRoomSize { get; }
        public IReadOnlyList<GridPosition> RoomCentres { get; }

        public GridGeneratorData(int floorGridLength, GridPosition roomCentresMinMax, int maxRoomSize, IReadOnlyList<GridPosition> roomCentres)
        {
            if (1 > floorGridLength)
                throw new ArgumentOutOfRangeException(nameof(floorGridLength));
            if (1 > maxRoomSize)
                throw new ArgumentOutOfRangeException(nameof(maxRoomSize));
            Guard.NotNull(roomCentres, nameof(roomCentres));

            FloorGridLength = floorGridLength;
            RoomCentresMinMax = roomCentresMinMax;
            MaxRoomSize = maxRoomSize;
            RoomCentres = roomCentres;
        }
    }
}
