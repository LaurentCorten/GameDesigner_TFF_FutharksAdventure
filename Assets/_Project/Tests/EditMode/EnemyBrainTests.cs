using System;
using System.Collections.Generic;
using FutharksAdventure.Core;
using NUnit.Framework;

namespace FutharksAdventure.Tests
{
    /// <summary>
    /// Piece 7x7 : sol de (1,1) a (7,7), murs autour.
    /// En Stroll, le joueur est loin (7,7) et l'ennemi a une vue de 1.
    /// Contrat : UN seul random.Next par Decide (un seul tirage pondere).
    /// </summary>
    public class EnemyBrainTests
    {
        private const int SHORT_SIGHT = 1;
        private static readonly GridPosition FarPlayer = new GridPosition(7, 7);

        private static GridPosition P(int x, int y) => new GridPosition(x, y);

        private static int Manhattan(GridPosition a, GridPosition b) =>
            Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);

        private static TestWorld Room(GridPosition playerPosition) =>
            TestWorld.Create(TestFloors.CreateRoom7x7(), playerPosition);

        /// <summary>Decide puis execute : l'action d'un cerveau doit toujours etre acceptee.</summary>
        private static void Play(TestWorld world, Enemy enemy, EnemyBrainSettings settings, Random random = null)
        {
            GameAction action = world.CreateBrain(enemy, settings, random ?? new FakeRandom(0)).Decide();

            Assert.That(action.TryExecute(), Is.True, "Le cerveau ne doit jamais renvoyer d'action refusee");
        }

        /// <summary>
        /// Rejoue le scenario pour chaque valeur possible du tirage
        /// et compte les positions d'arrivee de l'ennemi.
        /// </summary>
        private static Dictionary<GridPosition, int> Distribution(Func<Random, GridPosition> scenario, out int total)
        {
            var probe = new FakeRandom(0);
            scenario(probe);
            total = probe.LastMaxValue;
            Assert.That(total, Is.InRange(1, 100000), "Le cerveau doit tirer une fois avec WeightedRandom");

            var counts = new Dictionary<GridPosition, int>();
            for (int value = 0; value < total; value++)
            {
                GridPosition arrival = scenario(new FakeRandom(value));
                counts[arrival] = counts.GetValueOrDefault(arrival) + 1;
            }
            return counts;
        }

        /// <summary>Verifie qu'une position sort exactement dans la proportion numerator / denominator.</summary>
        private static void AssertShare(Dictionary<GridPosition, int> counts, int total,
            GridPosition position, int numerator, int denominator)
        {
            Assert.That(counts.GetValueOrDefault(position) * denominator, Is.EqualTo(total * numerator),
                $"Proportion attendue pour {position} : {numerator}/{denominator}");
        }

        // =========================================================
        // Self et absence d'effet de bord
        // =========================================================

        [Test]
        public void Brain_ExposesItsEnemy()
        {
            var world = Room(FarPlayer);
            var enemy = world.PlaceEnemy(P(3, 3));

            EnemyBrain brain = world.CreateBrain(enemy, TestFactory.CreateBrainSettings(), new FakeRandom(0));

            Assert.That(brain.Self, Is.SameAs(enemy));
        }

        [Test]
        public void Decide_Alone_ChangesNothing()
        {
            var world = Room(P(4, 4));
            var enemy = world.PlaceEnemy(P(4, 3));

            world.CreateBrain(enemy, TestFactory.CreateBrainSettings(chaseCloser: 100), new FakeRandom(0)).Decide();

            Assert.That(enemy.Position, Is.EqualTo(P(4, 3)));
            Assert.That(world.Player.CurrentHealth, Is.EqualTo(world.Player.MaxHealth));
        }

        // =========================================================
        // Detection : carre de rayon VisionRange (murs ignores)
        // =========================================================

