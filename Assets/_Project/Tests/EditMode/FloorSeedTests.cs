using System;
using System.Collections.Generic;
using NUnit.Framework;
using FutharksAdventure.Core;

namespace FutharksAdventure.Tests
{
    public class FloorSeedTests
    {
        private const int FLOORS_CHECKED = 100;
        private static readonly int[] RunSeeds = { 0, 1, 42, -7, 123456789, int.MaxValue, int.MinValue };

        [TestCaseSource(nameof(RunSeeds))]
        public void Derive_SameInputs_ReturnsSameSeed(int runSeed)
        {
            for (int floor = 1; floor <= FLOORS_CHECKED; floor++)
                Assert.That(FloorSeed.Derive(runSeed, floor), Is.EqualTo(FloorSeed.Derive(runSeed, floor)),
                    $"Etage {floor}");
        }

        [TestCaseSource(nameof(RunSeeds))]
        public void Derive_DifferentFloorsOfARun_ReturnDifferentSeeds(int runSeed)
        {
            var seen = new HashSet<int>();

            for (int floor = 1; floor <= FLOORS_CHECKED; floor++)
                Assert.That(seen.Add(FloorSeed.Derive(runSeed, floor)), Is.True,
                    $"Seed deja vue a l'etage {floor}");
        }

        [TestCaseSource(nameof(RunSeeds))]
        public void Derive_SuccessiveFloors_AreNotConsecutiveSeeds(int runSeed)
        {
            for (int floor = 1; floor < FLOORS_CHECKED; floor++)
            {
                long current = FloorSeed.Derive(runSeed, floor);
                long next = FloorSeed.Derive(runSeed, floor + 1);

                Assert.That(Math.Abs(next - current), Is.Not.EqualTo(1L), $"Etages {floor} et {floor + 1}");
            }
        }

        [Test]
        public void Derive_SameFloorOfDifferentRuns_ReturnsDifferentSeeds()
        {
            var seen = new HashSet<int>();

            for (int runSeed = 0; runSeed < FLOORS_CHECKED; runSeed++)
                Assert.That(seen.Add(FloorSeed.Derive(runSeed, 1)), Is.True,
                    $"Seed deja vue pour la run {runSeed}");
        }

        [Test]
        public void Derive_ConsecutiveRunSeeds_DoNotGiveConsecutiveFloorSeeds()
        {
            for (int runSeed = 0; runSeed < FLOORS_CHECKED; runSeed++)
            {
                long current = FloorSeed.Derive(runSeed, 1);
                long next = FloorSeed.Derive(runSeed + 1, 1);

                Assert.That(Math.Abs(next - current), Is.Not.EqualTo(1L), $"Runs {runSeed} et {runSeed + 1}");
            }
        }

        [Test]
        public void Derive_NoFloorIsSharedBetweenTwoRuns()
        {
            // Deux runs voisines ne doivent pas partager d'etage, meme decale
            // (ex. etage 2 de la run 42 == etage 1 de la run 43)
            var seen = new HashSet<int>();

            for (int runSeed = 0; runSeed < 20; runSeed++)
                for (int floor = 1; floor <= 20; floor++)
                    Assert.That(seen.Add(FloorSeed.Derive(runSeed, floor)), Is.True,
                        $"Run {runSeed}, etage {floor} : seed deja produite par une autre combinaison");
        }

        [Test]
        public void Derive_FloorSeedIsNotTheRunSeed()
        {
            foreach (int runSeed in RunSeeds)
                Assert.That(FloorSeed.Derive(runSeed, 1), Is.Not.EqualTo(runSeed), $"Run {runSeed}");
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(int.MinValue)]
        public void Derive_FloorNumberNotPositive_Throws(int floorNumber)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => FloorSeed.Derive(42, floorNumber));
        }

        [Test]
        public void Derive_ExtremeRunSeeds_DoNotThrow()
        {
            Assert.DoesNotThrow(() => FloorSeed.Derive(int.MaxValue, int.MaxValue));
            Assert.DoesNotThrow(() => FloorSeed.Derive(int.MinValue, 1));
        }
    }
}