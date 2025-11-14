using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.IO;

namespace TurnBasedAdventure {

  /*
   * Known 'issues'
   *
   * -\_('' )_/-
   */

  static class Program {

    //[System.Runtime.InteropServices.DllImport( "user32.dll" )]
    //public static extern short GetAsyncKeyState( int vKey );

    static event Action PlayerMoved;

    const int SPRITE_WIDTH = 16;
    const int SPRITE_HEIGHT = 16;

    static World World;
    static Player Player;
    static Town[] Towns;
    static Dungeon[] Dungeons;
    static Town ActiveTown;
    static Font StringFont = new Font( "Cascadia Mono", 12 );
    static Random EncounterRNG = new Random();
    static Encounter ActiveEncounter;

    static bool Running;
    static bool InMenu;
    static bool InEncounter;
    static bool InInventory;

    [STAThread]
    static void Main() {

      World = new World();
      Player = new Player();
      TownsSpawn();
      DungeonsSpawn();

      // Assign events
      PlayerMoved = PlayerMovedEventHandler;

      // DEBUG
      //Player.Location = Towns[0].Location;

      Running = true;
      InMenu = false;
      InEncounter = false;
      Cursor.Index = 0;

      Application.EnableVisualStyles();
      Application.SetCompatibleTextRenderingDefault( false );
      Application.Run( new GameForm() );

    }

    public static void StartGame() {

      const int TargetFrameRate = 60;
      var targetFrameTime = TimeSpan.FromSeconds( 1.0 / TargetFrameRate );
      var sw = System.Diagnostics.Stopwatch.StartNew();
      var nextTick = sw.Elapsed;
      var lastSecond = sw.Elapsed;
      int frameCount = 0;
      int fps = 0;

      // Game loop
      while( Running ) {
        Application.DoEvents();

        // Yield if too quick
        var now = sw.Elapsed;

        if( now < nextTick ) {
          var remaining = nextTick - now;
          if( remaining.TotalMilliseconds > 1 )
            System.Threading.Thread.Sleep( (int)remaining.TotalMilliseconds - 1 );
          continue;
        }

        // Draw
        GameForm.GfxBuffer.Clear( Color.Bisque );

        PlayerStatsDraw();
        WorldDraw();

        foreach( Town t in Towns )
          TownDraw( t );

        foreach( Dungeon d in Dungeons )
          DungeonDraw( d );

        PlayerDraw();

        if( InEncounter ) {
          EncounterPlay();
          EncounterDraw();
        }

        if( InMenu )
          TownMenuDraw();

        if( InInventory )
          InventoryDraw();

        // Draw buffer to screen
        GameForm.Gfx.DrawImageUnscaled( GameForm.GfxBitmap, 0, 0 );

        // Calculate framerate
        ++frameCount;
        if( now - lastSecond >= TimeSpan.FromSeconds( 1 ) ) {
          lastSecond = now;
          fps = frameCount;
          frameCount = 0;
        }

        nextTick += targetFrameTime;

      }

    }

