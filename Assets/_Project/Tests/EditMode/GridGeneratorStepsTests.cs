using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using FutharksAdventure.Core;

namespace FutharksAdventure.Tests
{
    /// <summary>
    /// Tests des etapes de GridGenerator, une par une.
    /// Les methodes d'etape doivent etre internal (et non private) pour etre visibles ici
    /// (InternalsVisibleTo du Core).
    /// Reglages par defaut : pieces de 3 a 7, 3x3 pieces, grille 23x23, centres en 4, 11 et 18.
    /// </summary>
    public class GridGeneratorStepsTests
    {
        private const int SEED_COUNT = 1000;
        private const int MANY_SEEDS_TIMEOUT_MS = 20000;
        private static readonly int[] CentreCoords = { 4, 11, 18 };

        // --- Outils ---

        private static List<GridPosition> DefaultCentres()
        {
            var centres = new List<GridPosition>();
            foreach (int x in CentreCoords)
                foreach (int y in CentreCoords)
                    centres.Add(new GridPosition(x, y));
            return centres;
        }

        private static IEnumerable<GridPosition> AllPositions(FloorGrid grid)
        {
            for (int x = 0; x < grid.Width; x++)
                for (int y = 0; y < grid.Height; y++)
                    yield return new GridPosition(x, y);
        }

        private static bool IsOnCorridorLine(GridPosition pos)
        {
            bool onRow = CentreCoords.Contains(pos.Y) && pos.X >= 4 && pos.X <= 18;
            bool onColumn = CentreCoords.Contains(pos.X) && pos.Y >= 4 && pos.Y <= 18;
            return onRow || onColumn;
        }

        private static int CountTiles(FloorGrid grid, TileType type)
            => AllPositions(grid).Count(p => grid.GetTileType(p) == type);

        private static int IndexOfRoomContaining(List<RoomData> rooms, GridPosition pos)
            => rooms.FindIndex(r => r.Contains(pos));

        // ===================== ComputeData =====================

        [TestCase(7, 3, 23)]
        [TestCase(5, 2, 12)]
        [TestCase(7, 4, 30)]
        public void ComputeData_FloorGridLength_IsMaxRoomSizeTimesRoomsPlusTwo(int maxRoomSize, int nbRooms, int expected)
        {
            var dto = TestFactory.CreateBaseLayerDto(maxRoomSize: maxRoomSize, nbRoomsInLength: nbRooms);

            Assert.That(GridGenerator.ComputeData(dto).FloorGridLength, Is.EqualTo(expected));
        }

        [Test]
        public void ComputeData_RoomCentres_AreTheFixedGrid()
        {
            GridGeneratorData data = GridGenerator.ComputeData(TestFactory.CreateBaseLayerDto());

            Assert.That(data.RoomCentres, Is.EquivalentTo(DefaultCentres()));
        }

        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        public void ComputeData_RoomCentresCount_IsRoomsInLengthSquared(int nbRooms)
        {
            var dto = TestFactory.CreateBaseLayerDto(nbRoomsInLength: nbRooms);

            Assert.That(GridGenerator.ComputeData(dto).RoomCentres.Count, Is.EqualTo(nbRooms * nbRooms));
        }

        [Test]
        public void ComputeData_RoomCentresMinMax_AreFirstAndLastCentreCoordinates()
        {
            GridGeneratorData data = GridGenerator.ComputeData(TestFactory.CreateBaseLayerDto());

            Assert.That(data.RoomCentresMinMax, Is.EqualTo(new GridPosition(4, 18)));
            Assert.That(data.MaxRoomSize, Is.EqualTo(7));
        }

        // ===================== SetBaseLayer =====================

        [Test]
        public void SetBaseLayer_WalkableTiles_AreExactlyTheCorridorLines()
        {
            var grid = new FloorGrid(23, 23);
            var data = new GridGeneratorData(23, new GridPosition(4, 18), 7, DefaultCentres());

            GridGenerator.SetBaseLayer(grid, data);

            foreach (GridPosition pos in AllPositions(grid))
                Assert.That(grid.IsWalkable(pos), Is.EqualTo(IsOnCorridorLine(pos)), $"Case {pos.X},{pos.Y}");
        }

        [Test]
        public void SetBaseLayer_WritesOnlyFloor()
        {
            var grid = new FloorGrid(23, 23);
            var data = new GridGeneratorData(23, new GridPosition(4, 18), 7, DefaultCentres());

            GridGenerator.SetBaseLayer(grid, data);

            Assert.That(CountTiles(grid, TileType.Wall), Is.EqualTo(0));
        }

        // ===================== PickRoomSizes =====================

