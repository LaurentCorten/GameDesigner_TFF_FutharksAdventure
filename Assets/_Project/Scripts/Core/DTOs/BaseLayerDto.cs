using System;

namespace FutharksAdventure.Core
{
    /// <summary>
    /// Validated settings for generating the base layer of a floor: rooms, crossings, entry and exit.
    /// </summary>
    public readonly struct BaseLayerDto
    {
        public int MinRoomSize { get; }
        public int MaxRoomSize { get; }
        public int NbRoomsInLength { get; }
        public int DistanceMinEntryExit { get; }
        public int ChancesOf1x1 { get; }
        public int MaxNb1x1 { get; }
        public int MaxGenerationAttempts { get; }

        public BaseLayerDto(int minRoomSize, int maxRoomSize, int nbRoomsInLength, int distanceMinEntryExit, int chancesOf1x1, int maxNb1x1, int maxGenerationAttempts)
        {
            if (1 > minRoomSize)
                throw new ArgumentOutOfRangeException(nameof(minRoomSize));
            if (minRoomSize % 2 == 0)
                throw new ArgumentException("Odd number expected", nameof(minRoomSize));
            if (1 > maxRoomSize)
                throw new ArgumentOutOfRangeException(nameof(maxRoomSize));
            if (maxRoomSize % 2 == 0)
                throw new ArgumentException("Odd number expected", nameof(maxRoomSize));
            if (minRoomSize > maxRoomSize)
                throw new ArgumentException("minRoomSize must be less than or equal to maxRoomSize");
            if (2 > nbRoomsInLength)
                throw new ArgumentOutOfRangeException(nameof(nbRoomsInLength));
            if (1 > distanceMinEntryExit)
                throw new ArgumentOutOfRangeException(nameof(distanceMinEntryExit));
            Guard.InRange(chancesOf1x1, 0, 100, nameof(chancesOf1x1));
            if (0 > maxNb1x1)
                throw new ArgumentOutOfRangeException(nameof(maxNb1x1));
            if (2 > (nbRoomsInLength * nbRoomsInLength) - maxNb1x1)
                throw new ArgumentException($"At least 2 rooms must remain when {nameof(maxNb1x1)} is subtracted from the maximum number of rooms");
            if (1 > maxGenerationAttempts)
                throw new ArgumentOutOfRangeException(nameof(maxGenerationAttempts));

            MinRoomSize = minRoomSize;
            MaxRoomSize = maxRoomSize;
            NbRoomsInLength = nbRoomsInLength;
            DistanceMinEntryExit = distanceMinEntryExit;
            ChancesOf1x1 = chancesOf1x1;
            MaxNb1x1 = maxNb1x1;
            MaxGenerationAttempts = maxGenerationAttempts;
        }
    }
}
