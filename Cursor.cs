using System.Drawing;

namespace TurnBasedAdventure {

  static class Cursor {

    private static string _symbol = "►";

    public static Point Location { get; set; }
    public static int Index { get; set; }
    public static string Symbol { get { return _symbol; } }

  }

}
