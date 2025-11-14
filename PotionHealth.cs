using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {
  class PotionHealth : Potion {

    private static Random rnd = new Random();

    public PotionHealth() : base( "Health", rnd.Next( 5, 20 ) ) { }

    public override void ApplyEffect( Player p ) {
      p.Health += base.EffectValue;
    }

  }
}
