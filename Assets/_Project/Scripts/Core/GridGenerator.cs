using System;
using System.Collections.Generic;
using System.Linq;



namespace FutharksAdventure.Core
{
    public static class GridGenerator
    {
        public static FloorData GenerateFloor(BaseLayerDto baseLayerDto, Random random)
        {
            Guard.NotNull(random, nameof(random));

            bool hasEntryExitBeenFound = false;
            int generationAttempt = 0;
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
                throw new InvalidOperationException("Aucune combinaison entrée-sortie trouvée !");
        }

        internal static GridGeneratorData ComputeData(BaseLayerDto baseLayerDto)
        {
            int gridLength = baseLayerDto.MaxRoomSize * baseLayerDto.NbRoomsInLength + 2;
            List<GridPosition> roomCentres = new(baseLayerDto.NbRoomsInLength*baseLayerDto.NbRoomsInLength);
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

        internal static void SetWalls(FloorGrid floorGrid)
        {
            Guard.NotNull(floorGrid, nameof(floorGrid));

            for (int x = 0; x < floorGrid.Width; x++)
                for (int y = 0; y < floorGrid.Height; y++)
                {
                    if(TileType.Empty == floorGrid.GetTileType(new GridPosition(x,y)))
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

        internal static bool TryPickEntryAndExitTiles(FloorGrid floorGrid, List<RoomData> roomsData, int distanceMinEntryExit, Random random)
        {
            Guard.NotNull(floorGrid, nameof(floorGrid));
            Guard.NotNull(roomsData, nameof(roomsData));
            if (2 > roomsData.Count) throw new ArgumentOutOfRangeException(nameof(roomsData), "Il faut au moins 2 pièces distinctes pour pouvoir tirer une entrée et une sortie");
            if (1 > distanceMinEntryExit) throw new ArgumentOutOfRangeException(nameof(distanceMinEntryExit));
            Guard.NotNull(random, nameof(random));

            List<RoomData> shuffledRooms = roomsData.ToList();
            
            // 1 - Mélanger les pièces
            shuffledRooms.Shuffle(random);

            // 2 - Pour chaque pièce, prendre les cases éligibles et les mélanger
            for(int i = 0; i < shuffledRooms.Count - 1; i++)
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

                // 3 - Pour chaque potentielle entrée, faire une distanceMap et parcourir les pièces suivante une à une
                foreach (GridPosition testedEntry in possibleEntries)
                {
                    DistanceMap distanceMap = DistanceMap.Bake(floorGrid, testedEntry);

                    for (int j = i + 1; j < shuffledRooms.Count; j++)
                    {
                        // 4 - Pour chacune, prendre les cases éligibles et les mélanger
                        RoomData exitRoom = shuffledRooms[j];
                        List<GridPosition> possibleExits = new();
                        for (int x = exitRoom.MinX; x <= exitRoom.MaxX; x++)
                            for (int y = exitRoom.MinY; y <= exitRoom.MaxY; y++)
                            {
                                if (!exitRoom.IsDoor(new GridPosition(x, y)))
                                    possibleExits.Add(new GridPosition(x, y));
                            }
                        possibleExits.Shuffle(random);

                        // 5 - Pour chaque potentielle sortie, vérifier si d >= MinDistance et en fonction selectionner ou passer à l'option suivante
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

            // 6 - return false si tout est parcouru sans trouver de match
            return false;
        }
    }
}
