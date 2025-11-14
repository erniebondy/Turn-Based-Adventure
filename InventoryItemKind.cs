using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {
  static class InventoryItemKind {

    public enum WeaponKind {
      Dagger,
      Axe,
      Hammer,
      Sword
    }

    public enum ArmorKind {
      Gloves,
      Boots,
      BreastPlate,
      Helmet
    }

    public enum PotionKind {
      Health
    }

    private static Dictionary<Type, Type> _itemKinds = new Dictionary<Type, Type> { 
      { typeof( Weapon ), typeof( WeaponKind ) },
      { typeof( Armor ), typeof( ArmorKind ) },
      { typeof( Potion ), typeof( PotionKind ) }
    };

    public static int KindsCount( Type itemClass ) {
      return Enum.GetValues(_itemKinds[itemClass]).Length;
    }

    //public InventoryCategory( Type itemKind ) {
    //  ItemKind = itemKind;
    //}

  }
}
