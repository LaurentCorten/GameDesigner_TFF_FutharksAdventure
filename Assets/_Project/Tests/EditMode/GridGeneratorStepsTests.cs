using FutharksAdventure.Core;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FutharksAdventure.Tests
{
    /// <summary>
    /// Tests des etapes de GridGenerator, une par une.
    /// Les methodes d'etape doivent etre internal (et non private) pour etre visibles ici
    /// (InternalsVisibleTo du Core).
    /// Reglages par defaut : pieces de 3 a 7, 3x3 pieces, grille 23x23, centres en 4, 11 et 18.
    /// Un croisement 1x1 n'est pas une piece : il n'apparait pas dans la liste des pieces.
    /// Distance entree-sortie : AU MOINS la distance minimale (>=).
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

        private static List<RoomData> PickRoomSizes(BaseLayerDto dto, int seed)
            => GridGenerator.PickRoomSizes(dto, new Random(seed), DefaultCentres());

        [Test]
        public void PickRoomSizes_EachRoom_IsOnADistinctCentre()
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 30, maxNb1x1: 7);
            List<GridPosition> centres = DefaultCentres();

            for (int seed = 0; seed < 200; seed++)
            {
                List<RoomData> rooms = TestTimeout.Run(() => PickRoomSizes(dto, seed));

                Assert.That(rooms.Select(r => r.Centre), Is.Unique, $"Seed {seed} : centre utilise deux fois");
                Assert.That(rooms.Select(r => r.Centre), Is.SubsetOf(centres), $"Seed {seed} : centre inconnu");
            }
        }

        [Test]
        public void PickRoomSizes_ChancesOf1x1Zero_OneRoomPerCentre()
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 0);

            for (int seed = 0; seed < 200; seed++)
                Assert.That(PickRoomSizes(dto, seed).Count, Is.EqualTo(9), $"Seed {seed}");
        }

        [Test]
        public void PickRoomSizes_NeverMakesA1x1Room()
        {
            // Un croisement n'est pas une piece : aucune piece de la liste ne fait moins de MinRoomSize
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 30, maxNb1x1: 7);

            for (int seed = 0; seed < 200; seed++)
                foreach (RoomData room in PickRoomSizes(dto, seed))
                {
                    Assert.That(room.Width, Is.GreaterThanOrEqualTo(3), $"Seed {seed}");
                    Assert.That(room.Height, Is.GreaterThanOrEqualTo(3), $"Seed {seed}");
                }
        }

        [TestCase(0)]
        [TestCase(2)]
        [TestCase(5)]
        public void PickRoomSizes_ChancesOf1x1Hundred_StopsAtMaxNb1x1(int maxNb1x1)
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 100, maxNb1x1: maxNb1x1);

            for (int seed = 0; seed < 50; seed++)
                Assert.That(PickRoomSizes(dto, seed).Count, Is.EqualTo(9 - maxNb1x1), $"Seed {seed}");
        }

        [Test]
        public void PickRoomSizes_NeverMoreCrossingsThanMaxNb1x1()
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 50, maxNb1x1: 2);

            for (int seed = 0; seed < SEED_COUNT; seed++)
                Assert.That(PickRoomSizes(dto, seed).Count, Is.GreaterThanOrEqualTo(7), $"Seed {seed}");
        }

        [Test]
        public void PickRoomSizes_ChancesOf1x1Partial_RoughlyMatchesTheChance()
        {
            // 10 % sur 9 centres x 1000 seeds = ~900 croisements attendus.
            // Avec un max de 7 croisements par etage, la limite n'est quasiment jamais atteinte.
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 10, maxNb1x1: 7);
            int crossings = 0;

            for (int seed = 0; seed < SEED_COUNT; seed++)
                crossings += 9 - PickRoomSizes(dto, seed).Count;

            Assert.That(crossings, Is.InRange(750, 1050));
        }

        [Test]
        public void PickRoomSizes_EveryAllowedSizeAppears_ForWidthAndHeight()
        {
            var dto = TestFactory.CreateBaseLayerDto();
            var widths = new HashSet<int>();
            var heights = new HashSet<int>();

            TestTimeout.Run(() =>
            {
                for (int seed = 0; seed < SEED_COUNT; seed++)
                    foreach (RoomData room in PickRoomSizes(dto, seed))
                    {
                        widths.Add(room.Width);
                        heights.Add(room.Height);
                    }
            }, MANY_SEEDS_TIMEOUT_MS);

            Assert.That(widths, Is.EquivalentTo(new[] { 3, 5, 7 }), "Largeurs");
            Assert.That(heights, Is.EquivalentTo(new[] { 3, 5, 7 }), "Hauteurs");
        }

        [Test]
        public void PickRoomSizes_MinEqualsMax_AllRoomsHaveThatSize()
        {
            var dto = TestFactory.CreateBaseLayerDto(minRoomSize: 5, maxRoomSize: 5);

            foreach (RoomData room in TestTimeout.Run(() => PickRoomSizes(dto, 1)))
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
                new RoomData(new GridPosition(11, 11), 3, 3),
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
        // Grilles qui respectent l'invariant du generateur : pieces d'au moins 3 de cote,
        // couloirs de 1 case reliant toujours deux pieces (ou croisements).
        // Attendu : une case Empty devient Wall si et seulement si une de ses 8 voisines est praticable.

        private static IEnumerable<GridPosition> Neighbours8(GridPosition pos)
        {
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                    if (dx != 0 || dy != 0)
                        yield return new GridPosition(pos.X + dx, pos.Y + dy);
        }

        private static void AssertWallsExactlyAroundWalkableTiles(FloorGrid before, FloorGrid after)
        {
            foreach (GridPosition pos in AllPositions(after))
            {
                if (before.GetTileType(pos) != TileType.Empty)
                {
                    Assert.That(after.GetTileType(pos), Is.EqualTo(before.GetTileType(pos)), $"Case {pos.X},{pos.Y} modifiee");
                    continue;
                }

                bool touchesWalkable = Neighbours8(pos).Any(before.IsWalkable);
                TileType expected = touchesWalkable ? TileType.Wall : TileType.Empty;
                Assert.That(after.GetTileType(pos), Is.EqualTo(expected), $"Case {pos.X},{pos.Y}");
            }
        }

        [Test]
        public void SetWalls_SingleRoom_IsSurroundedByAFullRingOfWalls()
        {
            // Grille 5x5, piece 3x3 de (1,1) a (3,3) : les 16 cases du bord deviennent des murs
            FloorGrid grid = TestFloors.CreateRoom3x3();

            GridGenerator.SetWalls(grid);

            Assert.That(CountTiles(grid, TileType.Wall), Is.EqualTo(16));
            Assert.That(CountTiles(grid, TileType.Floor), Is.EqualTo(9));
        }

        [Test]
        public void SetWalls_TwoRoomsWithCorridor_WallsExactlyAroundWalkableTiles()
        {
            FloorGrid before = TestFloors.CreateTwoRoomsWithCorridor(out _);
            FloorGrid after = TestFloors.CreateTwoRoomsWithCorridor(out _);

            GridGenerator.SetWalls(after);

            AssertWallsExactlyAroundWalkableTiles(before, after);
        }

        [Test]
        public void SetWalls_LayoutWithCrossing_WallsExactlyAroundWalkableTiles()
        {
            // Piece 3x3 en (4,4), croisement 1x1 en (11,4) qui part aussi vers le nord, piece 3x3 en (18,4)
            FloorGrid Build()
            {
                var grid = new FloorGrid(23, 16);
                RoomCarver.CarveRoom(grid, new RoomData(new GridPosition(4, 4), 3, 3));
                RoomCarver.CarveRoom(grid, new RoomData(new GridPosition(18, 4), 3, 3));
                RoomCarver.CarveRoom(grid, new RoomData(new GridPosition(11, 11), 3, 3));
                for (int x = 4; x <= 18; x++)
                    grid.SetTileType(new GridPosition(x, 4), TileType.Floor);
                for (int y = 4; y <= 11; y++)
                    grid.SetTileType(new GridPosition(11, y), TileType.Floor);
                return grid;
            }

            FloorGrid before = Build();
            FloorGrid after = Build();

            GridGenerator.SetWalls(after);

            AssertWallsExactlyAroundWalkableTiles(before, after);
        }

        [Test]
        public void SetWalls_NeverOverwritesFloor()
        {
            FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out _);
            int floorBefore = CountTiles(grid, TileType.Floor);

            GridGenerator.SetWalls(grid);

            Assert.That(CountTiles(grid, TileType.Floor), Is.EqualTo(floorBefore));
        }

        // ===================== TryPickEntryAndExitTiles =====================

        private static bool TryPick(FloorGrid grid, List<RoomData> rooms, int distanceMin, int seed)
            => TestTimeout.Run(() => GridGenerator.TryPickEntryAndExitTiles(grid, rooms, distanceMin, new Random(seed)));

        [Test]
        public void TryPickEntryAndExitTiles_WhenPossible_ReturnsTrue_AndPlacesOneEntryAndOneExit()
        {
            FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out List<RoomData> rooms);

            Assert.That(TryPick(grid, rooms, 5, 1), Is.True);

            Assert.That(CountTiles(grid, TileType.Entry), Is.EqualTo(1));
            Assert.That(CountTiles(grid, TileType.Exit), Is.EqualTo(1));
        }

        [Test]
        public void TryPickEntryAndExitTiles_EntryAndExit_InDifferentRooms_NeverOnADoor()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out List<RoomData> rooms);

                Assert.That(TryPick(grid, rooms, 5, seed), Is.True, $"Seed {seed}");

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
        public void TryPickEntryAndExitTiles_BfsDistance_IsAtLeastTheMinimum(int distanceMin)
        {
            for (int seed = 0; seed < 200; seed++)
            {
                FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out List<RoomData> rooms);

                Assert.That(TryPick(grid, rooms, distanceMin, seed), Is.True, $"Seed {seed}");

                int distance = DistanceMap.Bake(grid, grid.GetEntryPosition()).GetTileValue(grid.GetExitPosition());
                Assert.That(distance, Is.GreaterThanOrEqualTo(distanceMin), $"Seed {seed}");
            }
        }

        [Test]
        public void TryPickEntryAndExitTiles_EveryEligibleTileCanBePicked()
        {
            // Distance min 5 : toutes les paires de cases eligibles A-B conviennent (7 a 11).
            // 2 pieces x 5 cases eligibles (centre + 4 coins) : toutes doivent sortir un jour,
            // comme entree et comme sortie
            var entries = new HashSet<GridPosition>();
            var exits = new HashSet<GridPosition>();

            for (int seed = 0; seed < SEED_COUNT; seed++)
            {
                FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out List<RoomData> rooms);
                TryPick(grid, rooms, 5, seed);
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
        public void TryPickEntryAndExitTiles_OnlySomeEntriesHaveAValidExit_PicksOneOfThem()
        {
            // Distance min 10 : seules les cases eligibles du cote "loin" de chaque piece ont une sortie valide.
            // Piece A : (3,3) et (3,5). Piece B : (12,3) et (12,5).
            // Les autres (centres, coins cote couloir) n'ont aucune sortie a 10 cases ou plus (max 9) :
            // le tirage ne doit jamais les retenir comme entree, et ne doit jamais echouer.
            var validEntries = new[]
            {
                new GridPosition(3, 3), new GridPosition(3, 5), new GridPosition(12, 3), new GridPosition(12, 5)
            };

            for (int seed = 0; seed < 200; seed++)
            {
                FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out List<RoomData> rooms);

                Assert.That(TryPick(grid, rooms, 10, seed), Is.True, $"Seed {seed}");
                Assert.That(validEntries.Contains(grid.GetEntryPosition()), Is.True, $"Seed {seed} : entree sans sortie valide");
            }
        }

        [Test]
        public void TryPickEntryAndExitTiles_DistanceExactlyEqualToMinimum_IsAccepted()
        {
            // Distance max entre deux cases eligibles de A et B : 11, atteinte seulement par
            // (3,3)/(3,5) <-> (12,3)/(12,5). Avec un minimum de 11, ces paires doivent etre acceptees.
            FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out List<RoomData> rooms);

            Assert.That(TryPick(grid, rooms, 11, 1), Is.True);

            int distance = DistanceMap.Bake(grid, grid.GetEntryPosition()).GetTileValue(grid.GetExitPosition());
            Assert.That(distance, Is.EqualTo(11));
        }

        [Test]
        public void TryPickEntryAndExitTiles_SingleRoom_Throws()
        {
            // Moins de 2 pieces = bug en amont (la garde de BaseLayerDto l'empeche), pas une situation de jeu
            FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out List<RoomData> rooms);
            var oneRoom = new List<RoomData> { rooms[0] };

            Assert.Throws<ArgumentOutOfRangeException>(() => TryPick(grid, oneRoom, 5, 1));
        }

        [Test]
        public void TryPickEntryAndExitTiles_NoRoom_Throws()
        {
            FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out _);

            Assert.Throws<ArgumentOutOfRangeException>(() => TryPick(grid, new List<RoomData>(), 5, 1));
        }

        [Test]
        public void TryPickEntryAndExitTiles_MinDistanceImpossible_ReturnsFalse()
        {
            FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out List<RoomData> rooms);

            Assert.That(TryPick(grid, rooms, 1000, 1), Is.False);
        }

        [Test]
        public void TryPickEntryAndExitTiles_WhenItFails_GridHasNoEntryNorExit()
        {
            FloorGrid grid = TestFloors.CreateTwoRoomsWithCorridor(out List<RoomData> rooms);

            TryPick(grid, rooms, 1000, 1);

            Assert.That(CountTiles(grid, TileType.Entry), Is.EqualTo(0));
            Assert.That(CountTiles(grid, TileType.Exit), Is.EqualTo(0));
        }
    }
}