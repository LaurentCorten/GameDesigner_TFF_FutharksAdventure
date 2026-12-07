using System;



namespace FutharksAdventure.Core
{
    public class FloorGrid
    {
        private GridPosition? _entryPosition = null;
        private GridPosition? _exitPosition = null;
        private readonly TileType[,] _tiles;

        public int Width { get; }
        public int Height { get; }


        public FloorGrid (int width, int height)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException (nameof(width));
            if (height <= 0) throw new ArgumentOutOfRangeException (nameof(height));

            Width = width;
            Height = height;

            _tiles = new TileType[Width, Height];
        }

        /// <summary>
        /// Attribue le type <see cref="TileType.Empty"/>, <see cref="TileType.Floor"/>
        /// ou <see cref="TileType.Wall"/> à une case de la grille.
        /// </summary>
        /// <param name="pos">Case à modifier.</param>
        /// <param name="type">
        /// Nouveau type. N'accepte pas <see cref="TileType.Entry"/> ni <see cref="TileType.Exit"/> :
        /// voir <see cref="SetEntryAndExit(GridPosition, GridPosition)"/>.
        /// </param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="pos"/> est hors de la grille.</exception>
        /// <exception cref="ArgumentException"><paramref name="type"/> vaut Entry ou Exit.</exception>
        /// <exception cref="InvalidOperationException">La case est déjà l'entrée ou la sortie.</exception>
        public void SetTileType(GridPosition pos, TileType type)
        {
            if (TileType.Entry == type || TileType.Exit == type)
                throw new ArgumentException("Entrée et sortie ne peuvent être placée via cette méthode, il faut passer SetEntryAndExit()", nameof(type));
            if (!IsInGrid(pos))
                throw new ArgumentOutOfRangeException(nameof(pos));
            if(TileType.Entry == GetTileType(pos) || TileType.Exit == GetTileType(pos))
                throw new InvalidOperationException("Il est interdit de modifier le type des cases d'entrée et de sortie");


            _tiles[pos.X, pos.Y] = type;
        }
        
        public TileType GetTileType(GridPosition pos)
        {
            if (!IsInGrid(pos))
                return TileType.Empty;

            return _tiles[pos.X, pos.Y];
        }
        
        internal void SetEntryAndExit(GridPosition entryPosition, GridPosition exitPosition)
        {
            if (_entryPosition is not null && _exitPosition is not null)
                throw new InvalidOperationException("L'entrée et la sortie ont déjà été (à priori) correctement placées sur cet étage.");

            if (!IsInGrid(entryPosition))
                throw new ArgumentOutOfRangeException(nameof(entryPosition));
            if (!IsInGrid(exitPosition))
                throw new ArgumentOutOfRangeException(nameof(exitPosition));

            if (entryPosition == exitPosition)
                throw new ArgumentException("L'entrée et la sortie ne peuvent être attribuées à la même case");

            if (GetTileType(entryPosition) != TileType.Floor)
                throw new ArgumentException("L'entrée et la sortie doivent être placées sur des cases de type Floor !", nameof(entryPosition));
            if (GetTileType(exitPosition) != TileType.Floor)
                throw new ArgumentException("L'entrée et la sortie doivent être placées sur des cases de type Floor !", nameof(exitPosition));

            _tiles[entryPosition.X, entryPosition.Y] = TileType.Entry;
            _entryPosition = entryPosition;

            _tiles[exitPosition.X, exitPosition.Y] = TileType.Exit;
            _exitPosition = exitPosition;
        }
        
        public GridPosition GetEntryPosition()
        {
            if (_entryPosition is null)
                throw new InvalidOperationException("Les entrée et sortie n'ont pas encore été placées");

            return (GridPosition)_entryPosition;
        }
        
        public GridPosition GetExitPosition()
        {
            if (_exitPosition is null)
                throw new InvalidOperationException("Les entrée et sortie n'ont pas encore été placées");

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
