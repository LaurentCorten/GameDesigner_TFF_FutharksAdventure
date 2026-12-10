using System;
using System.Collections.Generic;
using FutharksAdventure.Core;
using NUnit.Framework;

namespace FutharksAdventure.Tests
{
    /// <summary>
    /// Gardes du DTO de biome (le OnValidate du BiomeLayersConfig passera par le mapper et ce DTO).
    /// Règles des paliers listés : poids >= 0, palier unique dans la liste, au moins un ennemi du palier dans le pool,
    /// total des poids > 0.
    /// Deux ennemis sur le même palier sont AUTORISÉS (prévu pour plus tard).
    /// Points par étage passé : >= 0.
    /// </summary>
    public class BiomeLayersDtoTests
    {
        private static List<EnemyDto> Pool(params int[] tiers)
        {
            var pool = new List<EnemyDto>();
            for (int i = 0; i < tiers.Length; i++)
                pool.Add(TestFactory.CreateEnemyDto(name: $"Enemy{i}", difficultyTier: tiers[i]));
            return pool;
        }

        private static List<(int difficultyTier, int weight)> Weights(params (int difficultyTier, int weight)[] weights)
            => new List<(int difficultyTier, int weight)>(weights);

        [Test]
        public void Constructor_StoresValues()
        {
            var pool = Pool(1, 2);
            var weights = Weights((1, 70), (2, 30));

            var dto = TestFactory.CreateBiomeLayersDto(enemyDensity: 15, entryMinSpawnDistance: 4,
                enemyPool: pool, tiersWeight: weights, floorCompletionPoints: 80);

            Assert.That(dto.EnemyDensity, Is.EqualTo(15));
            Assert.That(dto.EntryMinSpawnDistance, Is.EqualTo(4));
            Assert.That(dto.FloorCompletionPoints, Is.EqualTo(80));
            Assert.That(dto.EnemyPool, Is.EqualTo(pool));
            Assert.That(dto.TiersWeight, Is.EqualTo(weights));
        }

        // Les deux tests null passent par le constructeur : la fabrique remplace null par une valeur par défaut.

