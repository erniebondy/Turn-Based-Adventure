using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {

  class MonsterSlime: Monster {

    private static Random rnd = new Random();
    public override string Kind { get { return "Slime"; } }

    public MonsterSlime(): base( 
      "Slime",
      rnd.Next( 2, 5 ), 
      rnd.Next( 1, 3 ),
      rnd.Next( 0, 2 ),
      Properties.Resources.slime
    ) { }

  }

}
