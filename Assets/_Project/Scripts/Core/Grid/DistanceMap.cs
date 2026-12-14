using System;
using System.Collections.Generic;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// Walking distance from every tile to a target, computed once by <see cref="Bake"/> (BFS).
    /// Walls are the only obstacles: other entities are ignored.
    /// </summary>
    public class DistanceMap
    {
        public const int UNREACHABLE = -1;

        private readonly int _mapHeight;
        private readonly int _mapWidth;
        private readonly int[,] _distances;

        internal DistanceMap(int[,] distances)
        {
            Guard.NotNull(distances, nameof(distances));

            _distances = distances;
            _mapWidth = _distances.GetLength(0);
            _mapHeight = _distances.GetLength(1);
        }

        /// <summary>
        /// Computes the distance (BFS) from every walkable tile to the target.
        /// </summary>
        /// <exception cref="ArgumentException">The target is not walkable.</exception>
        public static DistanceMap Bake(FloorGrid grid, GridPosition target)
        {
            Guard.NotNull(grid, nameof(grid));
            if (!grid.IsWalkable(target))
                throw new ArgumentException("The target must be on a walkable tile", nameof(target));

            // 1. Every tile starts "unreachable"
            int[,] distances = new int[grid.Width, grid.Height];
            for (int x = 0; x < grid.Width; x++)
                for (int y = 0; y < grid.Height; y++)
                    distances[x, y] = DistanceMap.UNREACHABLE;

            // 2. Start from the target (distance 0): first tile in the queue
            var queue = new Queue<GridPosition>();
            distances[target.X, target.Y] = 0;
            queue.Enqueue(target);

            // 3. Process the tiles in arrival order (first in, first out)
            while (queue.Count > 0)
            {
                GridPosition current = queue.Dequeue();
                int nextDistance = distances[current.X, current.Y] + 1;

                for (int i = 0; i < DirectionExtensions.AllCardinals.Count; i++)
                {
                    Direction direction = DirectionExtensions.AllCardinals[i];

                    GridPosition neighbor = current + direction.ToGridOffset();

                    // Wall, empty or out of grid: IsWalkable returns false
                    if (!grid.IsWalkable(neighbor)) continue;

                    // Already reached: necessarily through a path as short or shorter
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

        /// <summary>
        /// Value of the mover's tile (as <see cref="Direction.None"/>) followed by the value of each cardinal neighbor.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The mover or one of its neighbors is out of the map: reveals a design error.</exception>
        /// <exception cref="ArgumentException">The mover is on the target or on an unreachable tile: reveals a bug.</exception>
        public IReadOnlyList<(Direction, int)> GetDirectionsValues(GridPosition moverPosition)
        {
            if (!IsInMap(moverPosition)) throw new ArgumentOutOfRangeException(nameof(moverPosition));
            if (_distances[moverPosition.X, moverPosition.Y] <= 0) throw new ArgumentException(nameof(moverPosition));

            int current = _distances[moverPosition.X, moverPosition.Y];
            List<(Direction, int)> directionsAndValues = new(5) { (Direction.None, current) };

            foreach (Direction dir in DirectionExtensions.AllCardinals)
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
