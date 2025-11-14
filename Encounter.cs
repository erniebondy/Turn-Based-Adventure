using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {

  class Encounter {

    private static Random rnd = new Random();
    private static string _info;

    private List<ICreature> _creatures;
    private int _playerTargetIdx = 0;
    private int _activeCreatureIdx = 0;

    public const int SPRITE_WIDTH = 16 * 10;
    public const int SPRITE_HEIGHT = 16 * 10;

    public static string Info { get { return _info; } }

    public List<ICreature> Creatures { get { return _creatures; } }
    public ICreature ActiveCreature { get; set; }
    public Monster PlayerTarget { get; set; }

    public Encounter() {

      _info = "";

      // Create monsters
      _creatures = new List<ICreature>();

      for( int i = 0; i < rnd.Next( 1, 3 ); ++i ) {

        switch( rnd.Next( Monster.KindsCount ) ) {
          case (int)Monster.MonsterKind.Slime:
            _creatures.Add( new MonsterSlime() );
            break;
          case (int)Monster.MonsterKind.Goblin:
            _creatures.Add( new MonsterGoblin() );
            break;
          case (int)Monster.MonsterKind.Werewolf:
            _creatures.Add( new MonsterWerewolf() );
            break;
        }
      }

      // Set monsters
      SetNextPlayerTarget();
    }

    public static void InfoWrite( string info ) {
      _info += info + "\n";
    }

    public List<Monster> Monsters() {
      return _creatures.OfType<Monster>().ToList<Monster>();
    }

    public void SetNextPlayerTarget() {
      SetNextPlayerTarget( false );
    }

    public void SetNextPlayerTarget( bool reverse ) {

      var monsters = Monsters();

      if( monsters == null || monsters.Count < 1 )
        return;
      
      if( reverse )
        _playerTargetIdx = (_playerTargetIdx - 1 + monsters.Count()) % monsters.Count();
      else
        _playerTargetIdx = (_playerTargetIdx + 1) % monsters.Count();

      PlayerTarget = monsters[_playerTargetIdx];
    }

    public void SetTurnOrder() {

      for( int times = 0; times < 1000; ++times ) {
        int idx = rnd.Next( _creatures.Count );
        int idx2 = idx;

        while( idx2 == idx ) {
          idx2 = rnd.Next( _creatures.Count );
        }

        ICreature tmp = _creatures[idx];
        _creatures[idx] = _creatures[idx2];
        _creatures[idx2] = tmp;

        // Tuple deconstuction
        //(_creatures[idx], _creatures[idx2]) = (_creatures[idx2], _creatures[idx]);
      }

      ActiveCreature = _creatures[0];

    }

    public void SetNextActiveCreature() {
      _activeCreatureIdx = (_activeCreatureIdx + 1) % _creatures.Count;
      ActiveCreature = _creatures[_activeCreatureIdx];
    }
  }

}
