using FutharksAdventure.Core;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FutharksAdventure.Tests
{
    /// <summary>
    /// Tests de GridGenerator.GenerateFloor, uniquement par sa sortie publique (FloorData).
    /// Reglages par defaut (TestFactory.CreateBaseLayerDto) : pieces de 3 a 7, 3x3 pieces,
    /// grille 23x23, centres en 4, 11 et 18 sur chaque axe, distance entree-sortie >= 5.
    /// Un croisement 1x1 n'est pas une piece : il n'apparait pas dans RoomsData.
    /// Les tests avec croisements utilisent 10 % de chances (max 2 par etage).
    /// Chaque generation passe par TestTimeout : si elle ne rend pas la main, le test echoue
    /// au lieu de bloquer Unity.
    /// </summary>
    public class GridGeneratorTests
    {
        private const int SEED_COUNT = 1000;
        private const int MANY_SEEDS_TIMEOUT_MS = 20000;
        private static readonly int[] CentreCoords = { 4, 11, 18 };

        // --- Outils ---

        private static FloorData Generate(int seed, BaseLayerDto dto)
            => TestTimeout.Run(() => GridGenerator.GenerateFloor(dto, new Random(seed)));

        private static FloorData Generate(int seed) => Generate(seed, TestFactory.CreateBaseLayerDto());

        /// <summary>Genere un etage par seed (0 a SEED_COUNT - 1) et applique la verification a chacun.</summary>
        private static void ForManySeeds(BaseLayerDto dto, Action<int, FloorData> check)
        {
            TestTimeout.Run(() =>
            {
                for (int seed = 0; seed < SEED_COUNT; seed++)
                    check(seed, GridGenerator.GenerateFloor(dto, new Random(seed)));
            }, MANY_SEEDS_TIMEOUT_MS);
        }

        private static void ForManySeeds(Action<int, FloorData> check)
            => ForManySeeds(TestFactory.CreateBaseLayerDto(), check);

        private static IEnumerable<GridPosition> AllPositions(FloorGrid grid)
        {
            for (int x = 0; x < grid.Width; x++)
                for (int y = 0; y < grid.Height; y++)
                    yield return new GridPosition(x, y);
        }

        private static IEnumerable<GridPosition> Neighbours8(GridPosition pos)
        {
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                    if (dx != 0 || dy != 0)
                        yield return new GridPosition(pos.X + dx, pos.Y + dy);
        }

        private static IEnumerable<GridPosition> RoomTiles(RoomData room)
        {
            for (int x = room.MinX; x <= room.MaxX; x++)
                for (int y = room.MinY; y <= room.MaxY; y++)
                    yield return new GridPosition(x, y);
        }

        /// <summary>
        /// Case sur une des lignes qui relient les centres (gabarit des 12 couloirs, reglages par defaut).
        /// </summary>
        private static bool IsOnCorridorLine(GridPosition pos)
        {
            int first = CentreCoords[0];
            int last = CentreCoords[CentreCoords.Length - 1];

            bool onRow = CentreCoords.Contains(pos.Y) && pos.X >= first && pos.X <= last;
            bool onColumn = CentreCoords.Contains(pos.X) && pos.Y >= first && pos.Y <= last;
            return onRow || onColumn;
        }

        private static int IndexOfRoomContaining(FloorData floor, GridPosition pos)
        {
            for (int i = 0; i < floor.RoomsData.Count; i++)
                if (floor.RoomsData[i].Contains(pos))
                    return i;
            return -1;
        }

        private static int CountTiles(FloorGrid grid, TileType type)
            => AllPositions(grid).Count(p => grid.GetTileType(p) == type);

        // --- Gardes ---

        [Test]
        public void GenerateFloor_NullRandom_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => TestTimeout.Run(() => GridGenerator.GenerateFloor(TestFactory.CreateBaseLayerDto(), null)));
        }

        // --- Taille et gabarit ---

        [TestCase(7, 3, 23)]
        [TestCase(5, 2, 12)]
        [TestCase(7, 4, 30)]
        public void GenerateFloor_GridSize_IsMaxRoomSizeTimesRoomsPlusTwoBorders(int maxRoomSize, int nbRooms, int expectedSize)
        {
            var dto = TestFactory.CreateBaseLayerDto(maxRoomSize: maxRoomSize, nbRoomsInLength: nbRooms);

            FloorGrid grid = Generate(1, dto).FloorGrid;

            Assert.That(grid.Width, Is.EqualTo(expectedSize));
            Assert.That(grid.Height, Is.EqualTo(expectedSize));
        }

        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        public void GenerateFloor_RoomCount_IsRoomsInLengthSquared(int nbRooms)
        {
            var dto = TestFactory.CreateBaseLayerDto(nbRoomsInLength: nbRooms);

            Assert.That(Generate(1, dto).RoomsData.Count, Is.EqualTo(nbRooms * nbRooms));
        }

        [Test]
        public void GenerateFloor_RoomCentres_AreTheFixedGrid()
        {
            var expected = new List<GridPosition>();
            foreach (int x in CentreCoords)
                foreach (int y in CentreCoords)
                    expected.Add(new GridPosition(x, y));

            List<GridPosition> centres = Generate(1).RoomsData.Select(r => r.Centre).ToList();

            Assert.That(centres, Is.EquivalentTo(expected));
        }

        // --- Pieces et croisements ---

        [Test]
        public void GenerateFloor_WithCrossings_RoomCountStaysBetweenNineMinusMaxAndNine()
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 10);

            ForManySeeds(dto, (seed, floor) =>
                Assert.That(floor.RoomsData.Count, Is.InRange(9 - dto.MaxNb1x1, 9), $"Seed {seed}"));
        }

        [Test]
        public void GenerateFloor_RoomSizes_AreOddAndWithinBounds()
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 10);

            ForManySeeds(dto, (seed, floor) =>
            {
                foreach (RoomData room in floor.RoomsData)
                {
                    Assert.That(room.Width, Is.InRange(3, 7), $"Seed {seed} : largeur");
                    Assert.That(room.Height, Is.InRange(3, 7), $"Seed {seed} : hauteur");
                    Assert.That(room.Width % 2, Is.EqualTo(1), $"Seed {seed} : largeur paire");
                    Assert.That(room.Height % 2, Is.EqualTo(1), $"Seed {seed} : hauteur paire");
                }
            });
        }

        [Test]
        public void GenerateFloor_RoomCentres_AreDistinctCentresOfTheGrid()
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 10);
            var centres = new List<GridPosition>();
            foreach (int x in CentreCoords)
                foreach (int y in CentreCoords)
                    centres.Add(new GridPosition(x, y));

            ForManySeeds(dto, (seed, floor) =>
            {
                Assert.That(floor.RoomsData.Select(r => r.Centre), Is.Unique, $"Seed {seed}");
                Assert.That(floor.RoomsData.Select(r => r.Centre), Is.SubsetOf(centres), $"Seed {seed}");
            });
        }

        [Test]
        public void GenerateFloor_EveryAllowedSizeAppears_ForWidthAndHeight()
        {
            var widths = new HashSet<int>();
            var heights = new HashSet<int>();

            ForManySeeds((seed, floor) =>
            {
                foreach (RoomData room in floor.RoomsData)
                {
                    widths.Add(room.Width);
                    heights.Add(room.Height);
                }
            });

            Assert.That(widths, Is.EquivalentTo(new[] { 3, 5, 7 }), "Largeurs");
            Assert.That(heights, Is.EquivalentTo(new[] { 3, 5, 7 }), "Hauteurs");
        }

        [Test]
        public void GenerateFloor_ChancesOf1x1Zero_EveryCentreIsARoom()
        {
            ForManySeeds((seed, floor) =>
                Assert.That(floor.RoomsData.Count, Is.EqualTo(9), $"Seed {seed}"));
        }

        [Test]
        public void GenerateFloor_ChancesOf1x1Positive_MakesCrossingsSometimes()
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 10);
            int crossings = 0;

            ForManySeeds(dto, (seed, floor) => crossings += 9 - floor.RoomsData.Count);

            Assert.That(crossings, Is.GreaterThan(0));
        }

        [Test]
        public void GenerateFloor_ChancesOf1x1Hundred_KeepsExactlyNineMinusMaxRooms()
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 100, maxNb1x1: 2);

            ForManySeeds(dto, (seed, floor) =>
                Assert.That(floor.RoomsData.Count, Is.EqualTo(7), $"Seed {seed}"));
        }

        [Test]
        public void GenerateFloor_OnlyTwoRoomsLeft_StillGeneratesAValidFloor()
        {
            // Limite extreme (tests/debug) : 4 centres, 2 croisements => 2 pieces seulement
            var dto = TestFactory.CreateBaseLayerDto(nbRoomsInLength: 2, chancesOf1x1: 100, maxNb1x1: 2);

            ForManySeeds(dto, (seed, floor) =>
            {
                Assert.That(floor.RoomsData.Count, Is.EqualTo(2), $"Seed {seed}");
                Assert.DoesNotThrow(() => floor.FloorGrid.GetEntryPosition(), $"Seed {seed}");
            });
        }

        [Test]
        public void GenerateFloor_ManyCrossings_NeverThrows()
        {
            // Bien au-dela des reglages du SO (30 %, jusqu'a 7 croisements) : la generation doit toujours aboutir
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 30, maxNb1x1: 7);

            Assert.DoesNotThrow(() => ForManySeeds(dto, (seed, floor) => { }));
        }

        [Test]
        public void GenerateFloor_MinEqualsMax_AllRoomsHaveThatSize()
        {
            var dto = TestFactory.CreateBaseLayerDto(minRoomSize: 5, maxRoomSize: 5);

            foreach (RoomData room in Generate(1, dto).RoomsData)
            {
                Assert.That(room.Width, Is.EqualTo(5));
                Assert.That(room.Height, Is.EqualTo(5));
            }
        }

        // --- Contenu de la grille ---

        [Test]
        public void GenerateFloor_EveryRoomTile_IsWalkable()
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 10);

            ForManySeeds(dto, (seed, floor) =>
            {
                foreach (RoomData room in floor.RoomsData)
                    foreach (GridPosition pos in RoomTiles(room))
                        Assert.That(floor.FloorGrid.IsWalkable(pos), Is.True, $"Seed {seed} : case {pos.X},{pos.Y}");
            });
        }

        [Test]
        public void GenerateFloor_CorridorLines_AreWalkable()
        {
            ForManySeeds((seed, floor) =>
            {
                foreach (GridPosition pos in AllPositions(floor.FloorGrid).Where(IsOnCorridorLine))
                    Assert.That(floor.FloorGrid.IsWalkable(pos), Is.True, $"Seed {seed} : case {pos.X},{pos.Y}");
            });
        }

        [Test]
        public void GenerateFloor_NothingWalkable_OutsideRoomsAndCorridors()
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 10);

            ForManySeeds(dto, (seed, floor) =>
            {
                foreach (GridPosition pos in AllPositions(floor.FloorGrid))
                {
                    if (!floor.FloorGrid.IsWalkable(pos)) continue;

                    bool expected = IsOnCorridorLine(pos) || IndexOfRoomContaining(floor, pos) >= 0;
                    Assert.That(expected, Is.True, $"Seed {seed} : case praticable inattendue {pos.X},{pos.Y}");
                }
            });
        }

        [Test]
        public void GenerateFloor_Border_IsNeverWalkable()
        {
            ForManySeeds((seed, floor) =>
            {
                FloorGrid grid = floor.FloorGrid;
                foreach (GridPosition pos in AllPositions(grid))
                {
                    bool onBorder = pos.X == 0 || pos.Y == 0 || pos.X == grid.Width - 1 || pos.Y == grid.Height - 1;
                    if (onBorder)
                        Assert.That(grid.IsWalkable(pos), Is.False, $"Seed {seed} : bordure {pos.X},{pos.Y}");
                }
            });
        }

        // --- Murs (post-process) ---

        [Test]
        public void GenerateFloor_NoEmptyTile_TouchesAWalkableTile_EightDirections()
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 10);

            ForManySeeds(dto, (seed, floor) =>
            {
                FloorGrid grid = floor.FloorGrid;
                foreach (GridPosition pos in AllPositions(grid))
                {
                    if (grid.GetTileType(pos) != TileType.Empty) continue;

                    foreach (GridPosition n in Neighbours8(pos))
                        Assert.That(grid.IsWalkable(n), Is.False,
                            $"Seed {seed} : case Empty {pos.X},{pos.Y} a cote de la case praticable {n.X},{n.Y}");
                }
            });
        }

        [Test]
        public void GenerateFloor_EveryWall_TouchesAWalkableTile_EightDirections()
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 10);

            ForManySeeds(dto, (seed, floor) =>
            {
                FloorGrid grid = floor.FloorGrid;
                foreach (GridPosition pos in AllPositions(grid))
                {
                    if (grid.GetTileType(pos) != TileType.Wall) continue;

                    Assert.That(Neighbours8(pos).Any(grid.IsWalkable), Is.True,
                        $"Seed {seed} : mur isole {pos.X},{pos.Y}");
                }
            });
        }

        // --- Entree et sortie ---

        [Test]
        public void GenerateFloor_HasExactlyOneEntryAndOneExit_MatchingTheGetters()
        {
            ForManySeeds((seed, floor) =>
            {
                FloorGrid grid = floor.FloorGrid;

                Assert.That(CountTiles(grid, TileType.Entry), Is.EqualTo(1), $"Seed {seed} : entrees");
                Assert.That(CountTiles(grid, TileType.Exit), Is.EqualTo(1), $"Seed {seed} : sorties");
                Assert.That(grid.GetTileType(grid.GetEntryPosition()), Is.EqualTo(TileType.Entry), $"Seed {seed}");
                Assert.That(grid.GetTileType(grid.GetExitPosition()), Is.EqualTo(TileType.Exit), $"Seed {seed}");
            });
        }

        [Test]
        public void GenerateFloor_EntryAndExit_AreInsideTwoDifferentRooms()
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 10);

            ForManySeeds(dto, (seed, floor) =>
            {
                int entryRoom = IndexOfRoomContaining(floor, floor.FloorGrid.GetEntryPosition());
                int exitRoom = IndexOfRoomContaining(floor, floor.FloorGrid.GetExitPosition());

                Assert.That(entryRoom, Is.GreaterThanOrEqualTo(0), $"Seed {seed} : entree hors piece (couloir)");
                Assert.That(exitRoom, Is.GreaterThanOrEqualTo(0), $"Seed {seed} : sortie hors piece (couloir)");
                Assert.That(entryRoom, Is.Not.EqualTo(exitRoom), $"Seed {seed} : meme piece");
            });
        }

        [Test]
        public void GenerateFloor_EntryAndExit_AreNeverOnADoor()
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 10);

            ForManySeeds(dto, (seed, floor) =>
            {
                GridPosition entry = floor.FloorGrid.GetEntryPosition();
                GridPosition exit = floor.FloorGrid.GetExitPosition();

                foreach (RoomData room in floor.RoomsData)
                {
                    Assert.That(room.IsDoor(entry), Is.False, $"Seed {seed} : entree sur une porte");
                    Assert.That(room.IsDoor(exit), Is.False, $"Seed {seed} : sortie sur une porte");
                }
            });
        }

        [Test]
        public void GenerateFloor_Exit_IsReachable_AndAtLeastMinDistanceAway()
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 10);

            ForManySeeds(dto, (seed, floor) =>
            {
                FloorGrid grid = floor.FloorGrid;
                DistanceMap distances = DistanceMap.Bake(grid, grid.GetEntryPosition());
                int distance = distances.GetTileValue(grid.GetExitPosition());

                Assert.That(distance, Is.Not.EqualTo(DistanceMap.UNREACHABLE), $"Seed {seed} : sortie inatteignable");
                Assert.That(distance, Is.GreaterThanOrEqualTo(dto.DistanceMinEntryExit), $"Seed {seed} : sortie trop proche");
            });
        }

        [Test]
        public void GenerateFloor_MinDistanceImpossible_ThrowsAfterMaxAttempts()
        {
            // Aucune paire possible : chaque essai echoue, puis exception une fois MaxGenerationAttempts epuise
            var dto = TestFactory.CreateBaseLayerDto(distanceMinEntryExit: 1000);

            Assert.Throws<InvalidOperationException>(() => Generate(1, dto));
        }

        // --- Determinisme ---

        [Test]
        public void GenerateFloor_SameSeed_SameFloor()
        {
            var dto = TestFactory.CreateBaseLayerDto(chancesOf1x1: 10);

            for (int seed = 0; seed < 20; seed++)
            {
                FloorData a = Generate(seed, dto);
                FloorData b = Generate(seed, dto);

                Assert.That(b.RoomsData, Is.EqualTo(a.RoomsData), $"Seed {seed} : pieces");
                foreach (GridPosition pos in AllPositions(a.FloorGrid))
                    Assert.That(b.FloorGrid.GetTileType(pos), Is.EqualTo(a.FloorGrid.GetTileType(pos)),
                        $"Seed {seed} : case {pos.X},{pos.Y}");
            }
        }

        [Test]
        public void GenerateFloor_DifferentSeeds_GiveDifferentFloors()
        {
            var seen = new HashSet<string>();

            for (int seed = 0; seed < 20; seed++)
            {
                FloorData floor = Generate(seed);
                string signature = string.Join(";", floor.RoomsData.Select(r => $"{r.Width}x{r.Height}"))
                    + $"|{floor.FloorGrid.GetEntryPosition().X},{floor.FloorGrid.GetEntryPosition().Y}"
                    + $"|{floor.FloorGrid.GetExitPosition().X},{floor.FloorGrid.GetExitPosition().Y}";

                Assert.That(seen.Add(signature), Is.True, $"Seed {seed} : etage identique a une seed precedente");
            }
        }
    }
}