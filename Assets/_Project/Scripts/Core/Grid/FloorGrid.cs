using System;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// Tile layer of a floor: the type of each tile, plus the entry and exit positions.
    /// </summary>
    public class FloorGrid
    {
        private GridPosition? _entryPosition = null;
        private GridPosition? _exitPosition = null;
        private readonly TileType[,] _tiles;

        public int Width { get; }
        public int Height { get; }


        public FloorGrid(int width, int height)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));

            Width = width;
            Height = height;

            _tiles = new TileType[Width, Height];
        }

        /// <summary>
        /// Sets a tile to <see cref="TileType.Empty"/>, <see cref="TileType.Floor"/> or <see cref="TileType.Wall"/>.
        /// Entry and exit are set through <see cref="SetEntryAndExit(GridPosition, GridPosition)"/> only.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="pos"/> is out of the grid.</exception>
        /// <exception cref="ArgumentException"><paramref name="type"/> is Entry or Exit.</exception>
        /// <exception cref="InvalidOperationException">The tile is already the entry or the exit.</exception>
        public void SetTileType(GridPosition pos, TileType type)
        {
            if (TileType.Entry == type || TileType.Exit == type)
                throw new ArgumentException("Entry and exit cannot be set through this method, use SetEntryAndExit()", nameof(type));
            if (!IsInGrid(pos))
                throw new ArgumentOutOfRangeException(nameof(pos));
            if (TileType.Entry == GetTileType(pos) || TileType.Exit == GetTileType(pos))
                throw new InvalidOperationException("The type of the entry and exit tiles cannot be changed");


            _tiles[pos.X, pos.Y] = type;
        }

        /// <summary>
        /// Out of the grid returns <see cref="TileType.Empty"/>, like the void between rooms.
        /// </summary>
        public TileType GetTileType(GridPosition pos)
        {
            if (!IsInGrid(pos))
                return TileType.Empty;

            return _tiles[pos.X, pos.Y];
        }

        /// <summary>
        /// Places the entry and the exit, once per floor, on two different Floor tiles.
        /// </summary>
        /// <exception cref="InvalidOperationException">Entry and exit have already been placed.</exception>
        internal void SetEntryAndExit(GridPosition entryPosition, GridPosition exitPosition)
        {
            if (_entryPosition is not null && _exitPosition is not null)
                throw new InvalidOperationException("Entry and exit have already been placed on this floor");

            if (!IsInGrid(entryPosition))
                throw new ArgumentOutOfRangeException(nameof(entryPosition));
            if (!IsInGrid(exitPosition))
                throw new ArgumentOutOfRangeException(nameof(exitPosition));

            if (entryPosition == exitPosition)
                throw new ArgumentException("Entry and exit cannot be on the same tile");

            if (GetTileType(entryPosition) != TileType.Floor)
                throw new ArgumentException("Entry and exit must be placed on Floor tiles", nameof(entryPosition));
            if (GetTileType(exitPosition) != TileType.Floor)
                throw new ArgumentException("Entry and exit must be placed on Floor tiles", nameof(exitPosition));

            _tiles[entryPosition.X, entryPosition.Y] = TileType.Entry;
            _entryPosition = entryPosition;

            _tiles[exitPosition.X, exitPosition.Y] = TileType.Exit;
            _exitPosition = exitPosition;
        }

        public GridPosition GetEntryPosition()
        {
            if (_entryPosition is null)
                throw new InvalidOperationException("Entry and exit have not been placed yet");

            return (GridPosition)_entryPosition;
        }

        public GridPosition GetExitPosition()
        {
            if (_exitPosition is null)
                throw new InvalidOperationException("Entry and exit have not been placed yet");

            return (GridPosition)_exitPosition;
        }

        public bool IsInGrid(GridPosition pos)
        {
            return pos.X >= 0 && pos.X < Width && pos.Y >= 0 && pos.Y < Height;
        }

        public bool IsWalkable(GridPosition pos)
        {
            return GetTileType(pos) switch
            {
                TileType.Floor => true,
                TileType.Exit => true,
                TileType.Entry => true,
                _ => false
            };
        }
    }
}
