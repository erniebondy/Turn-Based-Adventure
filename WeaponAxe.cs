using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {
  class WeaponAxe: Weapon {

    private static Random rnd = new Random();

    public WeaponAxe() : base( "Axe", rnd.Next(3, 9), rnd.Next(2, 5)) { }
  }
}