        [TestCase(4, 4, 3)] // Chebyshev 3 en ligne droite
        [TestCase(4, 7, 6)] // Chebyshev 3 en diagonale (Manhattan 6) : c'est un carre, pas un losange
        public void Decide_PlayerInsideVisionSquare_Chases(int x, int y, int distanceBefore)
        {
            var world = Room(P(1, 4));
            var enemy = world.PlaceEnemyWithHeading(P(x, y - 1), P(x, y), visionRange: 3);

            Play(world, enemy, TestFactory.CreateBrainSettings(chaseCloser: 100));

            Assert.That(Manhattan(enemy.Position, world.Player.Position), Is.EqualTo(distanceBefore - 1));
        }

        [Test] // Chebyshev 4 > 3 : Stroll, dont toutes les probabilites sont a 0 => reste sur place
        public void Decide_PlayerOutsideVisionSquare_Strolls()
        {
            var world = Room(P(1, 4));
            var enemy = world.PlaceEnemyWithHeading(P(5, 3), P(5, 4), visionRange: 3);

            Play(world, enemy, TestFactory.CreateBrainSettings(chaseCloser: 100));

            Assert.That(enemy.Position, Is.EqualTo(P(5, 4)));
        }

        [Test] // en Chase, les probabilites du Stroll ne servent pas
        public void Decide_Chase_IgnoresStrollProbabilities()
        {
            var world = Room(P(4, 6));
            var enemy = world.PlaceEnemyWithHeading(P(4, 2), P(4, 3)); // cap Nord

            Play(world, enemy, TestFactory.CreateBrainSettings(strollForward: 100));

            Assert.That(enemy.Position, Is.EqualTo(P(4, 3)));
        }

        [Test] // joueur visible mais inaccessible (piece sans porte) : algorithme du Stroll
        public void Decide_PlayerVisibleButUnreachable_Strolls()
        {
            var world = TestWorld.Create(TestFloors.CreateTwoUnconnectedRooms(), P(3, 2));
            var enemy = world.PlaceEnemyWithHeading(P(6, 1), P(6, 2)); // piece B, cap Nord

            Play(world, enemy, TestFactory.CreateBrainSettings(strollForward: 100, chaseCloser: 100));

            Assert.That(enemy.Position, Is.EqualTo(P(6, 3)));
        }

        // =========================================================
        // Chase : attaque et cible adjacente
        // =========================================================

        [Test] // la direction qui rapproche pointe sur le joueur => AttackAction
        public void Decide_Chase_Adjacent_Attacks()
        {
            var world = Room(P(4, 4));
            var enemy = world.PlaceEnemy(P(4, 3), atkDmg: 3);

            Play(world, enemy, TestFactory.CreateBrainSettings(chaseCloser: 100));

            Assert.That(world.Player.CurrentHealth, Is.EqualTo(world.Player.MaxHealth - 3));
            Assert.That(enemy.Position, Is.EqualTo(P(4, 3)));
        }

        [Test] // cible adjacente : rester est exclu, seul le recul reste possible
        public void Decide_Chase_Adjacent_NeverStays()
        {
            var world = Room(P(4, 4));
            var enemy = world.PlaceEnemy(P(4, 3));

            Play(world, enemy, TestFactory.CreateBrainSettings(chaseStay: 100, chaseFurther: 1));

            Assert.That(Manhattan(enemy.Position, world.Player.Position), Is.EqualTo(2));
            Assert.That(world.Player.CurrentHealth, Is.EqualTo(world.Player.MaxHealth));
        }

        [Test] // cible adjacente, rester exclu et rien d'autre : total 0 => Stay quand meme, sans attaque
        public void Decide_Chase_Adjacent_OnlyStayProbability_StaysWithoutAttacking()
        {
            var world = Room(P(4, 4));
            var enemy = world.PlaceEnemy(P(4, 3));

            Play(world, enemy, TestFactory.CreateBrainSettings(chaseStay: 100));

            Assert.That(enemy.Position, Is.EqualTo(P(4, 3)));
            Assert.That(world.Player.CurrentHealth, Is.EqualTo(world.Player.MaxHealth));
        }

        // =========================================================
        // Chase : categories closer / stay / further
        // =========================================================

