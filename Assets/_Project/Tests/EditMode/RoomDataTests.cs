using System;
using NUnit.Framework;
using FutharksAdventure.Core;

namespace FutharksAdventure.Tests
{
    public class RoomDataTests
    {
        // Piece 5x3 centree en (10, 6) : x de 8 a 12, y de 5 a 7
        // Portes : North (10,7), South (10,5), East (12,6), West (8,6)
        private static RoomData CreateRoom5x3() => new RoomData(new GridPosition(10, 6), 5, 3);

        [Test]
        public void Constructor_StoresCentreAndSize()
        {
            RoomData room = CreateRoom5x3();

            Assert.That(room.Centre, Is.EqualTo(new GridPosition(10, 6)));
            Assert.That(room.Width, Is.EqualTo(5));
            Assert.That(room.Height, Is.EqualTo(3));
        }

        [Test]
        public void Bounds_AreComputedFromCentreAndSize()
        {
            RoomData room = CreateRoom5x3();

            Assert.That(room.MinX, Is.EqualTo(8));
            Assert.That(room.MaxX, Is.EqualTo(12));
            Assert.That(room.MinY, Is.EqualTo(5));
            Assert.That(room.MaxY, Is.EqualTo(7));
        }

        [TestCase(8, 5)]   // coin bas-gauche
        [TestCase(12, 7)]  // coin haut-droit
        [TestCase(10, 6)]  // centre
        [TestCase(12, 5)]  // coin bas-droit
        public void Contains_InteriorTile_ReturnsTrue(int x, int y)
        {
            Assert.That(CreateRoom5x3().Contains(new GridPosition(x, y)), Is.True);
        }

        [TestCase(7, 6)]   // juste a l'ouest
        [TestCase(13, 6)]  // juste a l'est
        [TestCase(10, 4)]  // juste au sud
        [TestCase(10, 8)]  // juste au nord
        [TestCase(7, 4)]   // diagonale exterieure
        public void Contains_OutsideTile_ReturnsFalse(int x, int y)
        {
            Assert.That(CreateRoom5x3().Contains(new GridPosition(x, y)), Is.False);
        }

        [TestCase(10, 7)]  // North
        [TestCase(10, 5)]  // South
        [TestCase(12, 6)]  // East
        [TestCase(8, 6)]   // West
        public void IsDoor_MiddleOfEachSide_ReturnsTrue(int x, int y)
        {
            Assert.That(CreateRoom5x3().IsDoor(new GridPosition(x, y)), Is.True);
        }

        [TestCase(10, 6)]  // centre
        [TestCase(8, 5)]   // coin
        [TestCase(9, 7)]   // bord North, hors milieu
        [TestCase(12, 7)]  // coin haut-droit
        [TestCase(10, 8)]  // devant la porte North, mais hors piece
        [TestCase(13, 6)]  // devant la porte East, mais hors piece
        public void IsDoor_OtherTiles_ReturnsFalse(int x, int y)
        {
            Assert.That(CreateRoom5x3().IsDoor(new GridPosition(x, y)), Is.False);
        }

        [Test]
        public void OneTileRoom_ItsOnlyTileIsADoor()
        {
            var room = new RoomData(new GridPosition(4, 4), 1, 1);

            Assert.That(room.Contains(new GridPosition(4, 4)), Is.True);
            Assert.That(room.IsDoor(new GridPosition(4, 4)), Is.True);
        }

        [Test]
        public void Room3x3_HasExactlyFourDoorsAndFiveOtherTiles()
        {
            var room = new RoomData(new GridPosition(4, 4), 3, 3);
            int doors = 0;
            int others = 0;

            for (int x = room.MinX; x <= room.MaxX; x++)
                for (int y = room.MinY; y <= room.MaxY; y++)
                {
                    if (room.IsDoor(new GridPosition(x, y))) doors++;
                    else others++;
                }

            Assert.That(doors, Is.EqualTo(4));
            Assert.That(others, Is.EqualTo(5));
        }

        [TestCase(2, 3)]
        [TestCase(3, 4)]
        [TestCase(0, 3)]
        [TestCase(3, -1)]
        public void Constructor_EvenOrNonPositiveSize_Throws(int width, int height)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new RoomData(new GridPosition(4, 4), width, height));
        }
    }
}