using System;
using FutharksAdventure.Core;
using NUnit.Framework;

namespace FutharksAdventure.Tests
{
    public class DistanceMapTests
    {
        private const int U = DistanceMap.UNREACHABLE;

        private static GridPosition P(int x, int y) => new GridPosition(x, y);

        /// <summary>
        /// Construit une carte à partir de lignes lisibles à l'écran :
        /// la première ligne est le haut (y max), la dernière est le bas (y = 0).
        /// </summary>
        private static DistanceMap FromRows(params int[][] rows)
        {
            int height = rows.Length;
            int width = rows[0].Length;
            var distances = new int[width, height];

            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    distances[x, y] = rows[height - 1 - y][x];

            return new DistanceMap(distances);
        }

        // 5x5, cible en (2,2), entourée de cases inaccessibles
        private static DistanceMap RoomMap() => FromRows(
            new[] { U, U, U, U, U },   // y = 4
            new[] { U, 2, 1, 2, U },   // y = 3
            new[] { U, 1, 0, 1, U },   // y = 2
            new[] { U, 2, 1, 2, U },   // y = 1
            new[] { U, U, U, U, U });  // y = 0

        // 5x3, couloir horizontal, cible en (1,1)
        private static DistanceMap CorridorMap() => FromRows(
            new[] { U, U, U, U, U },   // y = 2
            new[] { U, 0, 1, 2, U },   // y = 1
            new[] { U, U, U, U, U });  // y = 0

        // --- Bake : distances ---

        [Test]
        public void Bake_Target_IsAtZero()
        {
            var map = DistanceMap.Bake(TestFloors.CreateRoom7x7(), P(4, 4));

            Assert.That(map.GetTileValue(P(4, 4)), Is.EqualTo(0));
        }

        [TestCase(4, 7, 3)] // tout droit au nord
        [TestCase(7, 7, 6)] // coin : 3 + 3
        [TestCase(1, 1, 6)] // coin oppose
        [TestCase(5, 4, 1)] // voisine directe
        public void Bake_OpenRoom_EqualsStepCount(int x, int y, int expected)
        {
            var map = DistanceMap.Bake(TestFloors.CreateRoom7x7(), P(4, 4));

            Assert.That(map.GetTileValue(P(x, y)), Is.EqualTo(expected));
        }

        [Test]
        public void Bake_Corridor_CountsSteps()
        {
            var map = DistanceMap.Bake(TestFloors.CreateCorridor3x1(), P(1, 1));

            Assert.That(map.GetTileValue(P(3, 1)), Is.EqualTo(2));
        }

        [Test]
        public void Bake_WallInTheWay_GoesAround()
        {
            // (2,1) -> (2,7) : 6, -> (6,7) : 4, -> (6,1) : 6  => 16
            var map = DistanceMap.Bake(TestFloors.CreateRoom7x7SplitByWall(), P(6, 1));

            Assert.That(map.GetTileValue(P(2, 1)), Is.EqualTo(16));
        }

        // --- Bake : cases inaccessibles ---

        [Test]
        public void Bake_WallTile_IsUnreachable()
        {
            var map = DistanceMap.Bake(TestFloors.CreateRoom7x7SplitByWall(), P(6, 1));

            Assert.That(map.GetTileValue(P(4, 3)), Is.EqualTo(U));
        }

        [Test]
        public void Bake_EmptyTile_IsUnreachable()
        {
            var map = DistanceMap.Bake(TestFloors.CreateCorridor3x1(), P(1, 1));

            Assert.That(map.GetTileValue(P(0, 0)), Is.EqualTo(U));
        }

        [Test]
        public void Bake_UnconnectedRoom_IsUnreachable()
        {
            var map = DistanceMap.Bake(TestFloors.CreateTwoUnconnectedRooms(), P(2, 2));

            Assert.That(map.GetTileValue(P(6, 2)), Is.EqualTo(U));
        }

        // --- Bake : gardes ---

