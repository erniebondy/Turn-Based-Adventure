using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {

  class MonsterWerewolf : Monster {

    private static Random rnd = new Random();
    public override string Kind { get { return "Werewolf"; } }

    public MonsterWerewolf() :
      base(
        "Werewolf",
        rnd.Next( 8, 20 ),
        rnd.Next( 5, 12 ),
        rnd.Next( 5, 12 ),
        Properties.Resources.wereworlf
      ) { }
  }
}