        [Test]
        public void Decide_Chase_Stay_KeepsPositionAndClearsHeading()
        {
            var world = Room(P(4, 6));
            var enemy = world.PlaceEnemyWithHeading(P(4, 2), P(4, 3));

            Play(world, enemy, TestFactory.CreateBrainSettings(chaseStay: 100));

            Assert.That(enemy.Position, Is.EqualTo(P(4, 3)));
            Assert.That(enemy.LastPosition, Is.EqualTo(P(4, 3)));
        }

        [Test]
        public void Decide_Chase_Further_MovesAway()
        {
            var world = Room(P(4, 4));
            var enemy = world.PlaceEnemy(P(4, 2));

            Play(world, enemy, TestFactory.CreateBrainSettings(chaseFurther: 100));

            Assert.That(Manhattan(enemy.Position, world.Player.Position), Is.EqualTo(3));
        }

        [Test] // deux directions qui rapprochent : moitie / moitie
        public void Decide_Chase_TwoCloserDirections_SplitEqually()
        {
            var counts = Distribution(random =>
            {
                var world = Room(P(4, 4));
                var enemy = world.PlaceEnemy(P(2, 2));
                Play(world, enemy, TestFactory.CreateBrainSettings(chaseCloser: 100), random);
                return enemy.Position;
            }, out int total);

            Assert.That(counts.Keys, Is.EquivalentTo(new[] { P(2, 3), P(3, 2) }));
            AssertShare(counts, total, P(2, 3), 1, 2);
            AssertShare(counts, total, P(3, 2), 1, 2);
        }

        [Test] // 1 direction closer (60) et 3 further (40 a repartir) : proportions exactes
        public void Decide_Chase_CategoryTotals_AreRespected()
        {
            var counts = Distribution(random =>
            {
                var world = Room(P(4, 4));
                var enemy = world.PlaceEnemy(P(4, 2));
                Play(world, enemy, TestFactory.CreateBrainSettings(chaseCloser: 60, chaseFurther: 40), random);
                return enemy.Position;
            }, out int total);

            AssertShare(counts, total, P(4, 3), 60, 100);  // closer : Nord
            AssertShare(counts, total, P(4, 1), 40, 300);  // further : Sud
            AssertShare(counts, total, P(5, 2), 40, 300);  // further : Est
            AssertShare(counts, total, P(3, 2), 40, 300);  // further : Ouest
            Assert.That(counts.ContainsKey(P(4, 2)), Is.False, "Stay a 0 : ne doit jamais sortir");
        }

        // =========================================================
        // Chase : cases occupees par une autre creature que la cible
        // =========================================================

        [Test] // seule case qui rapproche occupee, rien d'autre : Stay, et pas d'attaque entre monstres
        public void Decide_Chase_CloserTileOccupied_StaysWithoutHittingAlly()
        {
            var world = Room(P(4, 5));
            var enemy = world.PlaceEnemy(P(4, 1));
            var ally = world.PlaceEnemy(P(4, 2), maxHealth: 10);

            Play(world, enemy, TestFactory.CreateBrainSettings(chaseCloser: 100));

            Assert.That(enemy.Position, Is.EqualTo(P(4, 1)));
            Assert.That(ally.CurrentHealth, Is.EqualTo(10));
        }

        [Test] // closer vide : ses 100 % se reportent sur les autres categories
        public void Decide_Chase_CloserTileOccupied_FallsBackOnOtherCategories()
        {
            var world = Room(P(4, 5));
            var enemy = world.PlaceEnemy(P(4, 1));
            var ally = world.PlaceEnemy(P(4, 2), maxHealth: 10);

            Play(world, enemy, TestFactory.CreateBrainSettings(chaseCloser: 100, chaseFurther: 1));

            Assert.That(Manhattan(enemy.Position, world.Player.Position), Is.EqualTo(5));
            Assert.That(ally.CurrentHealth, Is.EqualTo(10));
        }

        [Test] // une des deux cases qui rapprochent est occupee : il prend l'autre
        public void Decide_Chase_OneOfTwoCloserTilesOccupied_TakesTheOther()
        {
            var world = Room(P(5, 5));
            var enemy = world.PlaceEnemy(P(3, 3));
            world.PlaceEnemy(P(3, 4));

            Play(world, enemy, TestFactory.CreateBrainSettings(chaseCloser: 100));

            Assert.That(enemy.Position, Is.EqualTo(P(4, 3)));
        }

