using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {
  class World {

    private Tile[,] _tiles;
    private System.Drawing.Point _origin;

    public System.Drawing.Point Origin { get { return _origin; } }
    public int ColumnsCount { get; set; }
    public int RowsCount { get; set; }
    public int Width { get { return ColumnsCount * Tile.Width; } }
    public int Height { get { return RowsCount * Tile.Height; } }
    public Tile[,] Tiles { get { return _tiles; } }

    public World() {
      ColumnsCount = 20;
      RowsCount = 16;

      _origin = new System.Drawing.Point( 20, 60 );
      _tiles = new Tile[RowsCount, ColumnsCount];

      for( int y = 0; y < RowsCount; ++y ) {
        for( int x = 0; x < ColumnsCount; ++x ) {
          _tiles[y, x] = new Tile();
        }
      }

    }

  }
}
