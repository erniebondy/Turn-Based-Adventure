using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {

  class Armor: InventoryItem {

    public override string Stats { get { return string.Format( "DEF {0}", DefenseValue ); } }

    public Armor( string name, int defenseVal ): base( name, 0, defenseVal, 20, true ) { }

    
  }

}