        // =========================================================
        // Stroll : cap = Position - LastPosition
        // =========================================================

        [Test]
        public void Decide_Stroll_Forward_ContinuesHeading()
        {
            var world = Room(FarPlayer);
            var enemy = world.PlaceEnemyWithHeading(P(3, 2), P(3, 3), SHORT_SIGHT); // cap Nord

            Play(world, enemy, TestFactory.CreateBrainSettings(strollForward: 100));

            Assert.That(enemy.Position, Is.EqualTo(P(3, 4)));
        }

        [Test] // le cap n'est pas toujours Nord
        public void Decide_Stroll_Forward_HeadingEast()
        {
            var world = Room(FarPlayer);
            var enemy = world.PlaceEnemyWithHeading(P(2, 3), P(3, 3), SHORT_SIGHT); // cap Est

            Play(world, enemy, TestFactory.CreateBrainSettings(strollForward: 100));

            Assert.That(enemy.Position, Is.EqualTo(P(4, 3)));
        }

        [Test]
        public void Decide_Stroll_Backward_ReturnsToLastPosition()
        {
            var world = Room(FarPlayer);
            var enemy = world.PlaceEnemyWithHeading(P(3, 2), P(3, 3), SHORT_SIGHT);

            Play(world, enemy, TestFactory.CreateBrainSettings(strollBackward: 100));

            Assert.That(enemy.Position, Is.EqualTo(P(3, 2)));
        }

        [Test] // chaque cote a sa propre probabilite : meme valeur => moitie / moitie
        public void Decide_Stroll_EachSide_BothSidesEqually()
        {
            var counts = Distribution(random =>
            {
                var world = Room(FarPlayer);
                var enemy = world.PlaceEnemyWithHeading(P(3, 2), P(3, 3), SHORT_SIGHT);
                Play(world, enemy, TestFactory.CreateBrainSettings(strollEachSide: 100), random);
                return enemy.Position;
            }, out int total);

            Assert.That(counts.Keys, Is.EquivalentTo(new[] { P(2, 3), P(4, 3) }));
            AssertShare(counts, total, P(2, 3), 1, 2);
            AssertShare(counts, total, P(4, 3), 1, 2);
        }

        [Test]
        public void Decide_Stroll_Stay_KeepsPositionAndClearsHeading()
        {
            var world = Room(FarPlayer);
            var enemy = world.PlaceEnemyWithHeading(P(3, 2), P(3, 3), SHORT_SIGHT);

            Play(world, enemy, TestFactory.CreateBrainSettings(strollStay: 100));

            Assert.That(enemy.Position, Is.EqualTo(P(3, 3)));
            Assert.That(enemy.LastPosition, Is.EqualTo(P(3, 3)));
        }

        [Test] // 40 / 20 / 20 / 10 / 10 : proportions exactes
        public void Decide_Stroll_AllProbabilities_AreRespected()
        {
            var counts = Distribution(random =>
            {
                var world = Room(FarPlayer);
                var enemy = world.PlaceEnemyWithHeading(P(3, 3), P(3, 4), SHORT_SIGHT); // cap Nord
                Play(world, enemy, TestFactory.CreateBrainSettings(
                    strollForward: 40, strollEachSide: 20, strollBackward: 10, strollStay: 10), random);
                return enemy.Position;
            }, out int total);

            AssertShare(counts, total, P(3, 5), 40, 100); // forward
            AssertShare(counts, total, P(2, 4), 20, 100); // gauche
            AssertShare(counts, total, P(4, 4), 20, 100); // droite
            AssertShare(counts, total, P(3, 3), 10, 100); // backward
            AssertShare(counts, total, P(3, 4), 10, 100); // stay
        }

        // =========================================================
        // Stroll : murs et cases occupees
        // =========================================================