    static void EncounterDraw() {

      // Draw background
      GameForm.GfxBuffer.Clear( Color.DarkSlateGray );
      int padding = 10;

      // Draw monster
      Point monsterOrigin = new Point( padding, padding );
      Rectangle dst = new Rectangle(monsterOrigin.X, monsterOrigin.Y, Encounter.SPRITE_WIDTH, Encounter.SPRITE_HEIGHT );

      var monsters = ActiveEncounter.Monsters();
      foreach( Monster m in monsters ) {
        GameForm.GfxBuffer.DrawImage( m.Sprite, dst, 0, 0, SPRITE_WIDTH, SPRITE_HEIGHT, GraphicsUnit.Pixel );

        if( m == ActiveEncounter.PlayerTarget )
          GameForm.GfxBuffer.DrawImage( Properties.Resources.cursor, dst, 0, 0, SPRITE_WIDTH, SPRITE_HEIGHT, GraphicsUnit.Pixel );

        GameForm.GfxBuffer.DrawString( "HP " + m.Health + "\nDMG " + m.DamageValue + " DEF " + m.DefenseValue,
          StringFont, Brushes.White, dst.X, dst.Bottom + padding);

        dst.X += Encounter.SPRITE_WIDTH;
      }

      // Draw player
      dst.X += Encounter.SPRITE_WIDTH;
      
      Image playerSprite = Properties.Resources.player;
      playerSprite.RotateFlip( RotateFlipType.RotateNoneFlipX );

      GameForm.GfxBuffer.DrawImage( playerSprite, dst );
      GameForm.GfxBuffer.DrawString( "HP " + Player.Health + "\nDMG " + Player.DamageValue + " DEF " + Player.DefenseValue, 
        StringFont, Brushes.White, dst.X, monsterOrigin.Y + Encounter.SPRITE_HEIGHT );
      
      // Draw menu
      int txtLine = 0;
      Point menuOrigin = new Point( padding, monsterOrigin.Y + Encounter.SPRITE_HEIGHT + padding * 4 );

      GameForm.GfxBuffer.DrawString( "--------------------------", StringFont, Brushes.White, 0, menuOrigin.Y + (StringFont.Height * txtLine++) );
      GameForm.GfxBuffer.DrawString( Cursor.Symbol, StringFont, Brushes.White, 0, menuOrigin.Y + (StringFont.Height * txtLine) + Cursor.Index * StringFont.Height );

      string[] PActions = Enum.GetNames( typeof( Player.PAction ) );
      for( int i = 0; i < PActions.Length; ++i )
        GameForm.GfxBuffer.DrawString( "  " + PActions[i], StringFont, Brushes.White, 0, menuOrigin.Y + StringFont.Height * txtLine++ );

      // Draw output
      GameForm.GfxBuffer.DrawString( "--------------------------", StringFont, Brushes.White, 0, menuOrigin.Y + StringFont.Height * txtLine++ );
      GameForm.GfxBuffer.DrawString( ActiveEncounter.ActiveCreature.Name + "'s turn", StringFont, Brushes.White, 0, menuOrigin.Y + StringFont.Height * txtLine++ );
      GameForm.GfxBuffer.DrawString( Encounter.Info, StringFont, Brushes.White, 0, menuOrigin.Y + StringFont.Height * txtLine++ );

      
    }

    static void EncounterPlay() {

      var monsters = ActiveEncounter.Monsters();
      if( monsters == null || monsters.Count < 1 ) {
        InEncounter = false;
        return;
      }
      
      // Exit if player's turn
      if( ActiveEncounter.ActiveCreature is Player ) {
        return;
      }

      // Monster turn

      // Attack player
      Monster m = (Monster)ActiveEncounter.ActiveCreature;
      int dmg = Math.Max( m.DamageValue - Player.DefenseValue, 0 );

      //Console.WriteLine( "{0} ATTACKS!", m.Name);
      //Console.WriteLine( "{0} DEALS {1} DMG!", m.Name, dmg );
      Encounter.InfoWrite( m.Name + " deals " + dmg + " damage!" );
      Player.Health -= dmg;

      ActiveEncounter.SetNextActiveCreature();

    }

    static void TownsSpawn() {

      int townCount = EncounterRNG.Next( 3, 10 );
      Towns = new Town[townCount];

      for( int i = 0; i < Towns.Length; ++i ) {

        Tile tl;
        int x;
        int y;

        do {
          x = EncounterRNG.Next( World.ColumnsCount );
          y = EncounterRNG.Next( World.RowsCount );
          tl = World.Tiles[y, x];
        } while( tl.Item != null );

        Towns[i] = new Town( new Point( x, y ) );
        tl.Item = Towns[i];

      }
    }

    static void DungeonsSpawn() {

      int dungeonCount = EncounterRNG.Next( 3, 10 );
      Dungeons = new Dungeon[dungeonCount];

      for( int i = 0; i < Dungeons.Length; ++i ) {

        Tile tl;
        int x;
        int y;

        do {
          x = EncounterRNG.Next( World.ColumnsCount );
          y = EncounterRNG.Next( World.RowsCount );
          tl = World.Tiles[y, x];
        } while( tl.Item != null );

        Dungeons[i] = new Dungeon( new Point( x, y ) );
        tl.Item = Dungeons[i];

      }
    }

    static void TownDraw( Town t ) {

      Rectangle dst = new Rectangle( TilePointToPixelPoint( t.Location ), new Size( Tile.Width, Tile.Height ) );

      GameForm.GfxBuffer.DrawImage(
        Properties.Resources.town_1,
        dst,
        0, 0, 16, 16, GraphicsUnit.Pixel
      );
    }

    static void DungeonDraw( Dungeon d ) {

      Rectangle dst = new Rectangle( TilePointToPixelPoint( d.Location ), new Size( Tile.Width, Tile.Height ) );

      GameForm.GfxBuffer.DrawImage(
        Properties.Resources.dungeon_1,
        dst,
        0, 0, 16, 16, GraphicsUnit.Pixel
      );
    }

