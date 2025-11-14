using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {

  abstract class Weapon: InventoryItem {

    public override string Stats { get { return string.Format( "DMG {0}, DEF {1}", DamageValue, DefenseValue ); } }

    public Weapon( string name, int damageVal, int defenseVal ) : 
      base( name, damageVal, defenseVal, 50, true ) { }

  }

}
