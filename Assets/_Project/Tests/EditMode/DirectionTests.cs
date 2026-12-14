using FutharksAdventure.Core;
using NUnit.Framework;
using System;

namespace FutharksAdventure.Tests
{
    public class DirectionTests
    {
        [TestCase(Direction.North, 0, 1)]
        [TestCase(Direction.East, 1, 0)]
        [TestCase(Direction.South, 0, -1)]
        [TestCase(Direction.West, -1, 0)]
        [TestCase(Direction.None, 0, 0)]
        public void ToGridOffset_ReturnsOffset(Direction direction, int x, int y)
        {
            Assert.That(direction.ToGridOffset(), Is.EqualTo(new GridPosition(x, y)));
        }

        [Test]
        public void ToGridOffset_UndefinedValue_Throws()
        {
            Assert.That(() => ((Direction)99).ToGridOffset(),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test] // None = 0 : la valeur par defaut d'une Direction est "aucune direction"
        public void Default_IsNone()
        {
            Assert.That(default(Direction), Is.EqualTo(Direction.None));
        }

        [Test]
        public void AllCardinals_ContainsTheFourCardinalsInOrder()
        {
            Assert.That(DirectionExtensions.AllCardinals,
                Is.EqualTo(new[] { Direction.North, Direction.East, Direction.South, Direction.West }));
        }

        [Test]
        public void AllCardinals_DoesNotContainNone()
        {
            Assert.That(DirectionExtensions.AllCardinals, Has.No.Member(Direction.None));
        }
    }
}