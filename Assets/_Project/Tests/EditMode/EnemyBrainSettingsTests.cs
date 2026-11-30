using System;
using FutharksAdventure.Core;
using NUnit.Framework;

namespace FutharksAdventure.Tests
{
    public class EnemyBrainSettingsTests
    {
        // index : ordre des parametres du constructeur
        // 0 StrollForward, 1 StrollLeftRight, 2 StrollBackward, 3 StrollStay,
        // 4 ChaseCloser, 5 ChaseStay, 6 ChaseFurther
        private static EnemyBrainSettings CreateWith(int index, int value)
        {
            var v = new int[7];
            v[index] = value;
            return TestFactory.CreateBrainSettings(v[0], v[1], v[2], v[3], v[4], v[5], v[6]);
        }

        [Test]
        public void Constructor_OutOfRange_Throws([Range(0, 6)] int index, [Values(-1, 101)] int value)
        {
            Assert.That(() => CreateWith(index, value), Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test]
        public void Constructor_Bounds_AreAccepted([Range(0, 6)] int index, [Values(0, 100)] int value)
        {
            Assert.That(() => CreateWith(index, value), Throws.Nothing);
        }

        [Test]
        public void Constructor_StoresEachValueInItsProperty()
        {
            var settings = TestFactory.CreateBrainSettings(1, 2, 3, 4, 5, 6, 7);

            Assert.That(settings.StrollForwardProbability, Is.EqualTo(1));
            Assert.That(settings.StrollSideIndividualProbability, Is.EqualTo(2));
            Assert.That(settings.StrollBackwardProbability, Is.EqualTo(3));
            Assert.That(settings.StrollStayProbability, Is.EqualTo(4));
            Assert.That(settings.ChaseCloserProbability, Is.EqualTo(5));
            Assert.That(settings.ChaseStayProbability, Is.EqualTo(6));
            Assert.That(settings.ChaseFurtherProbability, Is.EqualTo(7));
        }

        [Test] // les totaux n'ont pas besoin de faire 100
        public void Constructor_TotalsNotEqualTo100_AreAccepted()
        {
            Assert.That(() => TestFactory.CreateBrainSettings(100, 100, 100, 100, 100, 100, 100),
                Throws.Nothing);
        }
    }
}