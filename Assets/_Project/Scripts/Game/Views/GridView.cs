using FutharksAdventure.Core;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// Draws the tile layer of a floor in a Tilemap, and converts grid positions into world positions.
    /// </summary>
    public class GridView : MonoBehaviour
    {
        [SerializeField] private Tilemap _tilemap;
        [SerializeField] private TileSetConfig _tileSet;

        public void Render(FloorGrid grid)
        {
            GameGuard.NotNull(grid, nameof(grid));

            // Clear the tilemap
            _tilemap.ClearAllTiles();

            // Fill the tilemap, except where the tile is Empty
            for (int x = 0; x < grid.Width; x++)
                for (int y = 0; y < grid.Height; y++)
                {
                    TileType tileType = grid.GetTileType(new GridPosition(x, y));
                    TileBase tileBase = _tileSet.GetTile(tileType);
                    if (tileBase != null)
                        _tilemap.SetTile(new Vector3Int(x, y, 0), tileBase);
                }
        }

        public Vector3 CellToWorld(GridPosition position)
        {
            return _tilemap.GetCellCenterWorld(new Vector3Int(position.X, position.Y, 0));
        }
    }
}