    static void TownMenuDraw() {

      //GameForm.GfxBuffer.Clear( Color.Black );

      int vPadding = 18;

      // Set menu dimensions & location
      int width = 300;
      int height = vPadding + (ActiveTown.Items.Count * vPadding);
      Point menuOrigin = new Point( World.Origin.X + (World.Width / 2) - (width / 2), World.Origin.Y + 20 );

      // Create cursor
      Cursor.Location = new Point( menuOrigin.X + 4, menuOrigin.Y + vPadding / 2 + vPadding * Cursor.Index );

      // Draw background
      GameForm.GfxBuffer.FillRectangle( Brushes.LightGray, menuOrigin.X, menuOrigin.Y, width, height );

      // Draw items
      Point itemLocation = new Point();
      itemLocation.X = Cursor.Location.X + 16;

      if( ActiveTown.Items.Count == 0 ) {
        GameForm.GfxBuffer.DrawString( "Sorry, come back later!", StringFont, Brushes.Black, menuOrigin );
      }

      for( int i = 0; i < ActiveTown.Items.Count; ++i ) {
        GameForm.GfxBuffer.DrawString( Cursor.Symbol, StringFont, Brushes.Black, Cursor.Location );

        itemLocation.Y = menuOrigin.Y + vPadding / 2 + vPadding * i;

        IShopItem si = (IShopItem)ActiveTown.Items[i];
        GameForm.GfxBuffer.DrawString( si.Name + " $" + si.Price + " - " + si.Stats, StringFont, Brushes.Black, itemLocation );
      }

    }

    static void MenuBuyItem() {

      // Get item cost
      IShopItem item = ((IShopItem)ActiveTown.Items[Cursor.Index]);
      int itemPrice = item.Price;

      // NOT! Enough cash...
      if( itemPrice > Player.Money )
        return;

      Player.Money -= itemPrice;
      Player.Items.Add( (InventoryItem)item );
      ActiveTown.Items.Remove( item );

      if( Cursor.Index > 0 )
        --Cursor.Index;
    }

    public static void StopGame() {
      Running = false;
    }

    static void WorldDraw() {

      for( int y = 0; y < World.RowsCount; ++y ) {
        for( int x = 0; x < World.ColumnsCount; ++x ) {

          var tw = Tile.Width;
          var th = Tile.Height;

          GameForm.GfxBuffer.FillRectangle(
            Brushes.ForestGreen,
            World.Origin.X + (x * tw),
            World.Origin.Y + (y * th),
            tw,
            th
          );

          //GameForm.GfxBuffer.DrawRectangle(
          //  Pens.Black,
          //  World.Origin.X + (x * tw),
          //  World.Origin.Y + (y * th), 
          //  tw, 
          //  th
          //);
        }
      }

    }

    static void InventoryDraw() {

      int width = 600;
      int height = (Player.Items.Count * StringFont.Height);
      int yOffset = World.Origin.Y + World.Height / 2 - height / 2;
      int xOffset = World.Origin.X + (World.Width / 2) - (width / 2);

      GameForm.GfxBuffer.FillRectangle( Brushes.Black, xOffset, yOffset, width, height );

      GameForm.GfxBuffer.DrawString( Cursor.Symbol, StringFont, Brushes.White, xOffset, yOffset + (Cursor.Index * StringFont.Height) );
      for( int i = 0; i < Player.Items.Count; ++i ) {
        InventoryItem item = Player.Items[i];
        string itemDesc = item.Name;

        if( item.EquippedTo != Player.EquipmentSlot.None )
          itemDesc += " [" + Enum.GetName(typeof(Player.EquipmentSlot), item.EquippedTo) + "]";

        itemDesc += " " + item.Stats;
        GameForm.GfxBuffer.DrawString( " " + itemDesc, StringFont, Brushes.White, xOffset, yOffset + (StringFont.Height * i) );
      }

    }

    static void PlayerDraw() {
      Rectangle dst = new Rectangle(
        World.Origin.X + (Player.Location.X * Tile.Width),
        World.Origin.Y + (Player.Location.Y * Tile.Height),
        Tile.Width, Tile.Height
      );

      Image img = Properties.Resources.player;
      if( Player.FacingDirection == Player.Direction.Left )
        img.RotateFlip( RotateFlipType.RotateNoneFlipX );
      GameForm.GfxBuffer.DrawImage( img, dst, 0, 0, 16, 16, GraphicsUnit.Pixel );
    }

    static void PlayerStatsDraw() {
      GameForm.GfxBuffer.DrawString( "$" + Player.Money + " HP" + Player.Health + " DMG" + Player.DamageValue + " DEF" + Player.DefenseValue, 
        StringFont, Brushes.Black, 2, 2 );
    }

