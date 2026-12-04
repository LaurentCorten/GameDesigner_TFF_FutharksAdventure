using System;
using System.Collections.Generic;
using NUnit.Framework;
using FutharksAdventure.Core;

namespace FutharksAdventure.Tests
{
    public class FloorDataTests
    {
        private static List<RoomData> CreateRooms() => new List<RoomData>
        {
            new RoomData(new GridPosition(2, 2), 3, 3),
            new RoomData(new GridPosition(6, 2), 1, 1)
        };

        [Test]
        public void Constructor_StoresGridAndRooms()
        {
            var grid = new FloorGrid(9, 5);
            List<RoomData> rooms = CreateRooms();

            var floorData = new FloorData(grid, rooms);

            Assert.That(floorData.FloorGrid, Is.SameAs(grid));
            Assert.That(floorData.RoomsData, Is.EqualTo(rooms));
        }

        [Test]
        public void Constructor_NullGrid_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new FloorData(null, CreateRooms()));
        }

        [Test]
        public void Constructor_NullRooms_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new FloorData(new FloorGrid(9, 5), null));
        }
    }
}