namespace TurnBasedAdventure {
  partial class GameForm {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose( bool disposing ) {
      if( disposing && (components != null) ) {
        components.Dispose();
      }
      base.Dispose( disposing );
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
      this.BtnNewGame = new System.Windows.Forms.Button();
      this.label1 = new System.Windows.Forms.Label();
      this.button1 = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // BtnNewGame
      // 
      this.BtnNewGame.Location = new System.Drawing.Point( 700, 12 );
      this.BtnNewGame.Name = "BtnNewGame";
      this.BtnNewGame.Size = new System.Drawing.Size( 88, 36 );
      this.BtnNewGame.TabIndex = 0;
      this.BtnNewGame.Text = "New Game";
      this.BtnNewGame.UseVisualStyleBackColor = true;
      this.BtnNewGame.Click += new System.EventHandler( this.BtnNewGame_Click );
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Font = new System.Drawing.Font( "Cascadia Mono", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)) );
      this.label1.Location = new System.Drawing.Point( 590, 60 );
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size( 181, 84 );
      this.label1.TabIndex = 1;
      this.label1.Text = "IS THIS A GOD FONT?\r\nLET US FIND OUT\r\n HP 1\r\nDMG 100";
      this.label1.Visible = false;
      // 
      // button1
      // 
      this.button1.Location = new System.Drawing.Point( 699, 112 );
      this.button1.Name = "button1";
      this.button1.Size = new System.Drawing.Size( 89, 32 );
      this.button1.TabIndex = 2;
      this.button1.Text = "button1";
      this.button1.UseVisualStyleBackColor = true;
      this.button1.Click += new System.EventHandler( this.button1_Click );
      // 
      // GameForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF( 6F, 13F );
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size( 800, 600 );
      this.Controls.Add( this.button1 );
      this.Controls.Add( this.label1 );
      this.Controls.Add( this.BtnNewGame );
      this.Name = "GameForm";
      this.Text = "Turn Based Adventure!";
      this.FormClosing += new System.Windows.Forms.FormClosingEventHandler( this.GameForm_FormClosing );
      this.ResumeLayout( false );
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Button BtnNewGame;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Button button1;
  }
}

