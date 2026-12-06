using System;
using System.Collections.Generic;
using FutharksAdventure.Core;
using NUnit.Framework;

namespace FutharksAdventure.Tests
{
    /// <summary>
    /// Gardes du DTO de biome (les mêmes vérifications seront faites dans OnValidate du BiomeLayersConfig).
    /// Deux ennemis sur le même palier sont AUTORISÉS (prévu pour plus tard).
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

            var dto = new BiomeLayersDto(15, 4, pool, weights);

            Assert.That(dto.EnemyDensity, Is.EqualTo(15));
            Assert.That(dto.EntryMinSpawnDistance, Is.EqualTo(4));
            Assert.That(dto.EnemyPool, Is.EqualTo(pool));
            Assert.That(dto.TiersWeight, Is.EqualTo(weights));
        }

        [Test]
        public void Constructor_NullEnemyPool_Throws()
        {
            Assert.That(() => new BiomeLayersDto(10, 3, null, Weights((1, 100))),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void Constructor_NullTiersWeight_Throws()
        {
            Assert.That(() => new BiomeLayersDto(10, 3, Pool(1), null),
                Throws.TypeOf<ArgumentNullException>());
        }

        // --- Densité [0, 100] et distance minimale à l'entrée >= 1 ---

        [TestCase(0)]
        [TestCase(100)]
        public void Constructor_DensityBounds_AreAccepted(int density)
        {
            Assert.That(() => new BiomeLayersDto(density, 3, Pool(1), Weights((1, 100))), Throws.Nothing);
        }

        [TestCase(-1)]
        [TestCase(101)]
        public void Constructor_DensityOutOfRange_Throws(int density)
        {
            Assert.That(() => new BiomeLayersDto(density, 3, Pool(1), Weights((1, 100))),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test] // 0 rendrait l'entrée éligible : un ennemi pourrait tomber sur le joueur
        public void Constructor_EntryMinSpawnDistanceZero_Throws()
        {
            Assert.That(() => new BiomeLayersDto(10, 0, Pool(1), Weights((1, 100))),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test]
        public void Constructor_EntryMinSpawnDistanceOne_IsAccepted()
        {
            Assert.That(() => new BiomeLayersDto(10, 1, Pool(1), Weights((1, 100))), Throws.Nothing);
        }

        // --- Poids ---

        [Test]
        public void Constructor_NegativeWeight_Throws()
        {
            Assert.That(() => new BiomeLayersDto(10, 3, Pool(1, 2), Weights((1, 100), (2, -1))),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test]
        public void Constructor_AllWeightsZero_Throws()
        {
            Assert.That(() => new BiomeLayersDto(10, 3, Pool(1, 2), Weights((1, 0), (2, 0))),
                Throws.TypeOf<ArgumentException>());
        }

        [Test] // aucune entrée = total 0
        public void Constructor_EmptyTiersWeight_Throws()
        {
            Assert.That(() => new BiomeLayersDto(10, 3, Pool(1), Weights()),
                Throws.TypeOf<ArgumentException>());
        }

        [Test] // un palier qui peut être tiré doit avoir au moins un ennemi dans le pool
        public void Constructor_PositiveWeightOnTierWithoutEnemy_Throws()
        {
            Assert.That(() => new BiomeLayersDto(10, 3, Pool(1), Weights((1, 50), (3, 50))),
                Throws.TypeOf<ArgumentException>());
        }

        [Test] // poids 0 = jamais tiré : un palier sans ennemi est toléré
        public void Constructor_ZeroWeightOnTierWithoutEnemy_IsAccepted()
        {
            Assert.That(() => new BiomeLayersDto(10, 3, Pool(1), Weights((1, 100), (3, 0))),
                Throws.Nothing);
        }

        [Test]
        public void Constructor_SeveralEnemiesOnSameTier_IsAccepted()
        {
            Assert.That(() => new BiomeLayersDto(10, 3, Pool(1, 1, 2), Weights((1, 60), (2, 40))),
                Throws.Nothing);
        }

        [Test] // un ennemi dont le palier n'a pas de poids à cet étage n'est simplement jamais tiré
        public void Constructor_EnemyTierWithoutWeight_IsAccepted()
        {
            Assert.That(() => new BiomeLayersDto(10, 3, Pool(1, 2), Weights((1, 100))),
                Throws.Nothing);
        }
    }
}