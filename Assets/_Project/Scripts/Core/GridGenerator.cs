using System;
using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    public static class GridGenerator
    {
        public static FloorData GenerateFloor(BaseLayerDto baseLayerDto, Random random)
        {
            Guard.NotNull(random, nameof(random));

            GridGeneratorData gridGeneratorData = ComputeData(baseLayerDto);

            FloorGrid floorGrid = new FloorGrid(gridGeneratorData.FloorGridLength, gridGeneratorData.FloorGridLength);

            SetBaseLayer(floorGrid, gridGeneratorData);

            List<RoomData> roomsData = PickRoomSizes(baseLayerDto, random, gridGeneratorData.RoomCentres);

            FloorData floorData = new FloorData(floorGrid, roomsData);

            CarveRooms(floorData);

            SetWalls(floorGrid);

            PickEntryAndExitTiles(floorGrid, roomsData, baseLayerDto.DistanceMinEntryExit, random);

            return floorData;
        }

        private static GridGeneratorData ComputeData(BaseLayerDto baseLayerDto)
        {
            int gridLength = baseLayerDto.MaxRoomSize * baseLayerDto.NbRoomsInLength + 2;
            List<GridPosition> roomCentres = new(baseLayerDto.NbRoomsInLength^2);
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

        private static void SetBaseLayer(FloorGrid floorGrid, GridGeneratorData gridGeneratorData)
        {
            Guard.NotNull(floorGrid, nameof(floorGrid));

            for (int x = gridGeneratorData.RoomCentresMinMax.X; x <= gridGeneratorData.RoomCentresMinMax.Y; x += gridGeneratorData.MaxRoomSize)
                for (int y = gridGeneratorData.RoomCentresMinMax.X; y <= gridGeneratorData.RoomCentresMinMax.Y; y++)
                    floorGrid.SetTileType(new GridPosition(x, y), TileType.Floor);

            for (int y = gridGeneratorData.RoomCentresMinMax.X; y <= gridGeneratorData.RoomCentresMinMax.Y; y += gridGeneratorData.MaxRoomSize)
                for (int x = gridGeneratorData.RoomCentresMinMax.X; x <= gridGeneratorData.RoomCentresMinMax.Y; x++)
                    floorGrid.SetTileType(new GridPosition(x, y), TileType.Floor);
        }

        private static List<RoomData> PickRoomSizes(BaseLayerDto baseLayerDto, Random random, IReadOnlyList<GridPosition> roomCentres)
        {
            Guard.NotNull(random, nameof(random));
            Guard.NotNull(roomCentres, nameof(roomCentres));

            List<RoomData> roomsData = new();
            List<int> possibleValues = new();
            
            for (int i = baseLayerDto.MinRoomSize; i <= baseLayerDto.MaxRoomSize; i += 2)
            {
                possibleValues.Add(i);
            }

            foreach (GridPosition centre in roomCentres)
            {
                bool is1x1 = false;
                WeightedRandom.TryPick(new List<(bool, int)>{(true, baseLayerDto.ChancesOf1x1), (false, 100 - baseLayerDto.ChancesOf1x1)}, random, out is1x1);
                
                if (!is1x1)
                {
                    int width = possibleValues[random.Next(0, possibleValues.Count - 1)];
                    int height = possibleValues[random.Next(0, possibleValues.Count - 1)];

                    roomsData.Add(new(centre, width, height));
                }
            }

            return roomsData;
        }

        private static void CarveRooms(FloorData floorData)
        {
            foreach (RoomData roomData in floorData.RoomsData)
            {
                RoomCarver.CarveRoom(floorData.FloorGrid, roomData);
            }
        }

        private static void SetWalls(FloorGrid floorGrid)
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

        private static void PickEntryAndExitTiles(FloorGrid floorGrid, List<RoomData> roomsData, int distanceMinEntryExit, Random random)
        {
            Guard.NotNull(floorGrid, nameof(floorGrid));
            Guard.NotNull(roomsData, nameof(roomsData));
            if (1 > distanceMinEntryExit) throw new ArgumentOutOfRangeException(nameof(distanceMinEntryExit));
            Guard.NotNull(random, nameof(random));

            bool isExitAndEntryDifferent = false;
            bool isExitPositionValid = false;
            GridPosition testPosition;
            RoomData exitRoom;
            
            RoomData entryRoom = roomsData[random.Next(0, roomsData.Count - 1)];
            do
            {
                testPosition = new GridPosition(random.Next(entryRoom.MinX, entryRoom.MaxX), random.Next(entryRoom.MinY, entryRoom.MaxY));
            
            } while (entryRoom.IsDoor(testPosition));
            GridPosition entryPosition = testPosition;

            do
            {
                exitRoom = roomsData[random.Next(0, roomsData.Count - 1)];
                if (exitRoom.Centre != entryRoom.Centre) isExitAndEntryDifferent = true;
            
            } while (!isExitAndEntryDifferent);
            do
            {
                testPosition = new GridPosition(random.Next(exitRoom.MinX, exitRoom.MaxX), random.Next(exitRoom.MinY, exitRoom.MaxY));
                int distanceWithEntry = Math.Abs(testPosition.X - testPosition.X) + Math.Abs(entryPosition.Y - entryPosition.Y);
                if (!exitRoom.IsDoor(testPosition) && distanceMinEntryExit < distanceWithEntry)
                    isExitPositionValid = true;

            } while (!isExitPositionValid);
            GridPosition exitPosition = testPosition;

            floorGrid.SetEntryAndExit(entryPosition, exitPosition);
        }
    }
}
