using System;
using FutharksAdventure.Core;
using NUnit.Framework;

namespace FutharksAdventure.Tests
{
    /// <summary>Le DTO refuse ce que l'Enemy refuserait : l'erreur de config se voit dès le mapping.</summary>
    public class EnemyDtoTests
    {
        [Test]
        public void Constructor_StoresValues()
        {
            var settings = TestFactory.CreateBrainSettings(strollForward: 40, chaseCloser: 70);

            var dto = new EnemyDto("Draugr", 2, 12, 4, 5, scoreValue, settings);

            Assert.That(dto.Name, Is.EqualTo("Draugr"));
            Assert.That(dto.DifficultyTier, Is.EqualTo(2));
            Assert.That(dto.MaxHealth, Is.EqualTo(12));
            Assert.That(dto.VisionRange, Is.EqualTo(4));
            Assert.That(dto.AttackDamage, Is.EqualTo(5));
            Assert.That(dto.EnemyBrainSettings.StrollForwardProbability, Is.EqualTo(40));
            Assert.That(dto.EnemyBrainSettings.ChaseCloserProbability, Is.EqualTo(70));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_InvalidName_Throws(string name)
        {
            Assert.That(() => TestFactory.CreateEnemyDto(name: name),
                Throws.InstanceOf<ArgumentException>());
        }

        [Test] // limites basses acceptées
        public void Constructor_LowerBounds_AreAccepted()
        {
            Assert.That(() => TestFactory.CreateEnemyDto(difficultyTier: 1, maxHealth: 1, visionRange: 1, atkDmg: 0),
                Throws.Nothing);
        }

        [TestCase(0, 10, 6, 3)]  // palier
        [TestCase(-1, 10, 6, 3)] // palier
        [TestCase(1, 0, 6, 3)]   // PV max
        [TestCase(1, 10, 0, 3)]  // vision
        [TestCase(1, 10, 6, -1)] // dégâts
        public void Constructor_OutOfRange_Throws(int tier, int maxHealth, int visionRange, int atkDmg)
        {
            Assert.That(() => TestFactory.CreateEnemyDto(difficultyTier: tier, maxHealth: maxHealth,
                    visionRange: visionRange, atkDmg: atkDmg),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }
    }
}