    static void PlayerMove( Keys keycode ) {

      Point newLocation = Player.Location;

      switch( keycode ) {
        case Keys.Left:
          Player.FacingDirection = Player.Direction.Left;
          newLocation.Offset( -1, 0 );
          break;
        case Keys.Up:
          //Player.FacingDirection = Player.Direction.Up;
          newLocation.Offset( 0, -1 );
          break;
        case Keys.Right:
          Player.FacingDirection = Player.Direction.Right;
          newLocation.Offset( 1, 0 );
          break;
        case Keys.Down:
          //Player.FacingDirection = Player.Direction.Down;
          newLocation.Offset( 0, 1 );
          break;
      }

      // Check bounds
      if( newLocation.X < 0 || newLocation.X > World.ColumnsCount - 1 )
        return;

      if( newLocation.Y < 0 || newLocation.Y > World.RowsCount - 1 )
        return;

      // Move
      Player.Location = newLocation;
      PlayerMoved.Invoke();

    }

    static void PlayerMovedEventHandler() {

      // Check player location
      if( World.Tiles[Player.Location.Y, Player.Location.X].Item is Town ) {
        ActiveTown = ((Town)World.Tiles[Player.Location.Y, Player.Location.X].Item);
        InMenu = true;
        Cursor.Index = 0;
      }

      // Check random encounter
      if( World.Tiles[Player.Location.Y, Player.Location.X].Item == null ) {

        if( EncounterRNG.Next( 10 ) == 1 ) {
          //return;
          InEncounter = true;
          Cursor.Index = 0;
          ActiveEncounter = new Encounter();
          ActiveEncounter.Creatures.Add( Player );
          ActiveEncounter.SetTurnOrder();
          // DEBUG
          //ActiveEncounter.ActiveCreature = Player;
        }
      }
    }

    /* WOULD BE NICE TO 'GENERALIZE THIS */
    //static void CursorMove( Keys keycode ) {

    //  switch( keycode ) {
    //    case Keys.Up:
    //      if( Cursor.Index == 0 )
    //        Cursor.Index = ActiveTown.Items.Count -1;
    //      else
    //        Cursor.Index--;
    //      break;
    //    case Keys.Down:
    //      if( Cursor.Index == ActiveTown.Items.Count - 1 )
    //        Cursor.Index = 0;
    //      else
    //        Cursor.Index++;
    //      break;
    //  }
    //}

    static void PlayerAction() {

      switch( (Player.PAction)Cursor.Index ) {
       
        case Player.PAction.Attack:
          //Console.WriteLine( "Player ATTACKS!" );
          int damage = DamageCalculate();
          ActiveEncounter.PlayerTarget.Health -= damage;
          //Console.WriteLine( "PLAYER DEALT {0} DMG", damage );
          Encounter.InfoWrite( "Player deals " + damage + " to " + ActiveEncounter.PlayerTarget.Name );

          if( ActiveEncounter.PlayerTarget.Health <= 0 ) {
            Console.WriteLine( "PLAYER GAINS ${0}", ActiveEncounter.PlayerTarget.Money );
            Player.Money += ActiveEncounter.PlayerTarget.Money;
            ActiveEncounter.Creatures.Remove( ActiveEncounter.PlayerTarget );
            ActiveEncounter.SetNextPlayerTarget();
          }
          break;
        
        case Player.PAction.Item:
          Console.WriteLine( "Player USES ITEM!" );
          break;
        
        case Player.PAction.Escape:
          if( EncounterRNG.Next( 1, 8 ) <= 3 ) {
            InEncounter = false; // Good luck!
          }
          break;
      }

    }

    static int DamageCalculate() {
      // Reduce damage to produce a 'range'
      int reduction = 0; //((Player.DamageValue * 100) * EncounterRNG.Next(0, 25)) / 100;
      return Math.Max( 0 , Player.DamageValue - (reduction + ActiveEncounter.PlayerTarget.DefenseValue) );
    }