        [Test]
        public void Bake_TargetOnWall_Throws()
        {
            Assert.That(() => DistanceMap.Bake(TestFloors.CreateRoom7x7(), P(0, 0)),
                Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void Bake_TargetOutsideGrid_Throws()
        {
            Assert.That(() => DistanceMap.Bake(TestFloors.CreateRoom7x7(), P(-1, -1)),
                Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void Bake_NullGrid_Throws()
        {
            Assert.That(() => DistanceMap.Bake(null, P(4, 4)),
                Throws.TypeOf<ArgumentNullException>());
        }

        // --- GetTileValue ---

        [TestCase(2, 2, 0)]
        [TestCase(2, 3, 1)]
        [TestCase(1, 3, 2)]
        public void GetTileValue_ReturnsStoredValue(int x, int y, int expected)
        {
            Assert.That(RoomMap().GetTileValue(P(x, y)), Is.EqualTo(expected));
        }

        [Test]
        public void GetTileValue_UnreachableTile_ReturnsUnreachable()
        {
            Assert.That(RoomMap().GetTileValue(P(0, 0)), Is.EqualTo(U));
        }

        [TestCase(-1, 0)]
        [TestCase(0, -1)]
        [TestCase(5, 0)]
        [TestCase(0, 3)]
        public void GetTileValue_OutsideMap_Throws(int x, int y)
        {
            Assert.That(() => CorridorMap().GetTileValue(P(x, y)),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        // --- GetDirectionsValues : contenu ---

        [Test] // les 4 cardinales, dans l'ordre de AllCardinals, U compris, jamais None
        public void GetDirectionsValues_ReturnsAllDirectionsInOrderWithTheirValues()
        {
            // (1,3) : Nord (1,4) = U, Est (2,3) = 1, Sud (1,2) = 1, Ouest (0,3) = U
            Assert.That(RoomMap().GetDirectionsValues(P(1, 3)), Is.EqualTo(new[]
            {
                (Direction.None, 2),
                (Direction.North, U),
                (Direction.East, 1),
                (Direction.South, 1),
                (Direction.West, U)
            }));
        }

        [Test]
        public void GetDirectionsValues_Corridor_ShowsCloserAndFurther()
        {
            // (2,1) est a 1 : Ouest (1,1) = 0 (la cible), Est (3,1) = 2
            Assert.That(CorridorMap().GetDirectionsValues(P(2, 1)), Is.EqualTo(new[]
            {
                (Direction.None, 1),
                (Direction.North, U),
                (Direction.East, 2),
                (Direction.South, U),
                (Direction.West, 0)
            }));
        }

        // --- GetDirectionsValues : erreurs ---
        [Test]
        public void GetDirectionsValues_FromTarget_Throws()
        {
            Assert.That(() => RoomMap().GetDirectionsValues(P(2, 2)),
                Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void GetDirectionsValues_FromUnreachableTile_Throws()
        {
            // (3,3) est U, ses voisines Ouest (2,3) et Sud (3,2) sont a 1
            var map = FromRows(
                new[] { U, U, U, U, U },
                new[] { U, 2, 1, U, U },
                new[] { U, 1, 0, 1, U },
                new[] { U, 2, 1, 2, U },
                new[] { U, U, U, U, U });

            Assert.That(() => map.GetDirectionsValues(P(3, 3)),
                Throws.TypeOf<ArgumentException>());
        }

        [TestCase(-1, 2)]
        [TestCase(5, 2)]
        public void GetDirectionsValues_FromOutsideMap_Throws(int x, int y)
        {
            Assert.That(() => RoomMap().GetDirectionsValues(P(x, y)),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test]
        public void GetDirectionsValues_TileOnBorder_Throws()
        {
            // (0,1) est au bord : sa voisine Ouest (-1,1) est hors carte.
            // Le générateur entoure toujours le sol de murs : ce cas révèle un bug.
            var map = FromRows(
                new[] { U, U, U },
                new[] { 1, 0, U },
                new[] { U, U, U });

            Assert.That(() => map.GetDirectionsValues(P(0, 1)),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        // --- Gardes ---

        [Test]
        public void Constructor_NullArray_Throws()
        {
            Assert.That(() => new DistanceMap(null), Throws.TypeOf<ArgumentNullException>());
        }
    }
}