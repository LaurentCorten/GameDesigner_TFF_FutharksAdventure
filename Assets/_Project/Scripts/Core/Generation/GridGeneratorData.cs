using System;
using System.Collections.Generic;


namespace FutharksAdventure.Core
{
    /// <summary>
    /// Fixed layout of a floor, computed once from the <see cref="BaseLayerDto"/>.
    /// </summary>
    internal readonly struct GridGeneratorData
    {
        public int FloorGridLength { get; }
        public int MaxRoomSize { get; }
        /// <summary>
        /// X = first and Y = last room centre coordinate, identical on both axes.
        /// </summary>
        public GridPosition RoomCentresMinMax { get; }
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
