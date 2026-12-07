using System;
using FutharksAdventure.Core;
using NUnit.Framework;

namespace FutharksAdventure.Tests
{
    public class OccupancyMapTests
    {
        private EventBus _bus;
        private OccupancyMap _map;
        private Player _player;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
            _map = new OccupancyMap(_bus);
            _player = TestFactory.CreatePlayer(10, 10);
        }

        // --- Constructeur ---

        [Test]
        public void Constructor_NullEventBus_Throws()
        {
            Assert.That(() => new OccupancyMap(null), Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void IsOccupied_EmptyCell_ReturnsFalse()
        {
            Assert.That(_map.IsOccupied(new GridPosition(1, 1)), Is.False);
        }

        [Test]
        public void Place_SetsEntityPositionAndOccupiesCell()
        {
            var pos = new GridPosition(1, 1);

            _map.Place(_player, pos);

            Assert.That(_player.Position, Is.EqualTo(pos));
            Assert.That(_map.IsOccupied(pos), Is.True);
        }

        [Test]
        public void Place_OnOccupiedCell_Throws()
        {
            var pos = new GridPosition(1, 1);
            _map.Place(_player, pos);

            Assert.Throws<InvalidOperationException>(() => _map.Place(TestFactory.CreatePlayer(10, 10), pos));
        }

        [Test]
        public void Place_SameEntityTwice_Throws()
        {
            _map.Place(_player, new GridPosition(1, 1));

            Assert.Throws<InvalidOperationException>(
                () => _map.Place(_player, new GridPosition(2, 2)));
        }

        [Test]
        public void Move_UpdatesPositionAndCells()
        {
            var from = new GridPosition(1, 1);
            var to = new GridPosition(1, 2);
            _map.Place(_player, from);

            _map.Move(_player, to);

            Assert.That(_player.Position, Is.EqualTo(to));
            Assert.That(_map.IsOccupied(from), Is.False);
            Assert.That(_map.IsOccupied(to), Is.True);
        }

        [Test]
        public void Move_ToOccupiedCell_Throws()
        {
            var other = TestFactory.CreatePlayer(10, 10);
            _map.Place(_player, new GridPosition(1, 1));
            _map.Place(other, new GridPosition(1, 2));

            Assert.Throws<InvalidOperationException>(
                () => _map.Move(_player, new GridPosition(1, 2)));
        }

        [Test]
        public void Move_EntityNotPlaced_Throws()
        {
            Assert.Throws<InvalidOperationException>(
                () => _map.Move(_player, new GridPosition(1, 1)));
        }

        [Test]
        public void Place_NullEntity_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _map.Place(null, new GridPosition(1, 1)));
        }

