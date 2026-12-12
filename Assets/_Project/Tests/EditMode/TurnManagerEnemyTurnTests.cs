using FutharksAdventure.Core;
using NUnit.Framework;
using System.Collections.Generic;

namespace FutharksAdventure.Tests
{
    /// <summary>
    /// Phase ennemie du TurnManager.
    /// Pièce 7x7 : sol de (1,1) à (7,7). Joueur en (4,4) par défaut.
    /// Réglage ChaseOnly (chaseCloser 100, tout le reste à 0) + FakeRandom(0) :
    /// chaque scénario est construit pour qu'un ennemi n'ait qu'une seule option possible.
    /// Option A (provisoire) : dès que le joueur est mort, plus aucun ennemi ne joue.
    /// </summary>
    public class TurnManagerEnemyTurnTests
    {
        private static GridPosition P(int x, int y) => new GridPosition(x, y);

        private static readonly GridPosition Center = P(4, 4);

        private static EnemyBrainSettings ChaseOnly =>
            TestFactory.CreateBrainSettings(chaseCloser: 100);

        private static TestWorld Room(GridPosition playerPosition, Player player = null) =>
            TestWorld.Create(TestFloors.CreateRoom7x7(), playerPosition, player);

        private static TestWorld Room(Player player = null) => Room(Center, player);

        // =========================================================
        // Place de la phase ennemie dans le tour
        // =========================================================

        [Test] // action du joueur -> coût du tour -> ennemis -> TurnResolved
        public void SubmitMove_EnemyPlays_AfterTurnCostAndBeforeTurnResolved()
        {
            var world = Room();
            var enemy = world.PlaceActiveEnemy(P(3, 7), ChaseOnly);
            var log = new List<string>();
            world.Bus.Subscribe<EntityMoved>(e => log.Add(e.Entity == enemy ? "enemyMoved" : "playerMoved"));
            world.Bus.Subscribe<FoodChanged>(_ => log.Add("food"));
            world.Bus.Subscribe<TurnResolved>(_ => log.Add("turn"));

            bool accepted = world.TurnManager.SubmitMove(Direction.West); // joueur en (3,4), aligné avec l'ennemi

            Assert.That(accepted, Is.True);
            Assert.That(enemy.Position, Is.EqualTo(P(3, 6)));
            Assert.That(log, Is.EqualTo(new[] { "playerMoved", "food", "enemyMoved", "turn" }));
        }

        [Test] // le lancer est aussi un tour complet : les ennemis jouent ensuite
        public void SubmitThrow_EnemyPlaysAfterBeingHit()
        {
            var world = Room();
            var enemy = world.PlaceActiveEnemy(P(4, 7), ChaseOnly, maxHealth: 10);

            bool accepted = world.TurnManager.SubmitThrow();

            Assert.That(accepted, Is.True);
            Assert.That(enemy.CurrentHealth, Is.EqualTo(10 - world.Player.AttackDamage));
            Assert.That(enemy.Position, Is.EqualTo(P(4, 6)));
        }

        [Test] // action refusée = pas de tour : aucun ennemi ne joue, rien n'est publié
        public void SubmitMove_Refused_NoEnemyPlays()
        {
            var world = Room(P(4, 7)); // contre le mur Nord
            var enemy = world.PlaceActiveEnemy(P(4, 5), ChaseOnly);
            int eventCount = 0;
            world.Bus.Subscribe<EntityMoved>(_ => eventCount++);
            world.Bus.Subscribe<HealthChanged>(_ => eventCount++);
            world.Bus.Subscribe<TurnResolved>(_ => eventCount++);

            bool accepted = world.TurnManager.SubmitMove(Direction.North);

            Assert.That(accepted, Is.False);
            Assert.That(enemy.Position, Is.EqualTo(P(4, 5)));
            Assert.That(eventCount, Is.EqualTo(0));
        }

        // =========================================================
        // Poursuite et attaque
        // =========================================================

