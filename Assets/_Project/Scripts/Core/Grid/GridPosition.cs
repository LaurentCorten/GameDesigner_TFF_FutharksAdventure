using System;


namespace FutharksAdventure.Core
{
    /// <summary>
    /// Coordinates of a tile on the grid (x to the east, y to the north).
    /// Also used as an offset between two tiles.
    /// </summary>
    public readonly struct GridPosition : IEquatable<GridPosition>
    {
        public int X { get; }

        public int Y { get; }

        public GridPosition(int x, int y)
        {
            X = x;
            Y = y;
        }

        public static GridPosition operator +(GridPosition pos1, GridPosition pos2)
        {
            return new GridPosition(pos1.X + pos2.X, pos1.Y + pos2.Y);
        }

        public static GridPosition operator -(GridPosition pos1, GridPosition pos2)
        {
            return new GridPosition(pos1.X - pos2.X, pos1.Y - pos2.Y);
        }

        public static bool operator ==(GridPosition pos1, GridPosition pos2)
        {
            return pos1.Equals(pos2);
        }

        public static bool operator !=(GridPosition pos1, GridPosition pos2)
        {
            return !pos1.Equals(pos2);
        }

        public override bool Equals(object obj)
        {
            return obj is GridPosition otherGridPos && Equals(otherGridPos);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }

        public bool Equals(GridPosition otherGridPos)
        {
            return X == otherGridPos.X && Y == otherGridPos.Y;
        }
    }

    public static class GridPositionExtensions
    {
        /// <summary>
        /// Converts a one-tile offset into its <see cref="Direction"/> ((0, 0) gives <see cref="Direction.None"/>).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The offset is not a one-tile cardinal offset.</exception>
        public static Direction ToDirection(this GridPosition gridOffset)
        {
            if (gridOffset == Direction.None.ToGridOffset())
                return Direction.None;

            foreach (Direction direction in DirectionExtensions.AllCardinals)
                if (direction.ToGridOffset() == gridOffset)
                    return direction;

            throw new ArgumentOutOfRangeException(nameof(gridOffset), gridOffset, null);
        }
    }
}
