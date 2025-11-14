using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {
  class ArmorHelmet: Armor {

    private static Random rnd = new Random();

    public ArmorHelmet() : base( "Helmet", rnd.Next( 2, 8 ) ) { }

  }
}
