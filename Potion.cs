using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {

  abstract class Potion: InventoryItem {

    public int EffectValue { get; set; }
    public override string Stats { get { return string.Format( "EfV {0}", EffectValue ); } }
    
    public Potion( string name, int effectVal ): base( name, 0, 0, 10, false) {
      Name = name;
      EffectValue = effectVal;
      Price = effectVal * 10;
    }

    public abstract void ApplyEffect( Player p );

  }

}
