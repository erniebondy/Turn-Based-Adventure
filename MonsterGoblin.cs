using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {

  class MonsterGoblin : Monster {
   
    private static Random rnd = new Random();
    public override string Kind { get { return "Goblin"; } }

    public MonsterGoblin() :
      base(
        "Goblin",
        rnd.Next( 5, 12 ),
        rnd.Next( 3, 6 ),
        rnd.Next( 4, 9 ),
        Properties.Resources.goblin
      ) { }
  }
}
