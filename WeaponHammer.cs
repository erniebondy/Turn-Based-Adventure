using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {

  class WeaponHammer: Weapon {

    private static Random rnd = new Random();

    public WeaponHammer() : base( "Hammer", rnd.Next(4, 8), rnd.Next(1, 3) ) { }

  }

}