        [Test] // le joueur se place à côté de l'ennemi : l'ennemi le frappe sans bouger
        public void Enemy_AdjacentAfterPlayerMove_AttacksPlayer()
        {
            var world = Room();
            var enemy = world.PlaceActiveEnemy(P(5, 3), ChaseOnly, atkDmg: 3);

            world.TurnManager.SubmitMove(Direction.East); // joueur en (5,4), juste au Nord de l'ennemi

            Assert.That(world.Player.CurrentHealth, Is.EqualTo(world.Player.MaxHealth - 3));
            Assert.That(enemy.Position, Is.EqualTo(P(5, 3)));
        }

        [Test] // alignés sur y = 4 : une seule case qui rapproche à chaque tour, puis échange de coups
        public void Enemy_ChasesThenAttacks_OverSeveralTurns()
        {
            var world = Room(P(1, 4));
            var enemy = world.PlaceActiveEnemy(P(6, 4), ChaseOnly, maxHealth: 10, atkDmg: 2);

            world.TurnManager.SubmitMove(Direction.East); // joueur (2,4)
            Assert.That(enemy.Position, Is.EqualTo(P(5, 4)), "Tour 1 : l'ennemi approche");

            world.TurnManager.SubmitMove(Direction.East); // joueur (3,4)
            Assert.That(enemy.Position, Is.EqualTo(P(4, 4)), "Tour 2 : l'ennemi arrive au contact");

            world.TurnManager.SubmitMove(Direction.East); // le joueur frappe, l'ennemi riposte
            Assert.That(enemy.Position, Is.EqualTo(P(4, 4)), "Tour 3 : l'ennemi frappe sans bouger");
            Assert.That(enemy.CurrentHealth, Is.EqualTo(10 - world.Player.AttackDamage));
            Assert.That(world.Player.CurrentHealth, Is.EqualTo(world.Player.MaxHealth - 2));
        }

        // =========================================================
        // Ordre de la liste et conflit de case
        // =========================================================

        [TestCase(2, 4, 4, 4)] // ennemi Ouest premier dans la liste
        [TestCase(4, 4, 2, 4)] // ennemi Est premier dans la liste
        public void TwoEnemiesWantSameTile_FirstInListWins(int firstX, int firstY, int secondX, int secondY)
        {
            var world = TestWorld.Create(TestFloors.CreateTJunction(), P(3, 3));
            var first = world.PlaceActiveEnemy(P(firstX, firstY), ChaseOnly, maxHealth: 10);
            var second = world.PlaceActiveEnemy(P(secondX, secondY), ChaseOnly, maxHealth: 10);

            world.TurnManager.SubmitMove(Direction.South); // joueur en (3,2)

            Assert.That(first.Position, Is.EqualTo(P(3, 4)), "Le premier de la liste prend la case");
            Assert.That(second.Position, Is.EqualTo(P(secondX, secondY)), "Le second ne traverse pas le premier");
            Assert.That(first.CurrentHealth, Is.EqualTo(10), "Pas d'attaque entre monstres");
            Assert.That(second.CurrentHealth, Is.EqualTo(10));
        }

        // =========================================================
        // Mort du joueur pendant la phase ennemie (option A)
        // =========================================================

        [Test] // le premier tue, le second ne joue pas : un seul PlayerDied, un seul coup
        public void TwoEnemiesAroundDyingPlayer_OnlyOnePlayerDied()
        {
            var world = Room(TestFactory.CreatePlayer(maxHealth: 3));
            world.PlaceEnemy(P(4, 5));                            // cible inerte du joueur
            world.PlaceActiveEnemy(P(3, 4), ChaseOnly, atkDmg: 3); // tue le joueur
            world.PlaceActiveEnemy(P(5, 4), ChaseOnly, atkDmg: 3); // adjacent aussi
            int died = 0, playerHits = 0, turns = 0;
            world.Bus.Subscribe<PlayerDied>(_ => died++);
            world.Bus.Subscribe<HealthChanged>(e => { if (e.Creature == world.Player) playerHits++; });
            world.Bus.Subscribe<TurnResolved>(_ => turns++);

            bool accepted = world.TurnManager.SubmitMove(Direction.North); // frappe la cible inerte

            Assert.That(accepted, Is.True);
            Assert.That(world.Player.IsDead, Is.True);
            Assert.That(died, Is.EqualTo(1));
            Assert.That(playerHits, Is.EqualTo(1));
            Assert.That(turns, Is.EqualTo(1));
        }