        [Test]
        public void Move_NullEntity_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _map.Move(null, new GridPosition(1, 1)));
        }

        // --- LastPosition ---

        [Test] // a l'apparition, pas de cap : LastPosition == Position
        public void Place_SetsLastPositionToPosition()
        {
            var pos = new GridPosition(1, 1);

            _map.Place(_player, pos);

            Assert.That(_player.LastPosition, Is.EqualTo(pos));
        }

        [Test]
        public void Move_SetsLastPositionToPreviousPosition()
        {
            var from = new GridPosition(1, 1);
            _map.Place(_player, from);

            _map.Move(_player, new GridPosition(1, 2));

            Assert.That(_player.LastPosition, Is.EqualTo(from));
        }

        [Test]
        public void Move_Twice_LastPositionIsTheIntermediateCell()
        {
            _map.Place(_player, new GridPosition(1, 1));
            _map.Move(_player, new GridPosition(1, 2));

            _map.Move(_player, new GridPosition(1, 3));

            Assert.That(_player.LastPosition, Is.EqualTo(new GridPosition(1, 2)));
        }

        [Test] // rester sur place efface le cap
        public void Stay_SetsLastPositionToCurrentPosition()
        {
            _map.Place(_player, new GridPosition(1, 1));
            _map.Move(_player, new GridPosition(1, 2));

            _map.Stay(_player);

            Assert.That(_player.LastPosition, Is.EqualTo(new GridPosition(1, 2)));
        }

        [Test]
        public void Stay_KeepsPositionAndOccupancy()
        {
            var pos = new GridPosition(1, 1);
            _map.Place(_player, pos);

            _map.Stay(_player);

            Assert.That(_player.Position, Is.EqualTo(pos));
            Assert.That(_map.GetEntity(pos), Is.SameAs(_player));
        }

        [Test]
        public void Stay_NullEntity_Throws()
        {
            Assert.That(() => _map.Stay(null), Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void Stay_EntityNotPlaced_Throws()
        {
            Assert.That(() => _map.Stay(_player), Throws.TypeOf<InvalidOperationException>());
        }

        // --- GetEntity ---

        [Test]
        public void GetEntity_EmptyCell_ReturnsNull()
        {
            Assert.That(_map.GetEntity(new GridPosition(1, 1)), Is.Null);
        }

        [Test]
        public void GetEntity_OccupiedCell_ReturnsSameEntity()
        {
            _map.Place(_player, new GridPosition(1, 1));

            Assert.That(_map.GetEntity(new GridPosition(1, 1)), Is.SameAs(_player));
        }

        [Test]
        public void GetEntity_AfterMove_FollowsEntity()
        {
            _map.Place(_player, new GridPosition(1, 1));
            _map.Move(_player, new GridPosition(1, 2));

            Assert.That(_map.GetEntity(new GridPosition(1, 1)), Is.Null);
            Assert.That(_map.GetEntity(new GridPosition(1, 2)), Is.SameAs(_player));
        }

        // --- Remove ---

        [Test]
        public void Remove_FreesCell()
        {
            var pos = new GridPosition(1, 1);
            _map.Place(_player, pos);

            _map.Remove(_player);

            Assert.That(_map.IsOccupied(pos), Is.False);
            Assert.That(_map.GetEntity(pos), Is.Null);
        }

        [Test]
        public void Remove_LeavesOtherEntitiesUntouched()
        {
            var other = TestFactory.CreatePlayer();
            _map.Place(_player, new GridPosition(1, 1));
            _map.Place(other, new GridPosition(1, 2));

            _map.Remove(_player);

            Assert.That(_map.GetEntity(new GridPosition(1, 2)), Is.SameAs(other));
        }

        [Test]
        public void Remove_FreedCell_CanBeOccupiedAgain()
        {
            var pos = new GridPosition(1, 1);
            _map.Place(_player, pos);
            _map.Remove(_player);
            var other = TestFactory.CreatePlayer();

            Assert.That(() => _map.Place(other, pos), Throws.Nothing);
            Assert.That(_map.GetEntity(pos), Is.SameAs(other));
        }

        [Test]
        public void Remove_ThenMoveRemovedEntity_Throws()
        {
            _map.Place(_player, new GridPosition(1, 1));
            _map.Remove(_player);

            Assert.That(() => _map.Move(_player, new GridPosition(1, 2)),
                Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void Remove_NullEntity_Throws()
        {
            Assert.That(() => _map.Remove(null),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void Remove_EntityNotPlaced_Throws()
        {
            Assert.That(() => _map.Remove(_player),
                Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void Remove_Twice_Throws()
        {
            _map.Place(_player, new GridPosition(1, 1));
            _map.Remove(_player);

            Assert.That(() => _map.Remove(_player),
                Throws.TypeOf<InvalidOperationException>());
        }

        [Test] // l'entite non placee a la position par defaut (0,0), qui est occupee par une autre
        public void Remove_UnplacedEntityOnOccupiedDefaultCell_ThrowsAndKeepsOccupant()
        {
            var occupant = TestFactory.CreatePlayer();
            _map.Place(occupant, new GridPosition(0, 0));
            var unplaced = TestFactory.CreatePlayer(); // Position par defaut (0,0)

            Assert.That(() => _map.Remove(unplaced),
                Throws.TypeOf<InvalidOperationException>());
            Assert.That(_map.GetEntity(new GridPosition(0, 0)), Is.SameAs(occupant));
        }

        // --- Evenements : Place -> EntityPlaced ---

        [Test]
        public void Place_PublishesEntityPlacedOnceWithSameInstance()
        {
            var placed = new EventRecorder<EntityPlaced>(_bus);

            _map.Place(_player, new GridPosition(1, 1));

            Assert.That(placed.Count, Is.EqualTo(1));
            Assert.That(placed.Received[0].Entity, Is.SameAs(_player));
        }

        [Test] // a la reception, le monde est deja coherent (la vue lit Position)
        public void Place_MapAlreadyUpToDateWhenEntityPlacedIsReceived()
        {
            var pos = new GridPosition(1, 1);
            GridPosition positionAtPublish = default;
            Entity occupantAtPublish = null;
            _bus.Subscribe<EntityPlaced>(e =>
            {
                positionAtPublish = e.Entity.Position;
                occupantAtPublish = _map.GetEntity(pos);
            });

            _map.Place(_player, pos);

            Assert.That(positionAtPublish, Is.EqualTo(pos));
            Assert.That(occupantAtPublish, Is.SameAs(_player));
        }

        [Test]
        public void Place_Refused_PublishesNothing()
        {
            var pos = new GridPosition(1, 1);
            _map.Place(_player, pos);
            var placed = new EventRecorder<EntityPlaced>(_bus);

            Assert.That(() => _map.Place(TestFactory.CreatePlayer(), pos),
                Throws.TypeOf<InvalidOperationException>());
            Assert.That(placed.Count, Is.EqualTo(0));
        }

        [Test] // une operation = un seul evenement, celui qui la decrit
        public void Place_PublishesNeitherMovedNorRemoved()
        {
            var moved = new EventRecorder<EntityMoved>(_bus);
            var removed = new EventRecorder<EntityRemoved>(_bus);

            _map.Place(_player, new GridPosition(1, 1));

            Assert.That(moved.Count, Is.EqualTo(0));
            Assert.That(removed.Count, Is.EqualTo(0));
        }

        // --- Evenements : Move -> EntityMoved ---

        [Test]
        public void Move_PublishesEntityMovedOnceWithFromAndTo()
        {
            var from = new GridPosition(1, 1);
            var to = new GridPosition(1, 2);
            _map.Place(_player, from);
            var moved = new EventRecorder<EntityMoved>(_bus);

            _map.Move(_player, to);

            Assert.That(moved.Count, Is.EqualTo(1));
            Assert.That(moved.Received[0].Entity, Is.SameAs(_player));
            Assert.That(moved.Received[0].From, Is.EqualTo(from));
            Assert.That(moved.Received[0].To, Is.EqualTo(to));
        }

        [Test]
        public void Move_MapAlreadyUpToDateWhenEntityMovedIsReceived()
        {
            var from = new GridPosition(1, 1);
            var to = new GridPosition(1, 2);
            _map.Place(_player, from);
            GridPosition positionAtPublish = default;
            bool fromFreeAtPublish = false;
            Entity occupantOfToAtPublish = null;
            _bus.Subscribe<EntityMoved>(e =>
            {
                positionAtPublish = e.Entity.Position;
                fromFreeAtPublish = !_map.IsOccupied(from);
                occupantOfToAtPublish = _map.GetEntity(to);
            });

            _map.Move(_player, to);

            Assert.That(positionAtPublish, Is.EqualTo(to));
            Assert.That(fromFreeAtPublish, Is.True);
            Assert.That(occupantOfToAtPublish, Is.SameAs(_player));
        }

        [Test]
        public void Move_Refused_PublishesNothing()
        {
            _map.Place(_player, new GridPosition(1, 1));
            _map.Place(TestFactory.CreatePlayer(), new GridPosition(1, 2));
            var moved = new EventRecorder<EntityMoved>(_bus);

            Assert.That(() => _map.Move(_player, new GridPosition(1, 2)),
                Throws.TypeOf<InvalidOperationException>());
            Assert.That(moved.Count, Is.EqualTo(0));
        }

        [Test]
        public void Move_PublishesNeitherPlacedNorRemoved()
        {
            _map.Place(_player, new GridPosition(1, 1));
            var placed = new EventRecorder<EntityPlaced>(_bus);
            var removed = new EventRecorder<EntityRemoved>(_bus);

            _map.Move(_player, new GridPosition(1, 2));

            Assert.That(placed.Count, Is.EqualTo(0));
            Assert.That(removed.Count, Is.EqualTo(0));
        }

        // --- Evenements : Remove -> EntityRemoved ---

        [Test]
        public void Remove_PublishesEntityRemovedOnceWithSameInstance()
        {
            _map.Place(_player, new GridPosition(1, 1));
            var removed = new EventRecorder<EntityRemoved>(_bus);

            _map.Remove(_player);

            Assert.That(removed.Count, Is.EqualTo(1));
            Assert.That(removed.Received[0].Entity, Is.SameAs(_player));
        }

        [Test]
        public void Remove_CellAlreadyFreeWhenEntityRemovedIsReceived()
        {
            var pos = new GridPosition(1, 1);
            _map.Place(_player, pos);
            bool occupiedAtPublish = true;
            _bus.Subscribe<EntityRemoved>(_ => occupiedAtPublish = _map.IsOccupied(pos));

            _map.Remove(_player);

            Assert.That(occupiedAtPublish, Is.False);
        }

        [Test]
        public void Remove_Refused_PublishesNothing()
        {
            var removed = new EventRecorder<EntityRemoved>(_bus);

            Assert.That(() => _map.Remove(_player), Throws.TypeOf<InvalidOperationException>());
            Assert.That(removed.Count, Is.EqualTo(0));
        }

        // --- Evenements : Stay -> rien ---

        [Test]
        public void Stay_PublishesNothing()
        {
            _map.Place(_player, new GridPosition(1, 1));
            var placed = new EventRecorder<EntityPlaced>(_bus);
            var moved = new EventRecorder<EntityMoved>(_bus);
            var removed = new EventRecorder<EntityRemoved>(_bus);

            _map.Stay(_player);

            Assert.That(placed.Count, Is.EqualTo(0));
            Assert.That(moved.Count, Is.EqualTo(0));
            Assert.That(removed.Count, Is.EqualTo(0));
        }
    }
}