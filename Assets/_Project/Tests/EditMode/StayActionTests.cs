using FutharksAdventure.Core;
using NUnit.Framework;
using System;

namespace FutharksAdventure.Tests
{
    public class StayActionTests
    {
        private TestWorld _world;
        private Enemy _enemy;

        private static readonly GridPosition From = new GridPosition(2, 1);
        private static readonly GridPosition Here = new GridPosition(2, 2);

        [SetUp]
        public void SetUp()
        {
            _world = TestWorld.Create(TestFloors.CreateRoom3x3(), new GridPosition(1, 3));
            _enemy = _world.PlaceEnemyWithHeading(From, Here); // cap Nord
        }

        private StayAction CreateAction() => new StayAction(_enemy, _world.Occupancy);

        [Test]
        public void CanExecute_ReturnsTrue()
        {
            Assert.That(CreateAction().CanExecute(), Is.True);
        }

        [Test]
        public void TryExecute_ReturnsTrue()
        {
            Assert.That(CreateAction().TryExecute(), Is.True);
        }

        [Test]
        public void TryExecute_KeepsPositionAndOccupancy()
        {
            CreateAction().TryExecute();

            Assert.That(_enemy.Position, Is.EqualTo(Here));
            Assert.That(_world.Occupancy.GetEntity(Here), Is.SameAs(_enemy));
        }

        [Test] // rester sur place efface le cap
        public void TryExecute_SetsLastPositionToCurrentPosition()
        {
            CreateAction().TryExecute();

            Assert.That(_enemy.LastPosition, Is.EqualTo(Here));
        }

        [Test]
        public void TryExecute_PublishesNoEntityMoved()
        {
            int count = 0;
            _world.Bus.Subscribe<EntityMoved>(_ => count++);

            CreateAction().TryExecute();

            Assert.That(count, Is.EqualTo(0));
        }

        [Test] // construire l'action ne change rien
        public void Constructor_Alone_ChangesNothing()
        {
            CreateAction();

            Assert.That(_enemy.LastPosition, Is.EqualTo(From));
        }

        [Test]
        public void Constructor_NullCreature_Throws()
        {
            Assert.That(() => new StayAction(null, _world.Occupancy),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void Constructor_NullOccupancyMap_Throws()
        {
            Assert.That(() => new StayAction(_enemy, null),
                Throws.TypeOf<ArgumentNullException>());
        }
    }
}