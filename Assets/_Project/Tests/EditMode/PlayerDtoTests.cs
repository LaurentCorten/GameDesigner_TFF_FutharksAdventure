using System;
using FutharksAdventure.Core;
using NUnit.Framework;

namespace FutharksAdventure.Tests
{
    /// <summary>Le DTO refuse ce que le Player refuserait : l'erreur de config se voit dès le mapping.</summary>
    public class PlayerDtoTests
    {
        [Test]
        public void Constructor_StoresValues()
        {
            var dto = new PlayerDto(17, 150, 3, 6, 4);

            Assert.That(dto.MaxHealth, Is.EqualTo(17));
            Assert.That(dto.Food, Is.EqualTo(150));
            Assert.That(dto.Hatchets, Is.EqualTo(3));
            Assert.That(dto.VisionRange, Is.EqualTo(6));
            Assert.That(dto.AttackDamage, Is.EqualTo(4));
        }

        [Test] // limites basses acceptées
        public void Constructor_LowerBounds_AreAccepted()
        {
            Assert.That(() => new PlayerDto(1, 0, 0, 1, 0), Throws.Nothing);
        }

        [TestCase(0, 150, 3, 6, 4)]  // PV max
        [TestCase(17, -1, 3, 6, 4)]  // nourriture
        [TestCase(17, 150, -1, 6, 4)] // hachettes
        [TestCase(17, 150, 3, 0, 4)] // vision
        [TestCase(17, 150, 3, 6, -1)] // dégâts
        public void Constructor_OutOfRange_Throws(int maxHealth, int food, int hatchets, int visionRange, int atkDmg)
        {
            Assert.That(() => new PlayerDto(maxHealth, food, hatchets, visionRange, atkDmg),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }
    }
}