    public static void ReadInput( Keys keycode ) {

      if( InMenu ) {

        switch( keycode ) {
          case Keys.Escape:
            InMenu = false;
            Cursor.Index = 0;
            break;
          case Keys.Enter:
            if( ActiveTown.Items.Count > 0 )
              MenuBuyItem();
            break;
          case Keys.Up:
            Cursor.Index = (Cursor.Index - 1 + ActiveTown.Items.Count) % ActiveTown.Items.Count;
            break;
          case Keys.Down:
            Cursor.Index = (Cursor.Index + 1) % ActiveTown.Items.Count;
            break;
        }

        return;

      }

      if( InEncounter && ActiveEncounter.ActiveCreature is Player ) {

        switch( keycode ) {
          case Keys.I:
            if( Player.Items.Count < 1 )
              break;
            InInventory = true;
            Cursor.Index = 0;
            break;
          case Keys.Up:
            Cursor.Index = (Cursor.Index - 1 + Player.ActionsCount) % Player.ActionsCount;
            break;
          case Keys.Down:
            Cursor.Index = (Cursor.Index + 1) % Player.ActionsCount;
            break;
          case Keys.Left:
            ActiveEncounter.SetNextPlayerTarget( true );
            break;
          case Keys.Right:
            ActiveEncounter.SetNextPlayerTarget();
            break;
          case Keys.Enter:
            PlayerAction();
            ActiveEncounter.SetNextActiveCreature();
            break;
        }

        return;
      }

      if( InInventory ) {
        switch( keycode ) {
          case Keys.I:
          case Keys.Escape:
            InInventory = false;
            break;
          case Keys.Up:
            Cursor.Index = (Cursor.Index - 1 + Player.Items.Count) % Player.Items.Count;
            break;
          case Keys.Down:
            Cursor.Index = (Cursor.Index + 1) % Player.Items.Count;
            break;
          case Keys.Enter:
            if( Player.Items[Cursor.Index].CanEquip )
              PlayerEquipItem();
            else
              PlayerUseItem();
            break;
        }
        return;
      }

      // In world
      switch( keycode ) {
        case Keys.I:
          if( Player.Items.Count < 1 )
            break;
          InInventory = true;
          Cursor.Index = 0;
          break;
        case Keys.Left:
        case Keys.Up:
        case Keys.Right:
        case Keys.Down:
          PlayerMove( keycode );
          break;
      }

    }

    static void PlayerUseItem() {

      InventoryItem item = Player.Items[Cursor.Index];

      if( item is Potion ) {
        ((Potion)item).ApplyEffect( Player );
      }

      Player.Items.Remove( item );
      Cursor.Index = 0;

    }

    static void PlayerEquipItem() {

      InventoryItem item = Player.Items[Cursor.Index];

      if( item.EquippedTo != Player.EquipmentSlot.None ) {
        Player.Equipment[item.EquippedTo] = null;
        item.EquippedTo = Player.EquipmentSlot.None;
        return;
      }

      if( item is Weapon ) {
        if( Player.Equipment[Player.EquipmentSlot.RightHand] == null ) {
          Player.Equipment[Player.EquipmentSlot.RightHand] = item;
          item.EquippedTo = Player.EquipmentSlot.RightHand;
        } else if( Player.Equipment[Player.EquipmentSlot.LeftHand] == null ) {
          Player.Equipment[Player.EquipmentSlot.LeftHand] = item;
          item.EquippedTo = Player.EquipmentSlot.LeftHand;
        } else {
          Player.Equipment[Player.EquipmentSlot.LeftHand].EquippedTo = Player.EquipmentSlot.None;

          Player.Equipment[Player.EquipmentSlot.LeftHand] = Player.Equipment[Player.EquipmentSlot.RightHand];
          Player.Equipment[Player.EquipmentSlot.LeftHand].EquippedTo = Player.EquipmentSlot.LeftHand;

          Player.Equipment[Player.EquipmentSlot.RightHand] = item;
          item.EquippedTo = Player.EquipmentSlot.RightHand;
        }
      } else if( item is Armor ) {
        if( item is ArmorBoots )
          PlayerEquipArmor( Player.EquipmentSlot.Feet, item );
        else if( item is ArmorBreastPlate )
          PlayerEquipArmor( Player.EquipmentSlot.Chest, item );
        else if( item is ArmorGloves )
          PlayerEquipArmor( Player.EquipmentSlot.Hands, item );
        else if( item is ArmorHelmet )
          PlayerEquipArmor( Player.EquipmentSlot.Head, item );
      }

      //item.IsEquipped = true;

    }

    static void PlayerEquipArmor( Player.EquipmentSlot slot, InventoryItem item ) {
      if( Player.Equipment[slot] != null )
        Player.Equipment[slot].EquippedTo = Player.EquipmentSlot.None;
      item.EquippedTo = slot;
      Player.Equipment[slot] = item;
    }

    static Point TilePointToPixelPoint( Point tp ) {
      return new Point( World.Origin.X + tp.X * Tile.Width, World.Origin.Y + tp.Y * Tile.Height );
    }

  }
}