        [Test]
        public void PickRoomSizes_OneRoomPerCentre_InCentreOrder()
        {
            List<GridPosition> centres = DefaultCentres();
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 30);

            for (int seed = 0; seed < 50; seed++)
            {
                List<RoomData> rooms = TestTimeout.Run(
                    () => GridGenerator.PickRoomSizes(dto, new Random(seed), centres));

                Assert.That(rooms.Count, Is.EqualTo(centres.Count), $"Seed {seed}");
                for (int i = 0; i < centres.Count; i++)
                    Assert.That(rooms[i].Centre, Is.EqualTo(centres[i]), $"Seed {seed}, piece {i}");
            }
        }

        [Test]
        public void PickRoomSizes_EveryAllowedSizeAppears_ForWidthAndHeight()
        {
            List<GridPosition> centres = DefaultCentres();
            var dto = TestFactory.CreateBaseLayerDto();
            var widths = new HashSet<int>();
            var heights = new HashSet<int>();

            TestTimeout.Run(() =>
            {
                for (int seed = 0; seed < SEED_COUNT; seed++)
                    foreach (RoomData room in GridGenerator.PickRoomSizes(dto, new Random(seed), centres))
                    {
                        widths.Add(room.Width);
                        heights.Add(room.Height);
                    }
            }, MANY_SEEDS_TIMEOUT_MS);

            Assert.That(widths, Is.EquivalentTo(new[] { 3, 5, 7 }), "Largeurs");
            Assert.That(heights, Is.EquivalentTo(new[] { 3, 5, 7 }), "Hauteurs");
        }

        [Test]
        public void PickRoomSizes_ChancesOf1x1Zero_No1x1Room()
        {
            List<GridPosition> centres = DefaultCentres();
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 0);

