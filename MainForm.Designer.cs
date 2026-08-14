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
            saveToolStripMenuItem = new ToolStripMenuItem();
            saveAsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            undoToolStripMenuItem = new ToolStripMenuItem();
            redoToolStripMenuItem = new ToolStripMenuItem();
            mapPanel = new ultima_map_editor.Controls.MapPanel();
            minimapPanel = new ultima_map_editor.Controls.WorldMinimapPanel();
            tilePalettePanel = new ultima_map_editor.Controls.TilePalettePanel();
            tileSidebarPanel = new Panel();
            selectedTileLabel = new Label();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            mapPanel.SuspendLayout();
            tileSidebarPanel.SuspendLayout();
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
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(118, 17);
            statusLabel.Text = "toolStripStatusLabel1";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(923, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem, saveToolStripMenuItem, saveAsToolStripMenuItem, toolStripSeparator1, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(123, 22);
            openToolStripMenuItem.Text = "&Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(123, 22);
            saveToolStripMenuItem.Text = "&Save";
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            // 
            // saveAsToolStripMenuItem
            // 
            saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            saveAsToolStripMenuItem.Size = new Size(123, 22);
            saveAsToolStripMenuItem.Text = "Save &As...";
            saveAsToolStripMenuItem.Click += saveAsToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(120, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(123, 22);
            exitToolStripMenuItem.Text = "E&xit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { undoToolStripMenuItem, redoToolStripMenuItem });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(39, 20);
            editToolStripMenuItem.Text = "&Edit";
            // 
            // undoToolStripMenuItem
            // 
            undoToolStripMenuItem.Name = "undoToolStripMenuItem";
            undoToolStripMenuItem.Size = new Size(103, 22);
            undoToolStripMenuItem.Text = "&Undo";
            undoToolStripMenuItem.Click += undoToolStripMenuItem_Click;
            // 
            // redoToolStripMenuItem
            // 
            redoToolStripMenuItem.Name = "redoToolStripMenuItem";
            redoToolStripMenuItem.Size = new Size(103, 22);
            redoToolStripMenuItem.Text = "&Redo";
            redoToolStripMenuItem.Click += redoToolStripMenuItem_Click;
            // 
            // mapPanel
            // 
            mapPanel.BackColor = Color.Black;
            mapPanel.Controls.Add(minimapPanel);
            mapPanel.Dock = DockStyle.Fill;
            mapPanel.Location = new Point(150, 24);
            mapPanel.Name = "mapPanel";
            mapPanel.Size = new Size(773, 492);
            mapPanel.TabIndex = 2;
            mapPanel.TabStop = true;
            mapPanel.Paint += mapPanel_Paint;
            mapPanel.MouseDown += mapPanel_MouseDown;
            mapPanel.MouseLeave += mapPanel_MouseLeave;
            mapPanel.MouseMove += mapPanel_MouseMove;
            mapPanel.MouseUp += mapPanel_MouseUp;
            mapPanel.MouseWheel += mapPanel_MouseWheel;
            mapPanel.Resize += mapPanel_Resize;
            // 
            // minimapPanel
            // 
            minimapPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            minimapPanel.BorderStyle = BorderStyle.FixedSingle;
            minimapPanel.Location = new Point(67, 0);
            minimapPanel.Name = "minimapPanel";
            minimapPanel.Size = new Size(258, 258);
            minimapPanel.TabIndex = 0;
            minimapPanel.NavigateRequested += minimapPanel_NavigateRequested;
            // 
            // tilePalettePanel
            // 
            tilePalettePanel.AutoScroll = true;
            tilePalettePanel.BorderStyle = BorderStyle.FixedSingle;
            tilePalettePanel.Dock = DockStyle.Fill;
            tilePalettePanel.Location = new Point(0, 28);
            tilePalettePanel.Name = "tilePalettePanel";
            tilePalettePanel.Size = new Size(150, 464);
            tilePalettePanel.TabIndex = 0;
            tilePalettePanel.SelectedTileChanged += tilePalettePanel_SelectedTileChanged;
            // 
            // tileSidebarPanel
            // 
            tileSidebarPanel.Controls.Add(tilePalettePanel);
            tileSidebarPanel.Controls.Add(selectedTileLabel);
            tileSidebarPanel.Dock = DockStyle.Left;
            tileSidebarPanel.Location = new Point(0, 24);
            tileSidebarPanel.Name = "tileSidebarPanel";
            tileSidebarPanel.Size = new Size(150, 492);
            tileSidebarPanel.TabIndex = 3;
            // 
            // selectedTileLabel
            // 
            selectedTileLabel.Dock = DockStyle.Top;
            selectedTileLabel.Location = new Point(0, 0);
            selectedTileLabel.Name = "selectedTileLabel";
            selectedTileLabel.Size = new Size(150, 28);
            selectedTileLabel.TabIndex = 1;
            selectedTileLabel.Text = "Tile: 0 (0x00)";
            selectedTileLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "&Help";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(180, 22);
            aboutToolStripMenuItem.Text = "A&bout";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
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
            mapPanel.ResumeLayout(false);
            tileSidebarPanel.ResumeLayout(false);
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
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem undoToolStripMenuItem;
        private ToolStripMenuItem redoToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
    }
}
