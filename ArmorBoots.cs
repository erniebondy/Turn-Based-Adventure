using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {
  class ArmorBoots: Armor {

    private static Random rnd = new Random();

    public ArmorBoots() : base( "Boots", rnd.Next( 2, 6 ) ) { }
  }
}
