using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {
  class ArmorGloves: Armor {

    private static Random rnd = new Random();

    public ArmorGloves() : base( "Gloves", rnd.Next( 2, 4 ) ) { }
  }
}
