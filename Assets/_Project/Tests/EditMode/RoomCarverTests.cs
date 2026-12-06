using System;
using NUnit.Framework;
using FutharksAdventure.Core;

namespace FutharksAdventure.Tests
{
    public class RoomCarverTests
    {
        // Grille 9x9 vide. Piece 3x3 dont le centre est en (3, 3) :
        // interieur de (2,2) a (4,4). CarveRoom ne pose plus de murs (post-process du GridGenerator).
        private FloorGrid _grid;

        [SetUp]
        public void SetUp()
        {
            _grid = new FloorGrid(9, 9);
        }

        private TileType TileAt(int x, int y) => _grid.GetTileType(new GridPosition(x, y));

        private void AssertGridUnchanged()
        {
            for (int x = 0; x < _grid.Width; x++)
                for (int y = 0; y < _grid.Height; y++)
                    Assert.That(TileAt(x, y), Is.EqualTo(TileType.Empty), $"La grille a ete modifiee en ({x},{y})");
        }

        [Test]
        public void CarveRoom_FillsInteriorWithFloor()
        {
            RoomCarver.CarveRoom(_grid, new RoomData(new GridPosition(3, 3), 3, 3));

            for (int x = 2; x <= 4; x++)
                for (int y = 2; y <= 4; y++)
                    Assert.That(TileAt(x, y), Is.EqualTo(TileType.Floor), $"Case ({x},{y})");
        }

        [Test]
        public void CarveRoom_WritesOnlyFloor_NoWallAnywhere()
        {
            RoomCarver.CarveRoom(_grid, new RoomData(new GridPosition(3, 3), 3, 3));

            for (int x = 0; x < 9; x++)
                for (int y = 0; y < 9; y++)
                    Assert.That(TileAt(x, y), Is.Not.EqualTo(TileType.Wall), $"Case ({x},{y})");
        }

        [Test]
        public void CarveRoom_DoesNotTouchTilesOutsideTheInterior()
        {
            RoomCarver.CarveRoom(_grid, new RoomData(new GridPosition(3, 3), 3, 3));

            // Anneau juste autour de l'interieur : de (1,1) a (5,5)
            for (int x = 1; x <= 5; x++)
                for (int y = 1; y <= 5; y++)
                {
                    bool isInterior = x >= 2 && x <= 4 && y >= 2 && y <= 4;
                    if (!isInterior)
                        Assert.That(TileAt(x, y), Is.EqualTo(TileType.Empty), $"Case ({x},{y})");
                }
        }

        [Test]
        public void CarveRoom_OneTileRoom_CarvesOnlyTheCentre()
        {
            RoomCarver.CarveRoom(_grid, new RoomData(new GridPosition(3, 3), 1, 1));

            int floorCount = 0;
            for (int x = 0; x < 9; x++)
                for (int y = 0; y < 9; y++)
                    if (TileAt(x, y) == TileType.Floor)
                        floorCount++;

            Assert.That(TileAt(3, 3), Is.EqualTo(TileType.Floor));
            Assert.That(floorCount, Is.EqualTo(1));
        }

        [Test]
        public void CarveRoom_RectangularRoom_UsesWidthAndHeightSeparately()
        {
            // Interieur 7x3 centre en (5,3) : x de 2 a 8, y de 2 a 4
            var grid = new FloorGrid(11, 7);

            RoomCarver.CarveRoom(grid, new RoomData(new GridPosition(5, 3), 7, 3));

            Assert.That(grid.GetTileType(new GridPosition(2, 2)), Is.EqualTo(TileType.Floor), "Coin bas-gauche");
            Assert.That(grid.GetTileType(new GridPosition(8, 4)), Is.EqualTo(TileType.Floor), "Coin haut-droit");
            Assert.That(grid.GetTileType(new GridPosition(1, 3)), Is.EqualTo(TileType.Empty), "Juste a l'ouest");
            Assert.That(grid.GetTileType(new GridPosition(9, 3)), Is.EqualTo(TileType.Empty), "Juste a l'est");
            Assert.That(grid.GetTileType(new GridPosition(5, 1)), Is.EqualTo(TileType.Empty), "Juste au sud");
            Assert.That(grid.GetTileType(new GridPosition(5, 5)), Is.EqualTo(TileType.Empty), "Juste au nord");
        }

        [Test]
        public void CarveRoom_InteriorTouchingTheGridBorder_IsValid()
        {
            // Plus de mur a faire tenir : l'interieur peut aller jusqu'au bord
            RoomCarver.CarveRoom(_grid, new RoomData(new GridPosition(1, 1), 3, 3));

            Assert.That(TileAt(0, 0), Is.EqualTo(TileType.Floor));
            Assert.That(TileAt(2, 2), Is.EqualTo(TileType.Floor));
        }

        [TestCase(2, 3)]
        [TestCase(3, 4)]
        [TestCase(0, 3)]
        [TestCase(3, -1)]
        public void CarveRoom_WithEvenOrNonPositiveSize_ThrowsAndChangesNothing(int width, int height)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => RoomCarver.CarveRoom(_grid, new RoomData(new GridPosition(3, 3), width, height)));

            AssertGridUnchanged();
        }

        [TestCase(0, 3)] // interieur West en x = -1
        [TestCase(3, 0)] // interieur South en y = -1
        [TestCase(8, 3)] // interieur East en x = 9
        [TestCase(3, 8)] // interieur North en y = 9
        public void CarveRoom_WhenInteriorWouldLeaveTheGrid_ThrowsAndChangesNothing(int centreX, int centreY)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => RoomCarver.CarveRoom(_grid, new RoomData(new GridPosition(centreX, centreY), 3, 3)));

            AssertGridUnchanged();
        }

        [Test]
        public void CarveRoom_NullGrid_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => RoomCarver.CarveRoom(null, new RoomData(new GridPosition(3, 3), 3, 3)));
        }
    }
}