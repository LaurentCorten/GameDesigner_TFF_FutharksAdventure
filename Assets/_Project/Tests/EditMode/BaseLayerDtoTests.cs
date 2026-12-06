using System;
using NUnit.Framework;
using FutharksAdventure.Core;

namespace FutharksAdventure.Tests
{
    public class BaseLayerDtoTests
    {
        [Test]
        public void Constructor_StoresValues()
        {
            var dto = new BaseLayerDto(3, 7, 3, 5, 10, 2, 10);

            Assert.That(dto.MinRoomSize, Is.EqualTo(3));
            Assert.That(dto.MaxRoomSize, Is.EqualTo(7));
            Assert.That(dto.NbRoomsInLength, Is.EqualTo(3));
            Assert.That(dto.DistanceMinEntryExit, Is.EqualTo(5));
            Assert.That(dto.ChancesOf1x1, Is.EqualTo(10));
            Assert.That(dto.MaxNb1x1, Is.EqualTo(2));
            Assert.That(dto.MaxGenerationAttempts, Is.EqualTo(10));
        }

        [TestCase(1, 1)]
        [TestCase(1, 7)]
        [TestCase(5, 5)]
        public void Constructor_ValidOddSizes_DoNotThrow(int min, int max)
        {
            Assert.DoesNotThrow(() => TestFactory.CreateBaseLayerDto(minRoomSize: min, maxRoomSize: max));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_MinRoomSizeNotPositive_Throws(int min)
        {
            Assert.That(() => TestFactory.CreateBaseLayerDto(minRoomSize: min),
                Throws.InstanceOf<ArgumentException>());
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_MaxRoomSizeNotPositive_Throws(int max)
        {
            Assert.That(() => TestFactory.CreateBaseLayerDto(minRoomSize: 1, maxRoomSize: max),
                Throws.InstanceOf<ArgumentException>());
        }

        // Les pieces ont toujours des cotes impairs (une case centrale, une porte au milieu de chaque cote)
        [TestCase(2, 7)]
        [TestCase(3, 6)]
        [TestCase(4, 4)]
        public void Constructor_EvenRoomSize_Throws(int min, int max)
        {
            Assert.That(() => TestFactory.CreateBaseLayerDto(minRoomSize: min, maxRoomSize: max),
                Throws.InstanceOf<ArgumentException>());
        }

        [Test]
        public void Constructor_MinGreaterThanMax_Throws()
        {
            Assert.That(() => TestFactory.CreateBaseLayerDto(minRoomSize: 7, maxRoomSize: 3),
                Throws.InstanceOf<ArgumentException>());
        }

        [TestCase(1)]
        [TestCase(0)]
        public void Constructor_LessThanTwoRoomsInLength_Throws(int nbRooms)
        {
            Assert.That(() => TestFactory.CreateBaseLayerDto(nbRoomsInLength: nbRooms),
                Throws.InstanceOf<ArgumentException>());
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_DistanceMinNotPositive_Throws(int distance)
        {
            Assert.That(() => TestFactory.CreateBaseLayerDto(distanceMinEntryExit: distance),
                Throws.InstanceOf<ArgumentException>());
        }

        [TestCase(0)]
        [TestCase(100)]
        public void Constructor_ChancesOf1x1AtBounds_DoesNotThrow(int chances)
        {
            Assert.DoesNotThrow(() => TestFactory.CreateBaseLayerDto(chancesOf1x1: chances));
        }

        [TestCase(-1)]
        [TestCase(101)]
        public void Constructor_ChancesOf1x1OutOfRange_Throws(int chances)
        {
            Assert.That(() => TestFactory.CreateBaseLayerDto(chancesOf1x1: chances),
                Throws.InstanceOf<ArgumentException>());
        }

        [Test]
        public void Constructor_MaxNb1x1Negative_Throws()
        {
            Assert.That(() => TestFactory.CreateBaseLayerDto(maxNb1x1: -1),
                Throws.InstanceOf<ArgumentException>());
        }

        // Il doit toujours rester au moins 2 pieces (une pour l'entree, une pour la sortie)
        [TestCase(2, 2)]  // 4 centres - 2 = 2 pieces : OK
        [TestCase(3, 7)]  // 9 centres - 7 = 2 pieces : OK
        [TestCase(3, 0)]
        public void Constructor_MaxNb1x1LeavingAtLeastTwoRooms_DoesNotThrow(int nbRooms, int maxNb1x1)
        {
            Assert.DoesNotThrow(() => TestFactory.CreateBaseLayerDto(nbRoomsInLength: nbRooms, maxNb1x1: maxNb1x1));
        }

        [TestCase(2, 3)]  // 4 centres - 3 = 1 piece
        [TestCase(3, 8)]  // 9 centres - 8 = 1 piece
        [TestCase(3, 9)]  // 0 piece
        public void Constructor_MaxNb1x1LeavingLessThanTwoRooms_Throws(int nbRooms, int maxNb1x1)
        {
            Assert.That(() => TestFactory.CreateBaseLayerDto(nbRoomsInLength: nbRooms, maxNb1x1: maxNb1x1),
                Throws.InstanceOf<ArgumentException>());
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_MaxGenerationAttemptsNotPositive_Throws(int attempts)
        {
            Assert.That(() => TestFactory.CreateBaseLayerDto(maxGenerationAttempts: attempts),
                Throws.InstanceOf<ArgumentException>());
        }
    }
}