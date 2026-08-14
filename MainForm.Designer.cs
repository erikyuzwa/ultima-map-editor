namespace ultima_map_editor
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            statusStrip1 = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            mapPanel = new Controls.MapPanel();
            statusStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { statusLabel });
            statusStrip1.Location = new Point(0, 516);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(923, 22);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            statusStrip1.Dock = DockStyle.Bottom;
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(118, 17);
            statusLabel.Text = "toolStripStatusLabel1";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(923, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.Dock = DockStyle.Top;
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem, toolStripSeparator1, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(180, 22);
            openToolStripMenuItem.Text = "&Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(177, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(180, 22);
            exitToolStripMenuItem.Text = "E&xit";
            // 
            // mapPanel
            // 
            mapPanel.Location = new Point(217, 27);
            mapPanel.Name = "mapPanel";
            mapPanel.Size = new Size(706, 486);
            mapPanel.TabIndex = 2;
            mapPanel.Paint += mapPanel_Paint;
            mapPanel.Resize += mapPanel_Resize;
            mapPanel.MouseWheel += mapPanel_MouseWheel;
            mapPanel.MouseDown += mapPanel_MouseDown;
            mapPanel.MouseMove += mapPanel_MouseMove;
            mapPanel.MouseUp += mapPanel_MouseUp;
            mapPanel.MouseLeave += mapPanel_MouseLeave;
            mapPanel.Dock = DockStyle.Fill;
            mapPanel.BackColor = Color.Black;
            //
            // minimapPanel
            //
            minimapPanel = new Controls.WorldMinimapPanel();
            minimapPanel.Size = new Size(258, 258);
            minimapPanel.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right;
            minimapPanel.NavigateRequested +=
                minimapPanel_NavigateRequested;
            mapPanel.Controls.Add(minimapPanel);
            //
            // tilePalettePanel
            //
            tilePalettePanel = new Controls.TilePalettePanel();
            tilePalettePanel.Dock = DockStyle.Left;
            tilePalettePanel.Width = 150;
            tilePalettePanel.BorderStyle = BorderStyle.FixedSingle;
            tilePalettePanel.SelectedTileChanged +=
                tilePalettePanel_SelectedTileChanged;
            //
            // tileSidebarPanel
            //
            tileSidebarPanel = new Panel();
            tileSidebarPanel.Dock = DockStyle.Left;
            tileSidebarPanel.Width = 150;

            selectedTileLabel = new Label();
            selectedTileLabel.Dock = DockStyle.Top;
            selectedTileLabel.Height = 28;
            selectedTileLabel.TextAlign =
                ContentAlignment.MiddleCenter;

            selectedTileLabel.Text =
                "Tile: 0 (0x00)";

            tilePalettePanel.Dock =
                DockStyle.Fill;

            tileSidebarPanel.Controls.Add(
                tilePalettePanel);

            tileSidebarPanel.Controls.Add(
                selectedTileLabel);
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(923, 538);
            Controls.Add(mapPanel);
            Controls.Add(tileSidebarPanel);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "Form1";
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStrip1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem exitToolStripMenuItem;
        private Controls.MapPanel mapPanel;
        private ToolStripStatusLabel statusLabel;

        private Panel tileSidebarPanel;
        private Label selectedTileLabel;
    }
}