        [Test] // forward = mur, rien d'autre : total 0 => Stay
        public void Decide_Stroll_ForwardIsWall_Stays()
        {
            var world = Room(FarPlayer);
            var enemy = world.PlaceEnemyWithHeading(P(3, 6), P(3, 7), SHORT_SIGHT);

            Play(world, enemy, TestFactory.CreateBrainSettings(strollForward: 100));

            Assert.That(enemy.Position, Is.EqualTo(P(3, 7)));
        }

        [Test] // forward occupe par un allie : Stay, et pas d'attaque entre monstres
        public void Decide_Stroll_ForwardOccupied_StaysWithoutHittingAlly()
        {
            var world = Room(FarPlayer);
            var ally = world.PlaceEnemy(P(3, 4), maxHealth: 10);
            var enemy = world.PlaceEnemyWithHeading(P(3, 2), P(3, 3), SHORT_SIGHT);

            Play(world, enemy, TestFactory.CreateBrainSettings(strollForward: 100));

            Assert.That(enemy.Position, Is.EqualTo(P(3, 3)));
            Assert.That(ally.CurrentHealth, Is.EqualTo(10));
        }

        [Test] // un cote est un mur, seuls les cotes sont possibles : il prend l'autre cote
        public void Decide_Stroll_OneSideIsWall_TakesTheOtherSide()
        {
            var world = Room(FarPlayer);
            var enemy = world.PlaceEnemyWithHeading(P(1, 2), P(1, 3), SHORT_SIGHT); // Ouest (0,3) = mur

            Play(world, enemy, TestFactory.CreateBrainSettings(strollEachSide: 100));

            Assert.That(enemy.Position, Is.EqualTo(P(2, 3)));
        }

        [Test] // un cote bloque perd sa part ; l'autre garde la sienne (pas doublee) : 50 / 25 sur 75
        public void Decide_Stroll_OneSideIsWall_OtherSideKeepsItsOwnProbability()
        {
            var counts = Distribution(random =>
            {
                var world = Room(FarPlayer);
                var enemy = world.PlaceEnemyWithHeading(P(1, 2), P(1, 3), SHORT_SIGHT); // Ouest (0,3) = mur
                Play(world, enemy, TestFactory.CreateBrainSettings(strollForward: 50, strollEachSide: 25), random);
                return enemy.Position;
            }, out int total);

            Assert.That(counts.Keys, Is.EquivalentTo(new[] { P(1, 4), P(2, 3) }));
            AssertShare(counts, total, P(1, 4), 50, 75); // forward
            AssertShare(counts, total, P(2, 3), 25, 75); // cote Est
        }

        // =========================================================
        // Stroll sans cap (LastPosition == Position)
        // =========================================================

        [Test] // sans cap : les probabilites du SO sont ignorees, 4 cardinales a parts egales, Stay a 0
        public void Decide_Stroll_NoHeading_FourCardinalsEqually()
        {
            var counts = Distribution(random =>
            {
                var world = Room(FarPlayer);
                var enemy = world.PlaceEnemy(P(3, 3), visionRange: SHORT_SIGHT);
                Play(world, enemy, TestFactory.CreateBrainSettings(strollStay: 100, strollBackward: 100), random);
                return enemy.Position;
            }, out int total);

            Assert.That(counts.ContainsKey(P(3, 3)), Is.False, "Sans cap, rester est exclu");
            AssertShare(counts, total, P(3, 4), 1, 4);
            AssertShare(counts, total, P(4, 3), 1, 4);
            AssertShare(counts, total, P(3, 2), 1, 4);
            AssertShare(counts, total, P(2, 3), 1, 4);
        }

        [Test] // sans cap, un mur a l'Ouest : 3 cardinales a parts egales
        public void Decide_Stroll_NoHeading_WallExcluded()
        {
            var counts = Distribution(random =>
            {
                var world = Room(FarPlayer);
                var enemy = world.PlaceEnemy(P(1, 3), visionRange: SHORT_SIGHT);
                Play(world, enemy, TestFactory.CreateBrainSettings(), random);
                return enemy.Position;
            }, out int total);

            Assert.That(counts.Keys, Is.EquivalentTo(new[] { P(1, 4), P(2, 3), P(1, 2) }));
            AssertShare(counts, total, P(1, 4), 1, 3);
            AssertShare(counts, total, P(2, 3), 1, 3);
            AssertShare(counts, total, P(1, 2), 1, 3);
        }

