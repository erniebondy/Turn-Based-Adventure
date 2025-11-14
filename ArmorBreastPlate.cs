using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {
  class ArmorBreastPlate: Armor {

    private static Random rnd = new Random();

    public ArmorBreastPlate() : base( "Breast Plate", rnd.Next( 8, 16 ) ) { }
  }
}
