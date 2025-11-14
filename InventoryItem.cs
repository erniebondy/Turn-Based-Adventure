using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {

  abstract class InventoryItem: IShopItem {

    public abstract string Stats { get; }

    public int Price { get; set; }
    public string Name { get; set; }
    public int DamageValue { get; set; }
    public int DefenseValue { get; set; }
    public bool CanEquip { get; set; }
    //public bool IsEquipped { get; set; }
    public Player.EquipmentSlot EquippedTo { get; set; }

    public InventoryItem( string name, int damageVal, int defenseVal, int priceMultiplier, bool canEqiup ) {
      Name = name;
      DamageValue = damageVal;
      DefenseValue = defenseVal;
      Price = (DamageValue + DefenseValue) * priceMultiplier;
      CanEquip = canEqiup;
      EquippedTo = Player.EquipmentSlot.None;
    }

    
  }

}
