using FutharksAdventure.Core;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FutharksAdventure.Tests
{
    /// <summary>
    /// Tests de EntityGenerator (une instance par étage).
    /// - Petit étage fixe (TestFloors.CreateTwoRoomsFloorData) : comptes exacts, voir les distances
    ///   documentées dans TestFloors.
    /// - Étages générés (GridGenerator, réglages par défaut) : propriétés vraies pour toutes les seeds.
    ///   Comme dans le jeu, le même Random sert à générer la grille puis les entités.
    /// Règles :
    ///   case éligible = case de pièce (couloirs et croisements 1x1 exclus), praticable,
    ///                   distance BFS à l'entrée >= EntryMinSpawnDistance (inclusive) ;
    ///   nombre = éligibles x densité / 100 (division entière), au moins 1 si densité > 0.
    /// Le joueur passé à CreateAndPlaceEnemies sert de cible aux cerveaux : il n'est PAS stocké
    /// par le générateur (la cible ne doit pas être ancrée dans sa structure).
    /// </summary>
    public class EntityGeneratorTests
    {
        private const int SEED_COUNT = 1000;
        private const int SOME_SEEDS = 100;
        private const int MANY_SEEDS_TIMEOUT_MS = 30000;

        // --- Outils ---

        private static TestWorld CreateSmallWorld(int seed = 0)
            => TestWorld.CreateForFloor(TestFloors.CreateTwoRoomsFloorData(), new Random(seed));

        /// <summary>Comme dans le jeu : un seul Random pour la grille puis les entités.</summary>
        private static TestWorld CreateGeneratedWorld(int seed)
        {
            var random = new Random(seed);
            FloorData floor = GridGenerator.GenerateFloor(TestFactory.CreateBaseLayerDto(), random);
            return TestWorld.CreateForFloor(floor, random);
        }

        /// <summary>Place le joueur puis les ennemis, comme le fera le Bootstrap.</summary>
        private static IReadOnlyList<EnemyBrain> PopulateFloor(TestWorld world, BiomeLayersDto biome)
        {
            EntityGenerator generator = world.CreateEntityGenerator(biome);
            generator.PlacePlayer(world.Player);
            return generator.CreateAndPlaceEnemies(world.Player);
        }

        private static void ForManySeeds(int seedCount, Action<int> check)
        {
            TestTimeout.Run(() =>
            {
                for (int seed = 0; seed < seedCount; seed++)
                    check(seed);
            }, MANY_SEEDS_TIMEOUT_MS);
        }

        /// <summary>La règle d'éligibilité, réécrite à part pour vérifier le générateur.</summary>
        private static List<GridPosition> EligiblePositions(FloorData floor, int minSpawnDistance)
        {
            FloorGrid grid = floor.FloorGrid;
            DistanceMap fromEntry = DistanceMap.Bake(grid, grid.GetEntryPosition());
            var result = new List<GridPosition>();

            foreach (RoomData room in floor.RoomsData)
                for (int x = room.MinX; x <= room.MaxX; x++)
                    for (int y = room.MinY; y <= room.MaxY; y++)
                    {
                        var pos = new GridPosition(x, y);
                        if (grid.IsWalkable(pos) && fromEntry.GetTileValue(pos) >= minSpawnDistance)
                            result.Add(pos);
                    }

            return result;
        }

        private static int ExpectedEnemyCount(int eligibleCount, int density)
        {
            int count = eligibleCount * density / 100;
            return density > 0 && count == 0 ? Math.Min(1, eligibleCount) : count;
        }

        private static List<Enemy> Selves(IReadOnlyList<EnemyBrain> brains)
            => brains.Select(b => b.Self).ToList();

        // ==================================================================
        // Constructeur
        // ==================================================================

        [Test]
        public void Constructor_DefaultFloorData_Throws()
        {
            var world = CreateSmallWorld();

            Assert.That(() => new EntityGenerator(default(FloorData), world.Occupancy, world.Resolver,
                    world.Random, TestFactory.CreateBiomeLayersDto()),
                Throws.InstanceOf<ArgumentException>());
        }

        [Test]
        public void Constructor_NullOccupancyMap_Throws()
        {
            var world = CreateSmallWorld();

            Assert.That(() => new EntityGenerator(world.FloorData, null, world.Resolver,
                    world.Random, TestFactory.CreateBiomeLayersDto()),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void Constructor_NullIntentResolver_Throws()
        {
            var world = CreateSmallWorld();

            Assert.That(() => new EntityGenerator(world.FloorData, world.Occupancy, null,
                    world.Random, TestFactory.CreateBiomeLayersDto()),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void Constructor_NullRandom_Throws()
        {
            var world = CreateSmallWorld();

            Assert.That(() => new EntityGenerator(world.FloorData, world.Occupancy, world.Resolver,
                    null, TestFactory.CreateBiomeLayersDto()),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test] // un DTO par défaut (jamais construit) n'a pas de listes : erreur de câblage
        public void Constructor_DefaultBiomeLayersDto_Throws()
        {
            var world = CreateSmallWorld();

            Assert.That(() => new EntityGenerator(world.FloorData, world.Occupancy, world.Resolver,
                    world.Random, default(BiomeLayersDto)),
                Throws.InstanceOf<ArgumentException>());
        }

        // ==================================================================
        // CreatePlayer
        // ==================================================================

        [Test]
        public void CreatePlayer_CopiesDtoValues()
        {
            var generator = CreateSmallWorld().CreateEntityGenerator(TestFactory.CreateBiomeLayersDto());
            var dto = TestFactory.CreatePlayerDto(maxHealth: 21, food: 99, hatchets: 5, visionRange: 7, atkDmg: 2);

            Player player = EntityGenerator.CreatePlayer(dto);

            Assert.That(player.MaxHealth, Is.EqualTo(21));
            Assert.That(player.CurrentHealth, Is.EqualTo(21));
            Assert.That(player.Food, Is.EqualTo(99));
            Assert.That(player.Hatchets, Is.EqualTo(5));
            Assert.That(player.VisionRange, Is.EqualTo(7));
            Assert.That(player.AttackDamage, Is.EqualTo(2));
        }

        [Test] // créer n'est pas placer : rien sur la carte, aucun événement
        public void CreatePlayer_DoesNotPlaceNorPublish()
        {
            var world = CreateSmallWorld();
            var generator = world.CreateEntityGenerator(TestFactory.CreateBiomeLayersDto());
            var placed = new EventRecorder<EntityPlaced>(world.Bus);

            EntityGenerator.CreatePlayer(TestFactory.CreatePlayerDto());

            Assert.That(placed.Count, Is.EqualTo(0));
            Assert.That(world.Occupancy.IsOccupied(world.Grid.GetEntryPosition()), Is.False);
        }

        // ==================================================================
        // PlacePlayer
        // ==================================================================

        [Test]
        public void PlacePlayer_PutsPlayerOnEntry()
        {
            var world = CreateSmallWorld();
            var generator = world.CreateEntityGenerator(TestFactory.CreateBiomeLayersDto());
            GridPosition entry = world.Grid.GetEntryPosition();

            generator.PlacePlayer(world.Player);

            Assert.That(world.Player.Position, Is.EqualTo(entry));
            Assert.That(world.Occupancy.GetEntity(entry), Is.SameAs(world.Player));
        }

        [Test]
        public void PlacePlayer_PublishesEntityPlacedOnceWithPlayer()
        {
            var world = CreateSmallWorld();
            var generator = world.CreateEntityGenerator(TestFactory.CreateBiomeLayersDto());
            var placed = new EventRecorder<EntityPlaced>(world.Bus);

            generator.PlacePlayer(world.Player);

            Assert.That(placed.Count, Is.EqualTo(1));
            Assert.That(placed.Received[0].Entity, Is.SameAs(world.Player));
        }

        [Test]
        public void PlacePlayer_Null_Throws()
        {
            var generator = CreateSmallWorld().CreateEntityGenerator(TestFactory.CreateBiomeLayersDto());

            Assert.That(() => generator.PlacePlayer(null), Throws.TypeOf<ArgumentNullException>());
        }

        [Test] // deux fois sur le même étage = bug
        public void PlacePlayer_TwiceOnSameFloor_Throws()
        {
            var world = CreateSmallWorld();
            var generator = world.CreateEntityGenerator(TestFactory.CreateBiomeLayersDto());
            generator.PlacePlayer(world.Player);

            Assert.That(() => generator.PlacePlayer(world.Player), Throws.TypeOf<InvalidOperationException>());
        }

        [Test] // joueur créé une fois par run, placé à chaque étage : ses stats le suivent
        public void PlacePlayer_SamePlayerOnNextFloor_KeepsStatsAndStandsOnNewEntry()
        {
            var firstFloor = CreateSmallWorld();
            var firstGenerator = firstFloor.CreateEntityGenerator(TestFactory.CreateBiomeLayersDto());
            Player player = EntityGenerator.CreatePlayer(TestFactory.CreatePlayerDto(maxHealth: 17));
            firstGenerator.PlacePlayer(player);
            player.TakeDamage(5);

            var nextFloor = CreateGeneratedWorld(42);
            nextFloor.CreateEntityGenerator(TestFactory.CreateBiomeLayersDto()).PlacePlayer(player);

            Assert.That(player.Position, Is.EqualTo(nextFloor.Grid.GetEntryPosition()));
            Assert.That(nextFloor.Occupancy.GetEntity(player.Position), Is.SameAs(player));
            Assert.That(player.CurrentHealth, Is.EqualTo(12));
        }

        // ==================================================================
        // CreateAndPlaceEnemies - petit étage fixe
        // ==================================================================

        [Test]
        public void CreateAndPlaceEnemies_NullPlayer_Throws()
        {
            var generator = CreateSmallWorld().CreateEntityGenerator(TestFactory.CreateBiomeLayersDto());

            Assert.That(() => generator.CreateAndPlaceEnemies(null), Throws.TypeOf<ArgumentNullException>());
        }

        // Petit étage : 18 cases de pièce. Voir les distances dans TestFloors.CreateTwoRoomsFloorData.
        [TestCase(100, 1, 17)] // tout sauf l'entrée (distance 0)
        [TestCase(50, 1, 8)]   // 17 x 50 / 100 = 8,5 -> 8 (division entière)
        [TestCase(1, 1, 1)]    // 17 x 1 / 100 = 0 -> minimum 1 car densité > 0
        [TestCase(0, 1, 0)]    // densité 0 : aucun ennemi
        [TestCase(100, 3, 12)] // A : 3 cases à 3 ou 4 + B : 9 cases
        [TestCase(100, 4, 10)] // distance min inclusive : le coin (5,5) à 4 est éligible
        [TestCase(100, 8, 9)]  // la porte de B (10,4) à 8 est éligible
        [TestCase(100, 9, 8)]  // ... mais plus à 9
        public void CreateAndPlaceEnemies_SmallFloor_CountIsDensityOfEligibleTiles(int density, int minSpawnDistance, int expected)
        {
            var world = CreateSmallWorld();
            var biome = TestFactory.CreateBiomeLayersDto(enemyDensity: density, entryMinSpawnDistance: minSpawnDistance);

            IReadOnlyList<EnemyBrain> brains = PopulateFloor(world, biome);

            Assert.That(brains.Count, Is.EqualTo(expected));
        }

        [Test] // à 5, toute la pièce A est trop proche : tous les ennemis sont dans B (x de 10 à 12)
        public void CreateAndPlaceEnemies_SmallFloor_NoEnemyCloserThanMinDistance()
        {
            var world = CreateSmallWorld();
            var biome = TestFactory.CreateBiomeLayersDto(enemyDensity: 100, entryMinSpawnDistance: 5);

            IReadOnlyList<EnemyBrain> brains = PopulateFloor(world, biome);

            Assert.That(brains.Count, Is.EqualTo(9));
            foreach (Enemy enemy in Selves(brains))
                Assert.That(enemy.Position.X, Is.InRange(10, 12), $"Ennemi trop proche en {enemy.Position}");
        }

        [Test] // le couloir (x de 6 à 9, y = 4) n'est jamais un point d'apparition
        public void CreateAndPlaceEnemies_SmallFloor_NeverInCorridor()
        {
            ForManySeeds(SOME_SEEDS, seed =>
            {
                var world = CreateSmallWorld(seed);
                var biome = TestFactory.CreateBiomeLayersDto(enemyDensity: 100, entryMinSpawnDistance: 1);

                foreach (Enemy enemy in Selves(PopulateFloor(world, biome)))
                    Assert.That(world.FloorData.RoomsData.Any(r => r.Contains(enemy.Position)), Is.True,
                        $"seed {seed} : ennemi hors pièce en {enemy.Position}");
            });
        }

        // ==================================================================
        // CreateAndPlaceEnemies - ennemis, cerveaux et événements
        // ==================================================================

        [Test]
        public void CreateAndPlaceEnemies_EachBrainHasItsOwnPlacedEnemy()
        {
            var world = CreateSmallWorld();

            IReadOnlyList<EnemyBrain> brains = PopulateFloor(world, TestFactory.CreateBiomeLayersDto(enemyDensity: 100, entryMinSpawnDistance: 1));
            List<Enemy> enemies = Selves(brains);

            Assert.That(brains, Is.All.Not.Null);
            Assert.That(brains, Is.Unique);
            Assert.That(enemies, Is.All.Not.Null);
            Assert.That(enemies, Is.Unique);
            foreach (Enemy enemy in enemies)
                Assert.That(world.Occupancy.GetEntity(enemy.Position), Is.SameAs(enemy));
        }

        [Test]
        public void CreateAndPlaceEnemies_PublishesOneEntityPlacedPerEnemy()
        {
            var world = CreateSmallWorld();
            var generator = world.CreateEntityGenerator(TestFactory.CreateBiomeLayersDto(enemyDensity: 100, entryMinSpawnDistance: 1));
            generator.PlacePlayer(world.Player);
            var placed = new EventRecorder<EntityPlaced>(world.Bus);

            List<Enemy> enemies = Selves(generator.CreateAndPlaceEnemies(world.Player));

            Assert.That(placed.Count, Is.EqualTo(enemies.Count));
            Assert.That(placed.Received.Select(e => e.Entity), Is.EquivalentTo(enemies));
        }

        [Test] // le joueur reste seul sur sa case et n'est pas re-publié
        public void CreateAndPlaceEnemies_DoesNotTouchPlayer()
        {
            var world = CreateSmallWorld();
            var generator = world.CreateEntityGenerator(TestFactory.CreateBiomeLayersDto(enemyDensity: 100, entryMinSpawnDistance: 1));
            generator.PlacePlayer(world.Player);
            var placed = new EventRecorder<EntityPlaced>(world.Bus);

            generator.CreateAndPlaceEnemies(world.Player);

            Assert.That(world.Occupancy.GetEntity(world.Grid.GetEntryPosition()), Is.SameAs(world.Player));
            Assert.That(placed.Received.Select(e => e.Entity), Has.None.SameAs(world.Player));
        }

        [Test]
        public void CreateAndPlaceEnemies_EnemyStatsComeFromDto()
        {
            var world = CreateSmallWorld();
            var dto = TestFactory.CreateEnemyDto(name: "Draugr", difficultyTier: 2, maxHealth: 12, visionRange: 4, atkDmg: 5, scoreValue: 25);
            var biome = TestFactory.CreateBiomeLayersDto(
                enemyPool: new List<EnemyDto> { dto },
                tiersWeight: new List<(int difficultyTier, int weight)> { (2, 100) },
                enemyDensity: 100, entryMinSpawnDistance: 1);

            List<Enemy> enemies = Selves(PopulateFloor(world, biome));

            Assert.That(enemies, Is.Not.Empty);
            foreach (Enemy enemy in enemies)
            {
                Assert.That(enemy.Name, Is.EqualTo("Draugr"));
                Assert.That(enemy.DifficultyTier, Is.EqualTo(2));
                Assert.That(enemy.MaxHealth, Is.EqualTo(12));
                Assert.That(enemy.CurrentHealth, Is.EqualTo(12));
                Assert.That(enemy.VisionRange, Is.EqualTo(4));
                Assert.That(enemy.AttackDamage, Is.EqualTo(5));
                Assert.That(enemy.ScoreValue, Is.EqualTo(25));
            }
        }

        // ==================================================================
        // CreateAndPlaceEnemies - tirage des paliers
        // ==================================================================

        private static BiomeLayersDto TwoTiersBiome(int weightTier1, int weightTier2)
        {
            return TestFactory.CreateBiomeLayersDto(
                enemyPool: new List<EnemyDto>
                {
                    TestFactory.CreateEnemyDto(name: "Low", difficultyTier: 1),
                    TestFactory.CreateEnemyDto(name: "High", difficultyTier: 2)
                },
                tiersWeight: new List<(int difficultyTier, int weight)> { (1, weightTier1), (2, weightTier2) },
                enemyDensity: 100,
                entryMinSpawnDistance: 1);
        }

        [TestCase(0, 100, "High")]
        [TestCase(100, 0, "Low")]
        public void CreateAndPlaceEnemies_TierWithZeroWeight_IsNeverPicked(int weightTier1, int weightTier2, string expectedName)
        {
            ForManySeeds(SOME_SEEDS, seed =>
            {
                List<Enemy> enemies = Selves(PopulateFloor(CreateSmallWorld(seed), TwoTiersBiome(weightTier1, weightTier2)));

                Assert.That(enemies.Select(e => e.Name), Is.All.EqualTo(expectedName), $"seed {seed}");
            });
        }

        [Test] // 50/50 sur 17 ennemis et 100 seeds : les deux paliers apparaissent
        public void CreateAndPlaceEnemies_BothWeightedTiers_AreBothPicked()
        {
            var names = new HashSet<string>();

            ForManySeeds(SOME_SEEDS, seed =>
            {
                foreach (Enemy enemy in Selves(PopulateFloor(CreateSmallWorld(seed), TwoTiersBiome(50, 50))))
                    names.Add(enemy.Name);
            });

            Assert.That(names, Is.EquivalentTo(new[] { "Low", "High" }));
        }

        /// <summary>Deux ennemis sur le palier 1 (seul tiré), un sur le palier 2 (poids 0).</summary>
        private static BiomeLayersDto SameTierBiome()
        {
            return TestFactory.CreateBiomeLayersDto(
                enemyPool: new List<EnemyDto>
                {
                    TestFactory.CreateEnemyDto(name: "LowA", difficultyTier: 1),
                    TestFactory.CreateEnemyDto(name: "LowB", difficultyTier: 1),
                    TestFactory.CreateEnemyDto(name: "High", difficultyTier: 2)
                },
                tiersWeight: new List<(int difficultyTier, int weight)> { (1, 100), (2, 0) },
                enemyDensity: 100,
                entryMinSpawnDistance: 1);
        }

        [Test] // plusieurs ennemis sur un même palier : autorisé, seuls ceux du palier tiré sortent
        public void CreateAndPlaceEnemies_SeveralEnemiesOnPickedTier_OnlyThoseArePicked()
        {
            ForManySeeds(SOME_SEEDS, seed =>
            {
                foreach (Enemy enemy in Selves(PopulateFloor(CreateSmallWorld(seed), SameTierBiome())))
                    Assert.That(enemy.Name, Is.EqualTo("LowA").Or.EqualTo("LowB"), $"seed {seed}");
            });
        }

        [Test] // choix uniforme dans le palier : les deux ennemis du palier finissent par sortir
        public void CreateAndPlaceEnemies_SeveralEnemiesOnPickedTier_AllCanBePicked()
        {
            var names = new HashSet<string>();

            ForManySeeds(SOME_SEEDS, seed =>
            {
                foreach (Enemy enemy in Selves(PopulateFloor(CreateSmallWorld(seed), SameTierBiome())))
                    names.Add(enemy.Name);
            });

            Assert.That(names, Is.EquivalentTo(new[] { "LowA", "LowB" }));
        }

        // ==================================================================
        // Étages générés (toutes seeds)
        // ==================================================================

        [Test]
        public void CreateAndPlaceEnemies_GeneratedFloors_CountIsDensityOfEligibleTiles()
        {
            var biome = TestFactory.CreateBiomeLayersDto(enemyDensity: 10, entryMinSpawnDistance: 3);

            ForManySeeds(SOME_SEEDS, seed =>
            {
                var world = CreateGeneratedWorld(seed);
                int eligible = EligiblePositions(world.FloorData, biome.EntryMinSpawnDistance).Count;

                IReadOnlyList<EnemyBrain> brains = PopulateFloor(world, biome);

                Assert.That(brains.Count, Is.EqualTo(ExpectedEnemyCount(eligible, biome.EnemyDensity)), $"seed {seed}");
            });
        }

        [Test]
        public void CreateAndPlaceEnemies_GeneratedFloors_PositionsAreEligibleAndDistinct()
        {
            var biome = TestFactory.CreateBiomeLayersDto(enemyDensity: 30, entryMinSpawnDistance: 3);

            ForManySeeds(SOME_SEEDS, seed =>
            {
                var world = CreateGeneratedWorld(seed);
                var eligible = new HashSet<GridPosition>(EligiblePositions(world.FloorData, biome.EntryMinSpawnDistance));

                List<GridPosition> positions = Selves(PopulateFloor(world, biome)).Select(e => e.Position).ToList();

                Assert.That(positions, Is.Unique, $"seed {seed}");
                foreach (GridPosition pos in positions)
                    Assert.That(eligible.Contains(pos), Is.True, $"seed {seed} : {pos} n'est pas éligible");
            });
        }

        [Test] // test validé en review (23/11) : toute entité placée par le générateur est sur du praticable
        public void Populate_GeneratedFloors_AllEntitiesOnWalkableTiles()
        {
            var biome = TestFactory.CreateBiomeLayersDto(enemyDensity: 30, entryMinSpawnDistance: 3);

            ForManySeeds(SEED_COUNT, seed =>
            {
                var world = CreateGeneratedWorld(seed);

                List<Enemy> enemies = Selves(PopulateFloor(world, biome));

                Assert.That(world.Grid.IsWalkable(world.Player.Position), Is.True, $"seed {seed} : joueur");
                foreach (Enemy enemy in enemies)
                    Assert.That(world.Grid.IsWalkable(enemy.Position), Is.True, $"seed {seed} : ennemi en {enemy.Position}");
            });
        }

        [Test]
        public void Populate_SameSeed_SameEnemies()
        {
            var biome = TwoTiersBiome(50, 50);

            for (int seed = 0; seed < 20; seed++)
            {
                var first = Selves(PopulateFloor(CreateGeneratedWorld(seed), biome)).Select(e => (e.Name, e.Position)).ToList();
                var second = Selves(PopulateFloor(CreateGeneratedWorld(seed), biome)).Select(e => (e.Name, e.Position)).ToList();

                Assert.That(second, Is.EqualTo(first), $"seed {seed}");
            }
        }
    }
}