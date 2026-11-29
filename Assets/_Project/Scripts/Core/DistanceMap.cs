using System;
using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    public class DistanceMap
    {
        public const int UNREACHABLE = -1;
        private readonly int[,] _distances;
        private readonly int _mapHeight;
        private readonly int _mapWidth;

        internal DistanceMap(int[,] distances)
        {
            if (distances is null) throw new ArgumentNullException(nameof(distances));

            _distances = distances;
            _mapWidth = _distances.GetLength(0);
            _mapHeight = _distances.GetLength(1);
        }

        /// <summary>
        /// Calcule la distance (en pas) de chaque case praticable jusqu'à la cible.
        /// Complexité : chaque case est visitée une seule fois (O(largeur x hauteur)).
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException">Si la cible n'est pas praticable.</exception>
        public static DistanceMap Bake(FloorGrid grid, GridPosition target)
        {
            if (grid is null) throw new ArgumentNullException(nameof(grid));
            if (!grid.IsWalkable(target))
                throw new ArgumentException("La cible doit être sur une case praticable", nameof(target));

            // 1. Toutes les cases commencent "non atteintes"
            int[,] distances = new int[grid.Width, grid.Height];
            for (int x = 0; x < grid.Width; x++)
                for (int y = 0; y < grid.Height; y++)
                    distances[x, y] = DistanceMap.UNREACHABLE;

            // 2. On part de la cible (distance 0) : c'est la premiere case de la file
            var queue = new Queue<GridPosition>();
            distances[target.X, target.Y] = 0;
            queue.Enqueue(target);

            // 3. On sort les cases dans l'ordre d'arrivee (premier entre, premier sorti) :
            while (queue.Count > 0)
            {
                GridPosition current = queue.Dequeue();
                int nextDistance = distances[current.X, current.Y] + 1;

                for (int i = 0; i < DirectionExtensions.AllCardinals.Count; i++)
                {
                    Direction direction = DirectionExtensions.AllCardinals[i];

                    GridPosition neighbor = current + direction.ToGridOffset();

                    // Mur, vide ou hors grille : IsWalkable renvoie false
                    if (!grid.IsWalkable(neighbor)) continue;

                    // Deja atteinte : on l'a forcement atteinte par un chemin aussi court ou plus court
                    if (distances[neighbor.X, neighbor.Y] != DistanceMap.UNREACHABLE) continue;

                    distances[neighbor.X, neighbor.Y] = nextDistance;
                    queue.Enqueue(neighbor);
                }
            }

            return new DistanceMap(distances);
        }

        public int GetTileValue(GridPosition fromPosition)
        {
            if (!IsInMap(fromPosition)) throw new ArgumentOutOfRangeException(nameof(fromPosition));
            
            return _distances[fromPosition.X, fromPosition.Y];
        }

        public IReadOnlyList<(Direction, int)> GetDirectionsValues(GridPosition moverPosition)
        {
            if (!IsInMap(moverPosition)) throw new ArgumentOutOfRangeException(nameof(moverPosition));
            if (_distances[moverPosition.X, moverPosition.Y] <= 0) throw new ArgumentException(nameof(moverPosition));

            int current = _distances[moverPosition.X, moverPosition.Y];
            List<(Direction, int)> directionsAndValues= new(5) {(Direction.None, current)};

            foreach(Direction dir in DirectionExtensions.AllCardinals)
            {
                int neighborDistance = GetTileValue(moverPosition + dir.ToGridOffset());

                directionsAndValues.Add((dir, neighborDistance));
            }

            return directionsAndValues;
        }

        private bool IsInMap(GridPosition position)
        {
            return !(position.X < 0 || position.Y < 0 || position.X >= _mapWidth || position.Y >= _mapHeight);
        }
    }
}
