using FutharksAdventure.Core;
using NUnit.Framework;
using System;

namespace FutharksAdventure.Tests
{
    public class EnemyTests
    {
        // --- Construction ---

        [Test]
        public void Constructor_StoresName()
        {
            var enemy = TestFactory.CreateEnemy(name: "Draugr");

            Assert.That(enemy.Name, Is.EqualTo("Draugr"));
        }

        [Test] // le nom s'ajoute aux stats sans rien changer à ce que Creature reçoit
        public void Constructor_StoresCreatureStats()
        {
            var enemy = TestFactory.CreateEnemy(maxHealth: 12, visionRange: 4, atkDmg: 2, name: "Draugr");

            Assert.That(enemy.MaxHealth, Is.EqualTo(12));
            Assert.That(enemy.CurrentHealth, Is.EqualTo(12));
            Assert.That(enemy.VisionRange, Is.EqualTo(4));
            Assert.That(enemy.AttackDamage, Is.EqualTo(2));
            Assert.That(enemy.IsDead, Is.False);
        }

        [Test]
        public void Constructor_StoresDifficultyTier()
        {
            var enemy = TestFactory.CreateEnemy(difficultyTier: 3);

            Assert.That(enemy.DifficultyTier, Is.EqualTo(3));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_TierBelowOne_Throws(int tier)
        {
            Assert.That(() => TestFactory.CreateEnemy(difficultyTier: tier),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        // --- Score : valeur rapportée à la mort de l'ennemi ---

        [Test]
        public void Constructor_StoresScoreValue()
        {
            var enemy = TestFactory.CreateEnemy(scoreValue: 25);

            Assert.That(enemy.ScoreValue, Is.EqualTo(25));
        }

        [Test] // un ennemi qui ne rapporte rien reste valable
        public void Constructor_ScoreValueZero_IsAccepted()
        {
            Assert.That(() => TestFactory.CreateEnemy(scoreValue: 0), Throws.Nothing);
        }

        [Test]
        public void Constructor_NegativeScoreValue_Throws()
        {
            Assert.That(() => TestFactory.CreateEnemy(scoreValue: -1),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        // --- Gardes : un nom absent est une erreur de configuration ---

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        [TestCase("\t")]
        public void Constructor_InvalidName_Throws(string name)
        {
            Assert.That(() => TestFactory.CreateEnemy(name: name),
                Throws.InstanceOf<ArgumentException>());
        }

        [Test] // les gardes de Creature s'appliquent toujours
        public void Constructor_InvalidStats_StillThrows()
        {
            Assert.That(() => TestFactory.CreateEnemy(maxHealth: 0),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }
    }
}