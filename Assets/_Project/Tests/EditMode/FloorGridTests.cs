using FutharksAdventure.Core;
using NUnit.Framework;
using System;

namespace FutharksAdventure.Tests
{
    public class FloorGridTests
    {
        private const int Width = 6;
        private const int Height = 4;

        private static readonly GridPosition EntryPos = new GridPosition(1, 1);
        private static readonly GridPosition ExitPos = new GridPosition(4, 2);

        private static FloorGrid CreateGrid()
        {
            return new FloorGrid(Width, Height);
        }

        /// <summary>Grille dont toutes les cases sont du Floor.</summary>
        private static FloorGrid CreateFloorGrid()
        {
            var grid = CreateGrid();
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                    grid.SetTileType(new GridPosition(x, y), TileType.Floor);
            return grid;
        }

        /// <summary>Grille de Floor avec entree en EntryPos et sortie en ExitPos.</summary>
        private static FloorGrid CreateGridWithEntryAndExit()
        {
            var grid = CreateFloorGrid();
            grid.SetEntryAndExit(EntryPos, ExitPos);
            return grid;
        }

        [Test]
        public void Constructor_StoresSize()
        {
            var grid = CreateGrid();

            Assert.AreEqual(Width, grid.Width);
            Assert.AreEqual(Height, grid.Height);
        }

        [TestCase(0, 0, true)]
        [TestCase(5, 3, true)]
        [TestCase(2, 1, true)]
        [TestCase(-1, 0, false)]
        [TestCase(0, -1, false)]
        [TestCase(6, 0, false)]
        [TestCase(0, 4, false)]
        public void IsInGrid_Position_ReturnsExpected(int x, int y, bool expected)
        {
            var grid = CreateGrid();

            bool result = grid.IsInGrid(new GridPosition(x, y));

            Assert.AreEqual(expected, result);
        }

