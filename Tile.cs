using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {

  class Tile {
    
    private const int DEFAULT_WIDTH = 16*2;
    private const int DEFAULT_HEIGHT = 16*2;

    public static int Width { get; set; }
    public static int Height { get; set; }
    public object Item { get; set; }
    
    public Tile() {
      Width = DEFAULT_WIDTH;
      Height = DEFAULT_HEIGHT;
      Item = null;
    }

  }

}
