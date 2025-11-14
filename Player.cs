using System;
using System.Drawing;
using System.Collections.Generic;
using System.Collections;

namespace TurnBasedAdventure {

  class Player : ICreature {

    public enum Direction {
      Left,
      Up,
      Right,
      Down
    }

    public enum PAction {
      Attack,
      Item,
      Escape
    }

    public enum EquipmentSlot {
      None = -1,
      RightHand,
      LeftHand,
      Head,
      Chest,
      Hands,
      Feet
    }

    private const int DEFAULT_DMG_VALUE = 4;
    private const int DEFAULT_DEF_VALUE = 1;

    public readonly static int ActionsCount = Enum.GetValues(typeof(PAction)).Length;

    public string Name { get { return "Player"; } }
    public Point Location { get; set; }
    public Direction FacingDirection { get; set; }
    public int Money { get; set; }
    public int Health { get; set; }
    public List<InventoryItem> Items { get; set; }
    public int DamageValue { 
      get {
        int rh = Equipment[EquipmentSlot.RightHand] == null ? -1 : Equipment[EquipmentSlot.RightHand].DamageValue;
        int lh = Equipment[EquipmentSlot.LeftHand] == null ? -1 : Equipment[EquipmentSlot.LeftHand].DamageValue;

        if( rh < 0 && lh < 0 )
          return DEFAULT_DMG_VALUE;
        else if( rh > 0 && lh > 0 )
          return (int)((rh + lh) - ((rh + lh) * 0.25));

        return Math.Max( rh, lh );
      }
    }

    public int DefenseValue {
      get {
        int def = 0;
        for( int i = (int)EquipmentSlot.Head; i <= (int)EquipmentSlot.Feet; ++i )
          def += Equipment[(EquipmentSlot)i] == null ? DEFAULT_DEF_VALUE : Equipment[(EquipmentSlot)i].DefenseValue;

        return def;
      }
    }

    public Dictionary<EquipmentSlot, InventoryItem> Equipment = new Dictionary<EquipmentSlot, InventoryItem>() {
      { EquipmentSlot.RightHand, null },
      { EquipmentSlot.LeftHand, null },
      { EquipmentSlot.Head, null },
      { EquipmentSlot.Chest, null },
      { EquipmentSlot.Hands, null },
      { EquipmentSlot.Feet, null }
    };

    public Player() {
      Location = new Point( 0, 1 );
      FacingDirection = Direction.Right;
      Items = new List<InventoryItem>();
      Money = 2000;
      Health = 100;
    }

    //public List<IInventoryItem> ItemsEquipped() {
    //  return Items.FindAll( ( i ) => { return i.IsEquipped; } );      
    //}

  }

}
