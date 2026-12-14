using System;

namespace FutharksAdventure.Core
{
    /// <summary>
    /// A room defined by its centre and odd dimensions (interior only, walls not included).
    /// </summary>
    public readonly struct RoomData
    {
        public GridPosition Centre { get; }
        public int Width { get; }
        public int Height { get; }

        public int MinX => Centre.X - Width / 2;
        public int MaxX => Centre.X + Width / 2;
        public int MinY => Centre.Y - Height / 2;
        public int MaxY => Centre.Y + Height / 2;

        public RoomData(GridPosition centre, int width, int height)
        {
            if (width <= 0 || width % 2 == 0)
                throw new ArgumentOutOfRangeException(nameof(width), "roomWidth must be > 0 and odd");
            if (height <= 0 || height % 2 == 0)
                throw new ArgumentOutOfRangeException(nameof(height), "roomHeight must be > 0 and odd");

            Centre = centre;
            Width = width;
            Height = height;
        }

        public bool Contains(GridPosition position)
        {

            if (MinX <= position.X && position.X <= MaxX &&
                MinY <= position.Y && position.Y <= MaxY)
                return true;

            return false;
        }

        /// <summary>
        /// The middle tile of each side, even when no corridor reaches it.
        /// </summary>
        public bool IsDoor(GridPosition position)
        {
            if (position.X == Centre.X && (position.Y == MinY || position.Y == MaxY) ||
                position.Y == Centre.Y && (position.X == MinX || position.X == MaxX))
                return true;

            return false;
        }
    }
}