        [Test] // option A : après la mort du joueur, les ennemis suivants ne bougent pas
        public void PlayerKilledByEnemy_FollowingEnemiesDoNotAct()
        {
            var world = Room(TestFactory.CreatePlayer(maxHealth: 3));
            world.PlaceEnemy(P(4, 5));                                   // cible inerte du joueur
            world.PlaceActiveEnemy(P(3, 4), ChaseOnly, atkDmg: 3);        // tue le joueur
            var follower = world.PlaceActiveEnemy(P(4, 1), ChaseOnly);   // avancerait en (4,2)

            world.TurnManager.SubmitMove(Direction.North);

            Assert.That(world.Player.IsDead, Is.True);
            Assert.That(follower.Position, Is.EqualTo(P(4, 1)));
        }

        [Test] // option A : mort par famine pendant le coût du tour => aucun ennemi ne joue
        public void PlayerStarvesToDeath_NoEnemyPlays()
        {
            var world = Room(TestFactory.CreatePlayer(maxHealth: 1, food: 0));
            var enemy = world.PlaceActiveEnemy(P(5, 3), ChaseOnly); // frapperait le joueur arrivé en (5,4)
            var log = new List<string>();
            world.Bus.Subscribe<EntityMoved>(e => log.Add(e.Entity == enemy ? "enemyMoved" : "playerMoved"));
            world.Bus.Subscribe<HealthChanged>(_ => log.Add("health"));
            world.Bus.Subscribe<PlayerDied>(_ => log.Add("died"));
            world.Bus.Subscribe<TurnResolved>(_ => log.Add("turn"));

            bool accepted = world.TurnManager.SubmitMove(Direction.East);

            Assert.That(accepted, Is.True);
            Assert.That(enemy.Position, Is.EqualTo(P(5, 3)));
            Assert.That(log, Is.EqualTo(new[] { "playerMoved", "health", "died", "turn" }));
        }

        // =========================================================
        // Ennemi tué pendant le tour
        // =========================================================

        [Test] // tué par le joueur : il ne joue pas ce tour-là (sinon il frapperait le joueur)
        public void EnemyKilledByPlayer_DoesNotPlay()
        {
            var world = Room();
            var enemy = world.PlaceActiveEnemy(P(4, 5), ChaseOnly, maxHealth: world.Player.AttackDamage);

            bool accepted = world.TurnManager.SubmitMove(Direction.North);

            Assert.That(accepted, Is.True);
            Assert.That(enemy.IsDead, Is.True);
            Assert.That(world.Player.CurrentHealth, Is.EqualTo(world.Player.MaxHealth));
        }

        [Test] // les tours suivants se déroulent normalement, l'ennemi mort n'est plus jamais traité
        public void EnemyKilledByPlayer_NextTurnsRunNormally()
        {
            var world = Room();
            world.PlaceActiveEnemy(P(4, 5), ChaseOnly, maxHealth: world.Player.AttackDamage);
            world.TurnManager.SubmitMove(Direction.North); // tue l'ennemi

            Assert.That(() =>
            {
                world.TurnManager.SubmitMove(Direction.North); // marche sur sa case
                world.TurnManager.SubmitMove(Direction.North);
            }, Throws.Nothing);
            Assert.That(world.Player.Position, Is.EqualTo(P(4, 6)));
            Assert.That(world.Player.CurrentHealth, Is.EqualTo(world.Player.MaxHealth));
        }
    }
}