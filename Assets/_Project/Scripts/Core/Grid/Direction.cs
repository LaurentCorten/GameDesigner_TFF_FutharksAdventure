using System;
using System.Collections.Generic;
using System.Linq;

namespace FutharksAdventure.Core
{
    /// <summary>
    /// The 4 cardinal directions, plus <see cref="None"/> for staying in place.
    /// </summary>
    public enum Direction
    {
        None,
        North,
        East,
        South,
        West
    }

    public static class DirectionExtensions
    {
        /// <summary>
        /// All directions except None, built from the enum so that new directions are picked up automatically.
        /// </summary>
        public static readonly IReadOnlyList<Direction> AllCardinals =
            Array.AsReadOnly(Enum.GetValues(typeof(Direction))
                .Cast<Direction>()
                .Where(d => d != Direction.None)
                .ToArray());

        public static GridPosition ToGridOffset(this Direction direction)
        {
            return direction switch
            {
                Direction.None => new GridPosition(0, 0),
                Direction.North => new GridPosition(0, 1),
                Direction.East => new GridPosition(1, 0),
                Direction.South => new GridPosition(0, -1),
                Direction.West => new GridPosition(-1, 0),
                _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
            };
        }
    }
}
