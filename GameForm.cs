using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Media;

namespace TurnBasedAdventure {
  public partial class GameForm:Form {

    public static Graphics Gfx;
    public static Graphics GfxBuffer;
    public static Bitmap GfxBitmap;

    private static bool _readKeys = false;

    public GameForm() {
      InitializeComponent();
      GfxBitmap = new Bitmap( Width, Height );
      GfxBuffer = Graphics.FromImage( GfxBitmap );
      GfxBuffer.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
      GfxBuffer.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
      Gfx = CreateGraphics();
    }

    protected override bool ProcessCmdKey( ref Message msg, Keys keyData ) {
      if( _readKeys ) {
        Program.ReadInput( keyData );
        return true;
      }
      
      return base.ProcessCmdKey( ref msg, keyData );
    }

    private void BtnNewGame_Click( object sender, EventArgs e ) {
      BtnNewGame.Enabled = false;
      _readKeys = true;
      Program.StartGame();
    }

    private void GameForm_FormClosing( object sender, FormClosingEventArgs e ) {
      Program.StopGame();
    }

    private void button1_Click( object sender, EventArgs e ) {

      string path = "C:/users/ernie/desktop/44 74.wav";
      //var stream = new System.IO.StreamReader( "C:/users/ernie/desktop/44 74.wav" );
      SoundPlayer sp = new SoundPlayer(path);

      sp.PlayLooping();


    }
  }
}
