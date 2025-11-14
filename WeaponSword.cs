using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {
  class WeaponSword: Weapon {
    private static Random rnd = new Random();

    public WeaponSword() : base( "Sword", rnd.Next(4, 10), rnd.Next(2, 4) ) { }
  }
}
