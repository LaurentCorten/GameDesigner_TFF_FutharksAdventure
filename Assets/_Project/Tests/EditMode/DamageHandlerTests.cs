using FutharksAdventure.Core;
using NUnit.Framework;
using System;
using System.Collections.Generic;



namespace FutharksAdventure.Tests
{
    public class DamageHandlerTests
    {
        private EventBus _bus;
        private OccupancyMap _occupancy;
        private DamageHandler _damageHandler;
        private Player _player;
        private Creature _enemy;

        private static readonly GridPosition PlayerCell = new GridPosition(2, 2);
        private static readonly GridPosition EnemyCell = new GridPosition(2, 3);

        [SetUp]
        public void SetUp()
        {
            var world = TestWorld.Create(TestFloors.CreateRoom3x3(), PlayerCell,
                TestFactory.CreatePlayer(maxHealth: 10));
            _bus = world.Bus;
            _occupancy = world.Occupancy;
            _damageHandler = world.DamageHandler;
            _player = world.Player;
            _enemy = world.PlaceEnemy(EnemyCell, maxHealth: 10);
        }

        // --- Survie ---

        [Test]
        public void ApplyDamage_ReducesHealth()
        {
            _damageHandler.ApplyDamage(_enemy, 3);

            Assert.That(_enemy.CurrentHealth, Is.EqualTo(7));
        }

        [Test]
        public void ApplyDamage_PublishesHealthChanged()
        {
            HealthChanged? received = null;
            _bus.Subscribe<HealthChanged>(e => received = e);

            _damageHandler.ApplyDamage(_enemy, 3);

            Assert.That(received.HasValue, Is.True);
            Assert.That(received.Value.Creature, Is.SameAs(_enemy));
            Assert.That(received.Value.Amount, Is.EqualTo(-3));
        }

        [Test]
        public void ApplyDamage_Overkill_HealthChangedCarriesFullAmount()
        {
            HealthChanged? received = null;
            _bus.Subscribe<HealthChanged>(e => received = e);

            _damageHandler.ApplyDamage(_enemy, 25);

            Assert.That(received.Value.Amount, Is.EqualTo(-25));
            Assert.That(_enemy.CurrentHealth, Is.EqualTo(0));
        }

        [Test] // coup valide sans dégâts : retour visuel nécessaire, mais pas de mort
        public void ApplyDamage_Zero_PublishesHealthChangedAndChangesNothing()
        {
            HealthChanged? received = null;
            int enemyDeaths = 0;
            _bus.Subscribe<HealthChanged>(e => received = e);
            _bus.Subscribe<EnemyDied>(_ => enemyDeaths++);

            _damageHandler.ApplyDamage(_enemy, 0);

            Assert.That(received.HasValue, Is.True);
            Assert.That(received.Value.Creature, Is.SameAs(_enemy));
            Assert.That(received.Value.Amount, Is.EqualTo(0));
            Assert.That(_enemy.CurrentHealth, Is.EqualTo(10));
            Assert.That(_enemy.IsDead, Is.False);
            Assert.That(enemyDeaths, Is.EqualTo(0));
        }

        [Test]
        public void ApplyDamage_Survives_StaysOnMapAndNoDeathEvent()
        {
            bool playerDied = false;
            int enemyDeaths = 0;
            _bus.Subscribe<PlayerDied>(_ => playerDied = true);
            _bus.Subscribe<EnemyDied>(_ => enemyDeaths++);

            _damageHandler.ApplyDamage(_player, 3);
            _damageHandler.ApplyDamage(_enemy, 3);

            Assert.That(playerDied, Is.False);
            Assert.That(enemyDeaths, Is.EqualTo(0));
            Assert.That(_occupancy.GetEntity(PlayerCell), Is.SameAs(_player));
            Assert.That(_occupancy.GetEntity(EnemyCell), Is.SameAs(_enemy));
        }

        // --- Mort d'un ennemi ---

        [Test]
        public void ApplyDamage_KillsEnemy_RemovesItFromMap()
        {
            _damageHandler.ApplyDamage(_enemy, 10);

            Assert.That(_enemy.IsDead, Is.True);
            Assert.That(_occupancy.IsOccupied(EnemyCell), Is.False);
        }

        [Test]
        public void ApplyDamage_KillsEnemy_NoPlayerDiedAndPlayerStays()
        {
            bool died = false;
            _bus.Subscribe<PlayerDied>(_ => died = true);

            _damageHandler.ApplyDamage(_enemy, 10);

            Assert.That(died, Is.False);
            Assert.That(_occupancy.GetEntity(PlayerCell), Is.SameAs(_player));
        }

        [Test]
        public void ApplyDamage_KillsEnemy_PublishesEnemyDiedOnceWithSameInstance()
        {
            var received = new List<EnemyDied>();
            _bus.Subscribe<EnemyDied>(e => received.Add(e));

            _damageHandler.ApplyDamage(_enemy, 10);

            Assert.That(received.Count, Is.EqualTo(1));
            Assert.That(received[0].Enemy, Is.SameAs(_enemy));
        }

        [Test] // overkill : une seule mort, même avec un gros coup
        public void ApplyDamage_KillsEnemyWithOverkill_PublishesEnemyDiedOnce()
        {
            int enemyDeaths = 0;
            _bus.Subscribe<EnemyDied>(_ => enemyDeaths++);

            _damageHandler.ApplyDamage(_enemy, 25);

            Assert.That(enemyDeaths, Is.EqualTo(1));
        }

