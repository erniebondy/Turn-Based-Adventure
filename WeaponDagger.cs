using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {
  class WeaponDagger: Weapon {

    private static Random rnd = new Random();

    public WeaponDagger() : base( "Dagger", rnd.Next(2, 6), rnd.Next(1, 2)) { }

  }
}
