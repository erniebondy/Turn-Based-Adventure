using System;
using System.Drawing;
using System.Collections.Generic;

namespace TurnBasedAdventure {

  class Town {

    private List<object> _items;
    private static Random rnd = new Random();

    public Point Location { get; set; }
    public List<object> Items { get { return _items; } }

    public Town( Point location ) {
      
      Location = location;

      int itemCount = rnd.Next( 2, 5 );
      _items = new List<object>( itemCount );

      for( int i = 0; i < itemCount; ++i ) {

        object item = null;
        int itemType = rnd.Next( 3 );
        int itemKind = 0;
        
        switch( itemType ) {
          case 0:
            itemKind = rnd.Next( InventoryItemKind.KindsCount( typeof(Weapon) ) );
            switch( (InventoryItemKind.WeaponKind)itemKind ) {
              case InventoryItemKind.WeaponKind.Dagger:
                item = new WeaponDagger();
                break;
              case InventoryItemKind.WeaponKind.Axe:
                item = new WeaponAxe();
                break;
              case InventoryItemKind.WeaponKind.Hammer:
                item = new WeaponHammer();
                break;
              case InventoryItemKind.WeaponKind.Sword:
                item = new WeaponSword();
                break;
            }
            break;
          case 1:
            itemKind = rnd.Next( InventoryItemKind.KindsCount( typeof(Armor) ) );
            switch( (InventoryItemKind.ArmorKind)itemKind ) {
              case InventoryItemKind.ArmorKind.Helmet:
                item = new ArmorHelmet();
                break;
              case InventoryItemKind.ArmorKind.Gloves:
                item = new ArmorGloves();
                break;
              case InventoryItemKind.ArmorKind.BreastPlate:
                item = new ArmorBreastPlate();
                break;
              case InventoryItemKind.ArmorKind.Boots:
                item = new ArmorBoots();
                break;
            }
            break;
          case 2:
            itemKind = rnd.Next( InventoryItemKind.KindsCount( typeof(Potion) ) );
            switch( (InventoryItemKind.PotionKind)itemKind ) {
              case InventoryItemKind.PotionKind.Health:
                item = new PotionHealth();
                break;
            }
            break;
          default:
            System.Diagnostics.Debug.Assert( false );
            break;
        }

        _items.Add( item );

      }

    }

  }

}
