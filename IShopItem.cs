using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TurnBasedAdventure {
  interface IShopItem {

    int Price { get; set; }
    string Name { get; set; }
    string Stats { get; }
  }
}
