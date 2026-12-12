using System;
using System.Collections.Generic;
using System.Linq;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// Generates the tile layer of a floor: corridors between fixed room centres, rooms of random sizes, walls around them, then the entry and the exit. The whole floor is regenerated if no valid entry-exit pair is found.
    /// </summary>
    public static class GridGenerator
    {
        /// <exception cref="InvalidOperationException">No valid entry-exit pair after MaxGenerationAttempts.</exception>
        public static FloorData GenerateFloor(BaseLayerDto baseLayerDto, Random random)
        {
            Guard.NotNull(random, nameof(random));

            int generationAttempt = 0;
            bool hasEntryExitBeenFound = false;
            FloorData floorData;
            FloorGrid floorGrid;
            List<RoomData> roomsData;

            GridGeneratorData gridGeneratorData = ComputeData(baseLayerDto);

            do
            {
                floorGrid = new FloorGrid(gridGeneratorData.FloorGridLength, gridGeneratorData.FloorGridLength);

                SetBaseLayer(floorGrid, gridGeneratorData);

                roomsData = PickRoomSizes(baseLayerDto, random, gridGeneratorData.RoomCentres);

                floorData = new FloorData(floorGrid, roomsData);

                CarveRooms(floorData);

                SetWalls(floorGrid);
                hasEntryExitBeenFound = TryPickEntryAndExitTiles(floorGrid, roomsData, baseLayerDto.DistanceMinEntryExit, random);
                generationAttempt++;

            } while (!hasEntryExitBeenFound && baseLayerDto.MaxGenerationAttempts > generationAttempt);

            if (hasEntryExitBeenFound)
                return floorData;
            else
                throw new InvalidOperationException("No entry-exit pair found!");
        }

        /// <summary>
        /// Grid size (rooms side by side plus a 1-tile border) and the fixed room centres.
        /// </summary>
        internal static GridGeneratorData ComputeData(BaseLayerDto baseLayerDto)
        {
            int gridLength = baseLayerDto.MaxRoomSize * baseLayerDto.NbRoomsInLength + 2;
            List<GridPosition> roomCentres = new(baseLayerDto.NbRoomsInLength * baseLayerDto.NbRoomsInLength);
            GridPosition roomCentresMinMax = new GridPosition(
                1 + baseLayerDto.MaxRoomSize / 2,
                1 + baseLayerDto.MaxRoomSize / 2 + (baseLayerDto.NbRoomsInLength - 1) * baseLayerDto.MaxRoomSize
                );

            for (int x = 0; x < baseLayerDto.NbRoomsInLength; x++)
                for (int y = 0; y < baseLayerDto.NbRoomsInLength; y++)
                {
                    roomCentres.Add(new GridPosition(
                        1 + baseLayerDto.MaxRoomSize / 2 + x * baseLayerDto.MaxRoomSize,
                        1 + baseLayerDto.MaxRoomSize / 2 + y * baseLayerDto.MaxRoomSize
                        ));
                }

            return new GridGeneratorData(gridLength, roomCentresMinMax, baseLayerDto.MaxRoomSize, roomCentres);
        }

        /// <summary>
        /// Corridors: straight Floor lines joining all room centres, vertically then horizontally.
        /// </summary>
        internal static void SetBaseLayer(FloorGrid floorGrid, GridGeneratorData gridGeneratorData)
        {
            Guard.NotNull(floorGrid, nameof(floorGrid));

            for (int x = gridGeneratorData.RoomCentresMinMax.X; x <= gridGeneratorData.RoomCentresMinMax.Y; x += gridGeneratorData.MaxRoomSize)
                for (int y = gridGeneratorData.RoomCentresMinMax.X; y <= gridGeneratorData.RoomCentresMinMax.Y; y++)
                    floorGrid.SetTileType(new GridPosition(x, y), TileType.Floor);

            for (int y = gridGeneratorData.RoomCentresMinMax.X; y <= gridGeneratorData.RoomCentresMinMax.Y; y += gridGeneratorData.MaxRoomSize)
                for (int x = gridGeneratorData.RoomCentresMinMax.X; x <= gridGeneratorData.RoomCentresMinMax.Y; x++)
                    floorGrid.SetTileType(new GridPosition(x, y), TileType.Floor);
        }

        /// <summary>
        /// For each centre, draws width and height separately among the odd sizes, or turns the slot into a 1x1 crossing (no room, at most MaxNb1x1 per floor).
        /// </summary>
        internal static List<RoomData> PickRoomSizes(BaseLayerDto baseLayerDto, Random random, IReadOnlyList<GridPosition> roomCentres)
        {
            Guard.NotNull(random, nameof(random));
            Guard.NotNull(roomCentres, nameof(roomCentres));

            List<RoomData> roomsData = new();
            List<int> possibleValues = new();
            int nb1x1 = 0;

            for (int i = baseLayerDto.MinRoomSize; i <= baseLayerDto.MaxRoomSize; i += 2)
            {
                possibleValues.Add(i);
            }

            foreach (GridPosition centre in roomCentres)
            {
                bool is1x1 = false;

                if (baseLayerDto.MaxNb1x1 > nb1x1)
                {
                    WeightedRandom.TryPick(new List<(bool, int)> { (true, baseLayerDto.ChancesOf1x1), (false, 100 - baseLayerDto.ChancesOf1x1) }, random, out is1x1);
                }

                if (!is1x1)
                {
                    int width = possibleValues[random.Next(0, possibleValues.Count)];
                    int height = possibleValues[random.Next(0, possibleValues.Count)];

                    roomsData.Add(new(centre, width, height));
                }
                else
                {
                    nb1x1++;
                }
            }

            return roomsData;
        }

        internal static void CarveRooms(FloorData floorData)
        {
            foreach (RoomData roomData in floorData.RoomsData)
            {
                RoomCarver.CarveRoom(floorData.FloorGrid, roomData);
            }
        }

        /// <summary>
        /// Every Empty tile diagonal to a Floor tile becomes a Wall.
        /// Checking the diagonals only is enough as long as rooms are at least 3 tiles wide.
        /// </summary>
        internal static void SetWalls(FloorGrid floorGrid)
        {
            Guard.NotNull(floorGrid, nameof(floorGrid));

            for (int x = 0; x < floorGrid.Width; x++)
                for (int y = 0; y < floorGrid.Height; y++)
                {
                    if (TileType.Empty == floorGrid.GetTileType(new GridPosition(x, y)))
                    {
                        if (
                            TileType.Floor == floorGrid.GetTileType(new GridPosition(x - 1, y - 1)) ||
                            TileType.Floor == floorGrid.GetTileType(new GridPosition(x - 1, y + 1)) ||
                            TileType.Floor == floorGrid.GetTileType(new GridPosition(x + 1, y - 1)) ||
                            TileType.Floor == floorGrid.GetTileType(new GridPosition(x + 1, y + 1))
                            )
                            floorGrid.SetTileType(new GridPosition(x, y), TileType.Wall);
                    }
                }
        }

        /// <summary>
        /// Shuffled search, without retry loop, for an entry and an exit in two different rooms,
        /// not on a door, at least distanceMinEntryExit apart. Returns false if no pair fits.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Fewer than 2 rooms: reveals a bug upstream.</exception>
        internal static bool TryPickEntryAndExitTiles(FloorGrid floorGrid, List<RoomData> roomsData, int distanceMinEntryExit, Random random)
        {
            Guard.NotNull(floorGrid, nameof(floorGrid));
            Guard.NotNull(roomsData, nameof(roomsData));
            if (2 > roomsData.Count) throw new ArgumentOutOfRangeException(nameof(roomsData), "At least 2 distinct rooms are needed to pick an entry and an exit");
            if (1 > distanceMinEntryExit) throw new ArgumentOutOfRangeException(nameof(distanceMinEntryExit));
            Guard.NotNull(random, nameof(random));

            List<RoomData> shuffledRooms = roomsData.ToList();

            // 1 - Shuffle the rooms
            shuffledRooms.Shuffle(random);

            // 2 - For each room, take its eligible tiles and shuffle them
            for (int i = 0; i < shuffledRooms.Count - 1; i++)
            {
                RoomData entryRoom = shuffledRooms[i];
                List<GridPosition> possibleEntries = new();
                for (int x = entryRoom.MinX; x <= entryRoom.MaxX; x++)
                    for (int y = entryRoom.MinY; y <= entryRoom.MaxY; y++)
                    {
                        if (!entryRoom.IsDoor(new GridPosition(x, y)))
                            possibleEntries.Add(new GridPosition(x, y));
                    }
                possibleEntries.Shuffle(random);

                // 3 - For each possible entry, bake a DistanceMap and go through the following rooms one by one
                foreach (GridPosition testedEntry in possibleEntries)
                {
                    DistanceMap distanceMap = DistanceMap.Bake(floorGrid, testedEntry);

                    for (int j = i + 1; j < shuffledRooms.Count; j++)
                    {
                        // 4 - For each of them, take its eligible tiles and shuffle them
                        RoomData exitRoom = shuffledRooms[j];
                        List<GridPosition> possibleExits = new();
                        for (int x = exitRoom.MinX; x <= exitRoom.MaxX; x++)
                            for (int y = exitRoom.MinY; y <= exitRoom.MaxY; y++)
                            {
                                if (!exitRoom.IsDoor(new GridPosition(x, y)))
                                    possibleExits.Add(new GridPosition(x, y));
                            }
                        possibleExits.Shuffle(random);

                        // 5 - Take the first possible exit that is far enough
                        foreach (GridPosition testedExit in possibleExits)
                        {
                            if (distanceMinEntryExit <= distanceMap.GetTileValue(testedExit))
                            {
                                floorGrid.SetEntryAndExit(testedEntry, testedExit);
                                return true;
                            }
                        }
                    }
                }
            }

            // 6 - Everything checked without a match
            return false;
        }
    }
}
