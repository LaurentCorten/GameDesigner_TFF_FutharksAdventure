using System;

namespace FutharksAdventure.Core
{
    public readonly struct BaseLayerDto
    {
        public int MinRoomSize {get;}
        public int MaxRoomSize {get;}
        public int NbRoomsInLength { get; }
        public int DistanceMinEntryExit {get;}
        public int ChancesOf1x1 { get; }

        public BaseLayerDto(int minRoomSize, int maxRoomSize, int nbRoomsInLength, int distanceMinEntryExit, int chancesOf1x1)
        {
            if (1 > minRoomSize)
                throw new ArgumentOutOfRangeException(nameof(minRoomSize));
            if (minRoomSize % 2 == 0)
                throw new ArgumentException("Nombre impair attendu", nameof(minRoomSize));
            if (1 > maxRoomSize)
                throw new ArgumentOutOfRangeException(nameof(maxRoomSize));
            if (maxRoomSize % 2 == 0)
                throw new ArgumentException("Nombre impair attendu", nameof(maxRoomSize));
            if (minRoomSize > maxRoomSize)
                throw new ArgumentException("minRoomSize doit être plus petit ou égal à maxRoomSize");
            if (2 > nbRoomsInLength)
                throw new ArgumentOutOfRangeException(nameof(nbRoomsInLength));
            if (1 > distanceMinEntryExit)
                throw new ArgumentOutOfRangeException(nameof(distanceMinEntryExit));
            Guard.InRange(chancesOf1x1, 0, 100, nameof(chancesOf1x1));

            MinRoomSize = minRoomSize;
            MaxRoomSize = maxRoomSize;
            NbRoomsInLength = nbRoomsInLength;
            DistanceMinEntryExit = distanceMinEntryExit;
            ChancesOf1x1 = chancesOf1x1;
        }
    }
}