        [Test] // sans cap et encercle : seul cas ou Stay passe outre, sans attaque entre monstres
        public void Decide_Stroll_NoHeading_Surrounded_Stays()
        {
            var world = Room(FarPlayer);
            var enemy = world.PlaceEnemy(P(3, 3), visionRange: SHORT_SIGHT);
            var allies = new[]
            {
                world.PlaceEnemy(P(3, 4), maxHealth: 10),
                world.PlaceEnemy(P(4, 3), maxHealth: 10),
                world.PlaceEnemy(P(3, 2), maxHealth: 10),
                world.PlaceEnemy(P(2, 3), maxHealth: 10)
            };

            Play(world, enemy, TestFactory.CreateBrainSettings());

            Assert.That(enemy.Position, Is.EqualTo(P(3, 3)));
            foreach (var ally in allies)
                Assert.That(ally.CurrentHealth, Is.EqualTo(10));
        }

        [Test] // jamais deux Stay de suite : le Stay efface le cap, le tour suivant bouge
        public void Decide_Stroll_AfterStay_MovesNextTurn()
        {
            var world = Room(FarPlayer);
            var enemy = world.PlaceEnemyWithHeading(P(3, 2), P(3, 3), SHORT_SIGHT);
            var brain = world.CreateBrain(enemy, TestFactory.CreateBrainSettings(strollStay: 100), new FakeRandom(0));

            Assert.That(brain.Decide().TryExecute(), Is.True);
            Assert.That(enemy.Position, Is.EqualTo(P(3, 3)));

            Assert.That(brain.Decide().TryExecute(), Is.True);
            Assert.That(Manhattan(enemy.Position, P(3, 3)), Is.EqualTo(1));
        }

        // =========================================================
        // Gardes du constructeur (settings est une struct : jamais null)
        // =========================================================

        private TestWorld _guardWorld;
        private Enemy _guardEnemy;
        private EnemyBrainSettings _guardSettings;

        [SetUp]
        public void SetUp()
        {
            _guardWorld = Room(FarPlayer);
            _guardEnemy = _guardWorld.PlaceEnemy(P(3, 3));
            _guardSettings = TestFactory.CreateBrainSettings();
        }

        [Test]
        public void Constructor_NullSelf_Throws()
        {
            var w = _guardWorld;
            Assert.That(() => new EnemyBrain(null, w.Player, w.Grid, w.Occupancy, w.Resolver, new FakeRandom(0), _guardSettings),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void Constructor_NullTarget_Throws()
        {
            var w = _guardWorld;
            Assert.That(() => new EnemyBrain(_guardEnemy, null, w.Grid, w.Occupancy, w.Resolver, new FakeRandom(0), _guardSettings),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void Constructor_NullGrid_Throws()
        {
            var w = _guardWorld;
            Assert.That(() => new EnemyBrain(_guardEnemy, w.Player, null, w.Occupancy, w.Resolver, new FakeRandom(0), _guardSettings),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void Constructor_NullOccupancyMap_Throws()
        {
            var w = _guardWorld;
            Assert.That(() => new EnemyBrain(_guardEnemy, w.Player, w.Grid, null, w.Resolver, new FakeRandom(0), _guardSettings),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void Constructor_NullResolver_Throws()
        {
            var w = _guardWorld;
            Assert.That(() => new EnemyBrain(_guardEnemy, w.Player, w.Grid, w.Occupancy, null, new FakeRandom(0), _guardSettings),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void Constructor_NullRandom_Throws()
        {
            var w = _guardWorld;
            Assert.That(() => new EnemyBrain(_guardEnemy, w.Player, w.Grid, w.Occupancy, w.Resolver, null, _guardSettings),
                Throws.TypeOf<ArgumentNullException>());
        }
    }
}