        [Test] // d'abord le coup, ensuite la mort
        public void ApplyDamage_KillsEnemy_HealthChangedBeforeEnemyDied()
        {
            var log = new List<string>();
            _bus.Subscribe<HealthChanged>(_ => log.Add("health"));
            _bus.Subscribe<EnemyDied>(_ => log.Add("died"));

            _damageHandler.ApplyDamage(_enemy, 10);

            Assert.That(log, Is.EqualTo(new[] { "health", "died" }));
        }

        [Test] // à la réception de EnemyDied, le monde est déjà cohérent : la case est libre (futur drop)
        public void ApplyDamage_KillsEnemy_TileAlreadyFreeWhenEnemyDiedIsReceived()
        {
            bool? occupiedAtPublish = null;
            _bus.Subscribe<EnemyDied>(_ => occupiedAtPublish = _occupancy.IsOccupied(EnemyCell));

            _damageHandler.ApplyDamage(_enemy, 10);

            Assert.That(occupiedAtPublish.HasValue, Is.True, "EnemyDied n'a pas été publié");
            Assert.That(occupiedAtPublish.Value, Is.False);
        }

        [Test] // contrat du point 3 : l'instance morte reste lisible, sa position est la case de sa mort
        public void ApplyDamage_KillsEnemy_EnemyKeepsDeathPosition()
        {
            GridPosition? positionAtPublish = null;
            _bus.Subscribe<EnemyDied>(e => positionAtPublish = e.Enemy.Position);

            _damageHandler.ApplyDamage(_enemy, 10);

            Assert.That(positionAtPublish, Is.EqualTo(EnemyCell));
            Assert.That(_enemy.Position, Is.EqualTo(EnemyCell));
        }

        // --- Mort du joueur ---

        [Test]
        public void ApplyDamage_KillsPlayer_PublishesPlayerDiedOnce()
        {
            int deaths = 0;
            _bus.Subscribe<PlayerDied>(_ => deaths++);

            _damageHandler.ApplyDamage(_player, 10);

            Assert.That(_player.IsDead, Is.True);
            Assert.That(deaths, Is.EqualTo(1));
        }

        [Test] // les deux événements n'ont pas le même public
        public void ApplyDamage_KillsPlayer_NoEnemyDied()
        {
            int enemyDeaths = 0;
            _bus.Subscribe<EnemyDied>(_ => enemyDeaths++);

            _damageHandler.ApplyDamage(_player, 10);

            Assert.That(enemyDeaths, Is.EqualTo(0));
        }

        [Test]
        public void ApplyDamage_KillsPlayer_PlayerStaysOnMap()
        {
            _damageHandler.ApplyDamage(_player, 10);

            Assert.That(_occupancy.GetEntity(PlayerCell), Is.SameAs(_player));
        }

        [Test]
        public void ApplyDamage_KillsPlayer_HealthChangedBeforePlayerDied()
        {
            var log = new List<string>();
            _bus.Subscribe<HealthChanged>(_ => log.Add("health"));
            _bus.Subscribe<PlayerDied>(_ => log.Add("died"));

            _damageHandler.ApplyDamage(_player, 10);

            Assert.That(log, Is.EqualTo(new[] { "health", "died" }));
        }

        // --- Bugs et gardes ---

        [Test] // cible déjà morte = bug
        public void ApplyDamage_PlayerAlreadyDead_ThrowsAndPublishesNothing()
        {
            _damageHandler.ApplyDamage(_player, 10);
            bool published = false;
            _bus.Subscribe<HealthChanged>(_ => published = true);
            _bus.Subscribe<PlayerDied>(_ => published = true);
            _bus.Subscribe<EnemyDied>(_ => published = true);

            Assert.That(() => _damageHandler.ApplyDamage(_player, 1), Throws.TypeOf<InvalidOperationException>());
            Assert.That(published, Is.False);
        }

        [Test] // ennemi déjà mort (déjà retiré de la carte) = bug, pas de seconde mort
        public void ApplyDamage_EnemyAlreadyDead_ThrowsAndPublishesNothing()
        {
            _damageHandler.ApplyDamage(_enemy, 10);
            bool published = false;
            _bus.Subscribe<HealthChanged>(_ => published = true);
            _bus.Subscribe<EnemyDied>(_ => published = true);

            Assert.That(() => _damageHandler.ApplyDamage(_enemy, 1), Throws.TypeOf<InvalidOperationException>());
            Assert.That(published, Is.False);
        }

        [Test]
        public void ApplyDamage_NegativeAmount_ThrowsAndPublishesNothing()
        {
            bool published = false;
            _bus.Subscribe<HealthChanged>(_ => published = true);

            Assert.That(() => _damageHandler.ApplyDamage(_enemy, -1), Throws.TypeOf<ArgumentOutOfRangeException>());
            Assert.That(published, Is.False);
            Assert.That(_enemy.CurrentHealth, Is.EqualTo(10));
        }

        [Test]
        public void ApplyDamage_NullTarget_Throws()
        {
            Assert.That(() => _damageHandler.ApplyDamage(null, 1), Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void Constructor_NullEventBus_Throws()
        {
            Assert.That(() => new DamageHandler(null, _occupancy), Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void Constructor_NullOccupancyMap_Throws()
        {
            Assert.That(() => new DamageHandler(_bus, null), Throws.TypeOf<ArgumentNullException>());
        }
    }
}