        [Test]
        public void NewGrid_AllTilesAreEmpty()
        {
            var grid = CreateGrid();

            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    Assert.AreEqual(TileType.Empty, grid.GetTileType(new GridPosition(x, y)));
                }
            }
        }

        [Test]
        public void SetTileType_ThenGetTileType_ReturnsWrittenValue()
        {
            var grid = CreateGrid();
            var position = new GridPosition(5, 3);

            grid.SetTileType(position, TileType.Wall);

            Assert.AreEqual(TileType.Wall, grid.GetTileType(position));
        }

        [Test]
        public void SetTileType_DoesNotChangeOtherTiles()
        {
            var grid = CreateGrid();

            grid.SetTileType(new GridPosition(2, 1), TileType.Floor);

            Assert.AreEqual(TileType.Empty, grid.GetTileType(new GridPosition(1, 2)));
            Assert.AreEqual(TileType.Empty, grid.GetTileType(new GridPosition(3, 1)));
            Assert.AreEqual(TileType.Empty, grid.GetTileType(new GridPosition(3, 3)));
        }

        [TestCase(-1, 0)]
        [TestCase(6, 0)]
        [TestCase(0, 4)]
        public void GetTileType_OutsideGrid_ReturnsEmpty(int x, int y)
        {
            var grid = CreateGrid();

            Assert.AreEqual(TileType.Empty, grid.GetTileType(new GridPosition(x, y)));
        }

        [TestCase(-1, 0)]
        [TestCase(6, 0)]
        [TestCase(0, 4)]
        public void SetTileType_OutsideGrid_Throws(int x, int y)
        {
            var grid = CreateGrid();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => grid.SetTileType(new GridPosition(x, y), TileType.Floor));
        }

        [TestCase(TileType.Empty, false)]
        [TestCase(TileType.Floor, true)]
        [TestCase(TileType.Wall, false)]
        public void IsWalkable_ByTileType_ReturnsExpected(TileType type, bool expected)
        {
            var grid = CreateGrid();
            var position = new GridPosition(2, 1);
            grid.SetTileType(position, type);

            Assert.AreEqual(expected, grid.IsWalkable(position));
        }

        [Test]
        public void IsWalkable_EntryAndExit_ReturnsTrue()
        {
            var grid = CreateGridWithEntryAndExit();

            Assert.That(grid.IsWalkable(EntryPos), Is.True, "Entry");
            Assert.That(grid.IsWalkable(ExitPos), Is.True, "Exit");
        }

        [TestCase(-1, 0)]
        [TestCase(6, 0)]
        [TestCase(0, 4)]
        public void IsWalkable_OutsideGrid_ReturnsFalse(int x, int y)
        {
            var grid = CreateGrid();

            Assert.IsFalse(grid.IsWalkable(new GridPosition(x, y)));
        }

        [TestCase(0, 4)]
        [TestCase(6, 0)]
        [TestCase(-1, 4)]
        [TestCase(6, -1)]
        public void Constructor_NonPositiveSize_Throws(int width, int height)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new FloorGrid(width, height));
        }

        // --- Entree et sortie (Phase 5.2) ---

        [Test]
        public void SetEntryAndExit_WritesBothTiles()
        {
            var grid = CreateGridWithEntryAndExit();

            Assert.That(grid.GetTileType(EntryPos), Is.EqualTo(TileType.Entry));
            Assert.That(grid.GetTileType(ExitPos), Is.EqualTo(TileType.Exit));
        }

        [Test]
        public void SetEntryAndExit_PositionsAreReturnedByTheGetters()
        {
            var grid = CreateGridWithEntryAndExit();

            Assert.That(grid.GetEntryPosition(), Is.EqualTo(EntryPos));
            Assert.That(grid.GetExitPosition(), Is.EqualTo(ExitPos));
        }

        [Test]
        public void SetEntryAndExit_DoesNotChangeOtherTiles()
        {
            var grid = CreateGridWithEntryAndExit();

            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                {
                    var pos = new GridPosition(x, y);
                    if (pos != EntryPos && pos != ExitPos)
                        Assert.That(grid.GetTileType(pos), Is.EqualTo(TileType.Floor), $"Case ({x},{y})");
                }
        }

        [Test]
        public void GetEntryPosition_BeforeSetEntryAndExit_Throws()
        {
            var grid = CreateFloorGrid();

            Assert.Throws<InvalidOperationException>(() => grid.GetEntryPosition());
        }

        [Test]
        public void GetExitPosition_BeforeSetEntryAndExit_Throws()
        {
            var grid = CreateFloorGrid();

            Assert.Throws<InvalidOperationException>(() => grid.GetExitPosition());
        }

        [Test]
        public void SetEntryAndExit_CalledTwice_Throws()
        {
            var grid = CreateGridWithEntryAndExit();

            Assert.Throws<InvalidOperationException>(
                () => grid.SetEntryAndExit(new GridPosition(0, 0), new GridPosition(5, 3)));
        }

        [Test]
        public void SetEntryAndExit_SamePosition_Throws()
        {
            var grid = CreateFloorGrid();

            Assert.Throws<ArgumentException>(() => grid.SetEntryAndExit(EntryPos, EntryPos));
        }

        [TestCase(-1, 0)]
        [TestCase(6, 0)]
        [TestCase(0, 4)]
        public void SetEntryAndExit_OutsideGrid_Throws(int x, int y)
        {
            var grid = CreateFloorGrid();
            var outside = new GridPosition(x, y);

            Assert.Throws<ArgumentOutOfRangeException>(() => grid.SetEntryAndExit(outside, ExitPos), "Entree hors grille");
            Assert.Throws<ArgumentOutOfRangeException>(() => grid.SetEntryAndExit(EntryPos, outside), "Sortie hors grille");
        }

        [TestCase(TileType.Empty)]
        [TestCase(TileType.Wall)]
        public void SetEntryAndExit_OnNonFloorTile_Throws(TileType type)
        {
            var grid = CreateFloorGrid();
            var blocked = new GridPosition(3, 3);
            grid.SetTileType(blocked, type);

            Assert.Throws<ArgumentException>(() => grid.SetEntryAndExit(blocked, ExitPos), "Entree");
            Assert.Throws<ArgumentException>(() => grid.SetEntryAndExit(EntryPos, blocked), "Sortie");
        }

        [Test]
        public void SetEntryAndExit_WhenRefused_ChangesNothing_AndCanBeCalledAgain()
        {
            var grid = CreateFloorGrid();
            var wall = new GridPosition(3, 3);
            grid.SetTileType(wall, TileType.Wall);

            // Entree valide, sortie refusee : rien ne doit etre ecrit, pas meme l'entree
            Assert.Throws<ArgumentException>(() => grid.SetEntryAndExit(EntryPos, wall));

            Assert.That(grid.GetTileType(EntryPos), Is.EqualTo(TileType.Floor), "L'entree a ete ecrite malgre le refus");
            Assert.Throws<InvalidOperationException>(() => grid.GetEntryPosition());

            // Un appel refuse ne compte pas comme "deja appele"
            Assert.DoesNotThrow(() => grid.SetEntryAndExit(EntryPos, ExitPos));
        }

        [TestCase(TileType.Entry)]
        [TestCase(TileType.Exit)]
        public void SetTileType_WritingEntryOrExit_Throws(TileType type)
        {
            var grid = CreateFloorGrid();
            var position = new GridPosition(2, 1);

            Assert.Throws<ArgumentException>(() => grid.SetTileType(position, type));
            Assert.That(grid.GetTileType(position), Is.EqualTo(TileType.Floor), "La case a ete modifiee");
        }

        [TestCase(TileType.Floor)]
        [TestCase(TileType.Wall)]
        [TestCase(TileType.Empty)]
        public void SetTileType_OverEntryOrExitTile_Throws(TileType type)
        {
            var grid = CreateGridWithEntryAndExit();

            Assert.Throws<InvalidOperationException>(() => grid.SetTileType(EntryPos, type), "Sur l'entree");
            Assert.Throws<InvalidOperationException>(() => grid.SetTileType(ExitPos, type), "Sur la sortie");

            Assert.That(grid.GetTileType(EntryPos), Is.EqualTo(TileType.Entry));
            Assert.That(grid.GetTileType(ExitPos), Is.EqualTo(TileType.Exit));
        }
    }
}