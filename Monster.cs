using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace TurnBasedAdventure {

  abstract class Monster: ICreature {

    public enum MonsterKind {
      Slime,
      Goblin,
      Werewolf
    }

    static public int KindsCount { get { return Enum.GetValues(typeof(MonsterKind)).Length; } }

    public int Health { get; set; }
    public int DamageValue { get; set; }
    public int DefenseValue { get; set; }
    public string Name { get; set; }
    public int Money;
    public abstract string Kind { get; }
    public Image Sprite;


    //public Monster() { }
    public Monster(string name, int hp, int dmg, int def, Image sprite ) {
      Name = name;
      Health = hp;
      DamageValue = dmg;
      DefenseValue = def;
      Money = hp + dmg + def;
      Sprite = sprite;
    }
  }

}