        [Test]
        public void Constructor_NullEnemyPool_Throws()
        {
            Assert.That(() => new BiomeLayersDto(10, 3, TestFactory.DEFAULT_FLOOR_COMPLETION_POINTS, null, Weights((1, 100))),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void Constructor_NullTiersWeight_Throws()
        {
            Assert.That(() => new BiomeLayersDto(10, 3, TestFactory.DEFAULT_FLOOR_COMPLETION_POINTS, Pool(1), null),
                Throws.TypeOf<ArgumentNullException>());
        }

        // --- Densité [0, 100] et distance minimale à l'entrée >= 1 ---

        [TestCase(0)]
        [TestCase(100)]
        public void Constructor_DensityBounds_AreAccepted(int density)
        {
            Assert.That(() => TestFactory.CreateBiomeLayersDto(enemyDensity: density, entryMinSpawnDistance: 3, enemyPool: Pool(1), tiersWeight: Weights((1, 100))), Throws.Nothing);
        }

        [TestCase(-1)]
        [TestCase(101)]
        public void Constructor_DensityOutOfRange_Throws(int density)
        {
            Assert.That(() => TestFactory.CreateBiomeLayersDto(enemyDensity: density, entryMinSpawnDistance: 3, enemyPool: Pool(1), tiersWeight: Weights((1, 100))),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test] // 0 rendrait l'entrée éligible : un ennemi pourrait tomber sur le joueur
        public void Constructor_EntryMinSpawnDistanceZero_Throws()
        {
            Assert.That(() => TestFactory.CreateBiomeLayersDto(enemyDensity: 10, entryMinSpawnDistance: 0, enemyPool: Pool(1), tiersWeight: Weights((1, 100))),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test]
        public void Constructor_EntryMinSpawnDistanceOne_IsAccepted()
        {
            Assert.That(() => TestFactory.CreateBiomeLayersDto(enemyDensity: 10, entryMinSpawnDistance: 1, enemyPool: Pool(1), tiersWeight: Weights((1, 100))), Throws.Nothing);
        }

        // --- Points par étage passé >= 0 ---

        [Test] // un biome qui ne rapporte rien à la sortie reste une config valable
        public void Constructor_FloorCompletionPointsZero_IsAccepted()
        {
            Assert.That(() => TestFactory.CreateBiomeLayersDto(floorCompletionPoints: 0), Throws.Nothing);
        }

        [Test]
        public void Constructor_NegativeFloorCompletionPoints_Throws()
        {
            Assert.That(() => TestFactory.CreateBiomeLayersDto(floorCompletionPoints: -1),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        // --- Poids ---

        [Test]
        public void Constructor_NegativeWeight_Throws()
        {
            Assert.That(() => TestFactory.CreateBiomeLayersDto(enemyDensity: 10, entryMinSpawnDistance: 3, enemyPool: Pool(1, 2), tiersWeight: Weights((1, 100), (2, -1))),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test]
        public void Constructor_AllWeightsZero_Throws()
        {
            Assert.That(() => TestFactory.CreateBiomeLayersDto(enemyDensity: 10, entryMinSpawnDistance: 3, enemyPool: Pool(1, 2), tiersWeight: Weights((1, 0), (2, 0))),
                Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void Constructor_EmptyTiersWeight_Throws()
        {
            Assert.That(() => TestFactory.CreateBiomeLayersDto(enemyDensity: 10, entryMinSpawnDistance: 3, enemyPool: Pool(1), tiersWeight: Weights()),
                Throws.TypeOf<ArgumentException>());
        }

        [Test] // une seule entrée au poids 0 : rien ne peut être tiré
        public void Constructor_SingleZeroWeight_Throws()
        {
            Assert.That(() => TestFactory.CreateBiomeLayersDto(enemyDensity: 10, entryMinSpawnDistance: 3, enemyPool: Pool(1), tiersWeight: Weights((1, 0))),
                Throws.TypeOf<ArgumentException>());
        }

        // --- Paliers listés ---

        [Test] // un palier qui peut être tiré doit avoir au moins un ennemi dans le pool
        public void Constructor_PositiveWeightOnTierWithoutEnemy_Throws()
        {
            Assert.That(() => TestFactory.CreateBiomeLayersDto(enemyDensity: 10, entryMinSpawnDistance: 3, enemyPool: Pool(1), tiersWeight: Weights((1, 50), (3, 50))),
                Throws.TypeOf<ArgumentException>());
        }

        [Test] // même à poids 0, un palier listé sans ennemi est une erreur de config
        public void Constructor_ZeroWeightOnTierWithoutEnemy_Throws()
        {
            Assert.That(() => TestFactory.CreateBiomeLayersDto(enemyDensity: 10, entryMinSpawnDistance: 3, enemyPool: Pool(1), tiersWeight: Weights((1, 100), (3, 0))),
                Throws.TypeOf<ArgumentException>());
        }

        [Test] // plusieurs ennemis sur un même palier : autorisé (le doublon est dans le pool, pas dans les poids)
        public void Constructor_SeveralEnemiesOnSameTier_IsAccepted()
        {
            Assert.That(() => TestFactory.CreateBiomeLayersDto(enemyDensity: 10, entryMinSpawnDistance: 3, enemyPool: Pool(1, 1, 2), tiersWeight: Weights((1, 60), (2, 40))),
                Throws.Nothing);
        }

        [Test] // un ennemi dont le palier n'a pas de poids à cet étage n'est simplement jamais tiré
        public void Constructor_EnemyTierWithoutWeight_IsAccepted()
        {
            Assert.That(() => TestFactory.CreateBiomeLayersDto(enemyDensity: 10, entryMinSpawnDistance: 3, enemyPool: Pool(1, 2), tiersWeight: Weights((1, 100))),
                Throws.Nothing);
        }

        [Test] // l'ordre des paliers dans la liste n'a pas d'importance
        public void Constructor_UnorderedTiers_IsAccepted()
        {
            Assert.That(() => TestFactory.CreateBiomeLayersDto(enemyDensity: 10, entryMinSpawnDistance: 3, enemyPool: Pool(1, 2, 3), tiersWeight: Weights((3, 20), (1, 50), (2, 30))),
                Throws.Nothing);
        }
    }
}