            for (int seed = 0; seed < 200; seed++)
            {
                List<RoomData> rooms = GridGenerator.PickRoomSizes(dto, new Random(seed), centres);
                Assert.That(rooms.Any(r => r.Width == 1 || r.Height == 1), Is.False, $"Seed {seed}");
            }
        }

        [Test]
        public void PickRoomSizes_ChancesOf1x1Hundred_AllRoomsAre1x1()
        {
            List<GridPosition> centres = DefaultCentres();
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 100);

            for (int seed = 0; seed < 200; seed++)
            {
                List<RoomData> rooms = GridGenerator.PickRoomSizes(dto, new Random(seed), centres);

                Assert.That(rooms.Count, Is.EqualTo(centres.Count), $"Seed {seed} : nombre de pieces");
                Assert.That(rooms.All(r => r.Width == 1 && r.Height == 1), Is.True, $"Seed {seed}");
            }
        }

        [Test]
        public void PickRoomSizes_ChancesOf1x1Partial_RoughlyMatchesTheChance()
        {
            // 30 % sur 9 pieces x 1000 seeds = ~2700 pieces 1x1 attendues : tolerance large
            List<GridPosition> centres = DefaultCentres();
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 30);
            int count1x1 = 0;

            for (int seed = 0; seed < SEED_COUNT; seed++)
                count1x1 += GridGenerator.PickRoomSizes(dto, new Random(seed), centres).Count(r => r.Width == 1);

            Assert.That(count1x1, Is.InRange(2400, 3000));
        }

        [Test]
        public void PickRoomSizes_1x1Rooms_AreAlways1By1()
        {
            List<GridPosition> centres = DefaultCentres();
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 30);

            for (int seed = 0; seed < 200; seed++)
                foreach (RoomData room in GridGenerator.PickRoomSizes(dto, new Random(seed), centres))
                    Assert.That(room.Width == 1, Is.EqualTo(room.Height == 1), $"Seed {seed} : {room.Width}x{room.Height}");
        }

        [Test]
        public void PickRoomSizes_MinEqualsMax_AllRoomsHaveThatSize()
        {
            List<GridPosition> centres = DefaultCentres();
            var dto = TestFactory.CreateBaseLayerDto(minRoomSize: 5, maxRoomSize: 5);

            foreach (RoomData room in TestTimeout.Run(() => GridGenerator.PickRoomSizes(dto, new Random(1), centres)))
            {
                Assert.That(room.Width, Is.EqualTo(5));
                Assert.That(room.Height, Is.EqualTo(5));
            }
        }

        // ===================== CarveRooms =====================

        [Test]
        public void CarveRooms_CarvesEveryRoomAndNothingElse()
        {
            var grid = new FloorGrid(23, 23);
            var rooms = new List<RoomData>
            {
                new RoomData(new GridPosition(4, 4), 7, 3),
                new RoomData(new GridPosition(11, 11), 1, 1),
                new RoomData(new GridPosition(18, 18), 5, 7)
            };

            GridGenerator.CarveRooms(new FloorData(grid, rooms));

            foreach (GridPosition pos in AllPositions(grid))
            {
                bool inRoom = rooms.Any(r => r.Contains(pos));
                Assert.That(grid.IsWalkable(pos), Is.EqualTo(inRoom), $"Case {pos.X},{pos.Y}");
            }
        }

        // ===================== SetWalls =====================

        [Test]
        public void SetWalls_SingleFloor_IsSurroundedByEightWalls()
        {
            var grid = new FloorGrid(5, 5);
            grid.SetTileType(new GridPosition(2, 2), TileType.Floor);

            GridGenerator.SetWalls(grid);

            for (int x = 1; x <= 3; x++)
                for (int y = 1; y <= 3; y++)
                {
                    TileType expected = (x == 2 && y == 2) ? TileType.Floor : TileType.Wall;
                    Assert.That(grid.GetTileType(new GridPosition(x, y)), Is.EqualTo(expected), $"Case {x},{y}");
                }
        }

        [Test]
        public void SetWalls_TilesFarFromFloor_StayEmpty()
        {
            var grid = new FloorGrid(5, 5);
            grid.SetTileType(new GridPosition(2, 2), TileType.Floor);

            GridGenerator.SetWalls(grid);

            Assert.That(CountTiles(grid, TileType.Empty), Is.EqualTo(25 - 9));
        }

        [Test]
        public void SetWalls_StraightCorridor_GetsWallsOnBothSidesAndAtBothEnds()
        {
            // Couloir horizontal de (1,2) a (5,2) dans une grille 7x5
            var grid = new FloorGrid(7, 5);
            for (int x = 1; x <= 5; x++)
                grid.SetTileType(new GridPosition(x, 2), TileType.Floor);

            GridGenerator.SetWalls(grid);

            for (int x = 0; x <= 6; x++)
            {
                Assert.That(grid.GetTileType(new GridPosition(x, 1)), Is.EqualTo(TileType.Wall), $"Sud {x}");
                Assert.That(grid.GetTileType(new GridPosition(x, 3)), Is.EqualTo(TileType.Wall), $"Nord {x}");
            }
            Assert.That(grid.GetTileType(new GridPosition(0, 2)), Is.EqualTo(TileType.Wall), "Bout ouest");
            Assert.That(grid.GetTileType(new GridPosition(6, 2)), Is.EqualTo(TileType.Wall), "Bout est");
        }

        [Test]
        public void SetWalls_FloorOnTheGridEdge_DoesNotThrow_AndWallsWhatFits()
        {
            var grid = new FloorGrid(3, 3);
            grid.SetTileType(new GridPosition(0, 0), TileType.Floor);

            Assert.DoesNotThrow(() => GridGenerator.SetWalls(grid));

            Assert.That(grid.GetTileType(new GridPosition(1, 0)), Is.EqualTo(TileType.Wall));
            Assert.That(grid.GetTileType(new GridPosition(0, 1)), Is.EqualTo(TileType.Wall));
            Assert.That(grid.GetTileType(new GridPosition(1, 1)), Is.EqualTo(TileType.Wall));
            Assert.That(grid.GetTileType(new GridPosition(2, 2)), Is.EqualTo(TileType.Empty));
        }

        [Test]
        public void SetWalls_NeverOverwritesFloor()
        {
            FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out _);
            int floorBefore = CountTiles(grid, TileType.Floor);

            GridGenerator.SetWalls(grid);

            Assert.That(CountTiles(grid, TileType.Floor), Is.EqualTo(floorBefore));
        }

        // ===================== PickEntryAndExitTiles =====================

        private static void PickEntryAndExit(FloorGrid grid, List<RoomData> rooms, int distanceMin, int seed)
            => TestTimeout.Run(() => GridGenerator.PickEntryAndExitTiles(grid, rooms, distanceMin, new Random(seed)));

        [Test]
        public void PickEntryAndExitTiles_PlacesExactlyOneEntryAndOneExit()
        {
            FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out List<RoomData> rooms);

            PickEntryAndExit(grid, rooms, 5, 1);

            Assert.That(CountTiles(grid, TileType.Entry), Is.EqualTo(1));
            Assert.That(CountTiles(grid, TileType.Exit), Is.EqualTo(1));
        }

        [Test]
        public void PickEntryAndExitTiles_EntryAndExit_InDifferentRooms_NeverOnADoor()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out List<RoomData> rooms);

                PickEntryAndExit(grid, rooms, 5, seed);

                GridPosition entry = grid.GetEntryPosition();
                GridPosition exit = grid.GetExitPosition();
                int entryRoom = IndexOfRoomContaining(rooms, entry);
                int exitRoom = IndexOfRoomContaining(rooms, exit);

                Assert.That(entryRoom, Is.GreaterThanOrEqualTo(0), $"Seed {seed} : entree hors piece");
                Assert.That(exitRoom, Is.GreaterThanOrEqualTo(0), $"Seed {seed} : sortie hors piece");
                Assert.That(entryRoom, Is.Not.EqualTo(exitRoom), $"Seed {seed} : meme piece");
                Assert.That(rooms[entryRoom].IsDoor(entry), Is.False, $"Seed {seed} : entree sur une porte");
                Assert.That(rooms[exitRoom].IsDoor(exit), Is.False, $"Seed {seed} : sortie sur une porte");
            }
        }

        [TestCase(5)]
        [TestCase(8)]
        public void PickEntryAndExitTiles_BfsDistance_IsGreaterThanTheMinimum(int distanceMin)
        {
            for (int seed = 0; seed < 200; seed++)
            {
                FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out List<RoomData> rooms);

                PickEntryAndExit(grid, rooms, distanceMin, seed);

                int distance = DistanceMap.Bake(grid, grid.GetEntryPosition()).GetTileValue(grid.GetExitPosition());
                Assert.That(distance, Is.GreaterThan(distanceMin), $"Seed {seed}");
            }
        }

        [Test]
        public void PickEntryAndExitTiles_EveryEligibleTileCanBePicked()
        {
            // Distance min 5 : toutes les paires de cases eligibles A-B conviennent (7 a 11).
            // 2 pieces x 5 cases eligibles (centre + 4 coins) : toutes doivent sortir un jour,
            // comme entree et comme sortie
            var entries = new HashSet<GridPosition>();
            var exits = new HashSet<GridPosition>();

            for (int seed = 0; seed < SEED_COUNT; seed++)
            {
                FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out List<RoomData> rooms);
                PickEntryAndExit(grid, rooms, 5, seed);
                entries.Add(grid.GetEntryPosition());
                exits.Add(grid.GetExitPosition());
            }

            var expected = new[]
            {
                new GridPosition(4, 4), new GridPosition(3, 3), new GridPosition(5, 3), new GridPosition(3, 5), new GridPosition(5, 5),
                new GridPosition(11, 4), new GridPosition(10, 3), new GridPosition(12, 3), new GridPosition(10, 5), new GridPosition(12, 5)
            };
            Assert.That(entries, Is.EquivalentTo(expected), "Entrees");
            Assert.That(exits, Is.EquivalentTo(expected), "Sorties");
        }

        [Test]
        public void PickEntryAndExitTiles_Never1x1Room()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                FloorGrid grid = TestFloors.CreateThreeRoomsWithMiddle1x1(out List<RoomData> rooms);

                PickEntryAndExit(grid, rooms, 5, seed);

                Assert.That(IndexOfRoomContaining(rooms, grid.GetEntryPosition()), Is.Not.EqualTo(1), $"Seed {seed} : entree");
                Assert.That(IndexOfRoomContaining(rooms, grid.GetExitPosition()), Is.Not.EqualTo(1), $"Seed {seed} : sortie");
            }
        }

        [Test]
        public void PickEntryAndExitTiles_SingleRoom_Throws()
        {
            FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out List<RoomData> rooms);
            var oneRoom = new List<RoomData> { rooms[0] };

            Assert.Throws<InvalidOperationException>(() => PickEntryAndExit(grid, oneRoom, 5, 1));
        }

        [Test]
        public void PickEntryAndExitTiles_Only1x1Rooms_Throws()
        {
            var grid = new FloorGrid(16, 9);
            var rooms = new List<RoomData>
            {
                new RoomData(new GridPosition(4, 4), 1, 1),
                new RoomData(new GridPosition(11, 4), 1, 1)
            };
            for (int x = 4; x <= 11; x++)
                grid.SetTileType(new GridPosition(x, 4), TileType.Floor);

            Assert.Throws<InvalidOperationException>(() => PickEntryAndExit(grid, rooms, 5, 1));
        }

        [Test]
        public void PickEntryAndExitTiles_MinDistanceImpossible_Throws()
        {
            FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out List<RoomData> rooms);

            Assert.Throws<InvalidOperationException>(() => PickEntryAndExit(grid, rooms, 1000, 1));
        }

        [Test]
        public void PickEntryAndExitTiles_WhenItThrows_GridHasNoEntryNorExit()
        {
            FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out List<RoomData> rooms);

            Assert.Throws<InvalidOperationException>(() => PickEntryAndExit(grid, rooms, 1000, 1));

            Assert.That(CountTiles(grid, TileType.Entry), Is.EqualTo(0));
            Assert.That(CountTiles(grid, TileType.Exit), Is.EqualTo(0));
        }
    }
}