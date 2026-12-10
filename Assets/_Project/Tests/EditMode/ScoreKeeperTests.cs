using System;
using FutharksAdventure.Core;
using NUnit.Framework;

namespace FutharksAdventure.Tests
{
    /// <summary>
    /// ScoreKeeper (durée de vie : une run, branché sur le bus de run).
    /// - EnemyDied : + ScoreValue de l'ennemi mort.
    /// - FloorCompleted : + points d'étage fixés par SetFloorCompletionPointsValue.
    /// - Chaque gain publie un ScoreChanged ; RunScore est déjà à jour quand il est reçu.
    /// - Tout le reste (PlayerDied, TurnResolved...) ne rapporte rien.
    /// L'étage de la mort ne rapporte rien parce que seul le RunManager publie FloorCompleted,
    /// et seulement quand le joueur prend la sortie : vérifié en (V), pas ici.
    /// </summary>
    public class ScoreKeeperTests
    {
        private EventBus _bus;

        [SetUp]
        public void SetUp() => _bus = new EventBus();

        // ==================================================================
        // Construction
        // ==================================================================

        [Test]
        public void Constructor_NullBus_Throws()
        {
            Assert.That(() => new ScoreKeeper(null), Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void Constructor_RunScoreStartsAtZero()
        {
            var keeper = TestFactory.CreateScoreKeeper(_bus);

            Assert.That(keeper.RunScore, Is.EqualTo(0));
        }

        [Test] // la valeur initiale est lue par l'affichage à son Init, pas reçue par le bus
        public void Constructor_DoesNotPublishScoreChanged()
        {
            var changed = new EventRecorder<ScoreChanged>(_bus);

            TestFactory.CreateScoreKeeper(_bus);

            Assert.That(changed.Count, Is.EqualTo(0));
        }

        // ==================================================================
        // Points d'étage
        // ==================================================================

        [Test]
        public void SetFloorCompletionPoints_Negative_Throws()
        {
            var keeper = new ScoreKeeper(_bus);

            Assert.That(() => keeper.SetFloorCompletionPointsValue(-1),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test]
        public void SetFloorCompletionPoints_Zero_IsAccepted()
        {
            var keeper = new ScoreKeeper(_bus);

            Assert.That(() => keeper.SetFloorCompletionPointsValue(0), Throws.Nothing);
        }

        [Test] // fixer les points ne rapporte rien en soi
        public void SetFloorCompletionPoints_DoesNotChangeScore()
        {
            var keeper = TestFactory.CreateScoreKeeper(_bus);
            var changed = new EventRecorder<ScoreChanged>(_bus);

            keeper.SetFloorCompletionPointsValue(80);

            Assert.That(keeper.RunScore, Is.EqualTo(0));
            Assert.That(changed.Count, Is.EqualTo(0));
        }

        // ==================================================================
        // Étage passé
        // ==================================================================

        [Test]
        public void FloorCompleted_AddsFloorCompletionPoints()
        {
            var keeper = TestFactory.CreateScoreKeeper(_bus, floorCompletionPoints: 50);

            _bus.Publish(new FloorCompleted());

            Assert.That(keeper.RunScore, Is.EqualTo(50));
        }

        [Test]
        public void FloorCompleted_PublishesScoreChangedOnce()
        {
            TestFactory.CreateScoreKeeper(_bus);
            var changed = new EventRecorder<ScoreChanged>(_bus);

            _bus.Publish(new FloorCompleted());

            Assert.That(changed.Count, Is.EqualTo(1));
        }

        [Test] // de nouveaux points (nouvel étage, nouveau biome) ne changent pas ce qui est déjà gagné
        public void SetFloorCompletionPoints_AppliesToNextFloorsOnly()
        {
            var keeper = TestFactory.CreateScoreKeeper(_bus, floorCompletionPoints: 50);
            _bus.Publish(new FloorCompleted());

            keeper.SetFloorCompletionPointsValue(80);
            _bus.Publish(new FloorCompleted());

            Assert.That(keeper.RunScore, Is.EqualTo(50 + 80));
        }

        // ==================================================================
        // Ennemi tué
        // ==================================================================

        [Test]
        public void EnemyDied_AddsEnemyScoreValue()
        {
            var keeper = TestFactory.CreateScoreKeeper(_bus);
            var enemy = TestFactory.CreateEnemy(scoreValue: 25);

            _bus.Publish(new EnemyDied(enemy));

            Assert.That(keeper.RunScore, Is.EqualTo(25));
        }

        [Test]
        public void EnemyDied_PublishesScoreChangedOnce()
        {
            TestFactory.CreateScoreKeeper(_bus);
            var changed = new EventRecorder<ScoreChanged>(_bus);

            _bus.Publish(new EnemyDied(TestFactory.CreateEnemy(scoreValue: 25)));

            Assert.That(changed.Count, Is.EqualTo(1));
        }

        [Test] // chaque ennemi rapporte SA valeur
        public void EnemyDied_DifferentEnemies_AddTheirOwnValue()
        {
            var keeper = TestFactory.CreateScoreKeeper(_bus);

            _bus.Publish(new EnemyDied(TestFactory.CreateEnemy(scoreValue: 5)));
            _bus.Publish(new EnemyDied(TestFactory.CreateEnemy(scoreValue: 7)));

            Assert.That(keeper.RunScore, Is.EqualTo(5 + 7));
        }

        // ==================================================================
        // ScoreChanged : l'abonné lit un score à jour
        // ==================================================================

        [Test]
        public void ScoreChanged_RunScoreIsAlreadyUpdatedWhenReceived_OnKill()
        {
            var keeper = TestFactory.CreateScoreKeeper(_bus);
            int readScore = -1;
            _bus.Subscribe<ScoreChanged>(_ => readScore = keeper.RunScore);

            _bus.Publish(new EnemyDied(TestFactory.CreateEnemy(scoreValue: 25)));

            Assert.That(readScore, Is.EqualTo(25));
        }

        [Test]
        public void ScoreChanged_RunScoreIsAlreadyUpdatedWhenReceived_OnFloor()
        {
            var keeper = TestFactory.CreateScoreKeeper(_bus, floorCompletionPoints: 50);
            int readScore = -1;
            _bus.Subscribe<ScoreChanged>(_ => readScore = keeper.RunScore);

            _bus.Publish(new FloorCompleted());

            Assert.That(readScore, Is.EqualTo(50));
        }

        // ==================================================================
        // Cumul et événements sans valeur
        // ==================================================================

        [Test]
        public void KillsAndFloors_Accumulate()
        {
            var keeper = TestFactory.CreateScoreKeeper(_bus, floorCompletionPoints: 50);
            var changed = new EventRecorder<ScoreChanged>(_bus);

            _bus.Publish(new EnemyDied(TestFactory.CreateEnemy(scoreValue: 5)));
            _bus.Publish(new FloorCompleted());
            _bus.Publish(new EnemyDied(TestFactory.CreateEnemy(scoreValue: 7)));
            _bus.Publish(new FloorCompleted());

            Assert.That(keeper.RunScore, Is.EqualTo(5 + 50 + 7 + 50));
            Assert.That(changed.Count, Is.EqualTo(4));
        }

        [Test] // la mort du joueur ne rapporte rien
        public void PlayerDied_ChangesNothing()
        {
            var keeper = TestFactory.CreateScoreKeeper(_bus);
            _bus.Publish(new EnemyDied(TestFactory.CreateEnemy(scoreValue: 25)));
            var changed = new EventRecorder<ScoreChanged>(_bus);

            _bus.Publish(new PlayerDied());

            Assert.That(keeper.RunScore, Is.EqualTo(25));
            Assert.That(changed.Count, Is.EqualTo(0));
        }

        [Test] // un tour qui se termine ne rapporte rien
        public void TurnResolved_ChangesNothing()
        {
            var keeper = TestFactory.CreateScoreKeeper(_bus);
            var changed = new EventRecorder<ScoreChanged>(_bus);

            _bus.Publish(new TurnResolved());

            Assert.That(keeper.RunScore, Is.EqualTo(0));
            Assert.That(changed.Count, Is.EqualTo(0));
        }

        [Test] // nouvelle run = nouveau bus + nouveau ScoreKeeper : l'ancienne run n'influence plus rien
        public void Keeper_IgnoresEventsFromAnotherBus()
        {
            var keeper = TestFactory.CreateScoreKeeper(_bus);
            var otherBus = new EventBus();
            TestFactory.CreateScoreKeeper(otherBus);

            otherBus.Publish(new EnemyDied(TestFactory.CreateEnemy(scoreValue: 25)));
            otherBus.Publish(new FloorCompleted());

            Assert.That(keeper.RunScore, Is.EqualTo(0));
        }

        // ==================================================================
        // Intégration : vrais dégâts via le DamageHandler
        // ==================================================================

        [Test]
        public void RealKill_ThroughDamageHandler_AddsEnemyScoreValue()
        {
            var world = TestWorld.Create(TestFloors.CreateRoom3x3(), new GridPosition(1, 1));
            var enemy = world.PlaceEnemy(new GridPosition(3, 3), maxHealth: 3, scoreValue: 25);
            var keeper = TestFactory.CreateScoreKeeper(world.Bus);

            world.DamageHandler.ApplyDamage(enemy, 3);

            Assert.That(keeper.RunScore, Is.EqualTo(25));
        }

        [Test] // blesser n'est pas tuer
        public void NonLethalDamage_ThroughDamageHandler_AddsNothing()
        {
            var world = TestWorld.Create(TestFloors.CreateRoom3x3(), new GridPosition(1, 1));
            var enemy = world.PlaceEnemy(new GridPosition(3, 3), maxHealth: 3, scoreValue: 25);
            var keeper = TestFactory.CreateScoreKeeper(world.Bus);

            world.DamageHandler.ApplyDamage(enemy, 2);

            Assert.That(keeper.RunScore, Is.EqualTo(0));
        }

        [Test] // la mort du joueur passe aussi par le DamageHandler : toujours rien
        public void PlayerKilled_ThroughDamageHandler_AddsNothing()
        {
            var world = TestWorld.Create(TestFloors.CreateRoom3x3(), new GridPosition(1, 1));
            var keeper = TestFactory.CreateScoreKeeper(world.Bus);

            world.DamageHandler.ApplyDamage(world.Player, world.Player.MaxHealth);

            Assert.That(keeper.RunScore, Is.EqualTo(0));
        }
    }
}