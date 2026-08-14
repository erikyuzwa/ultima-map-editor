using ultima_map_editor.Common;
using ultima_map_editor.Controls;
using ultima_map_editor.Editing;
using ultima_map_editor.Graphics;
using ultima_map_editor.Maps;
using ultima_party_editor;
using Ultima4MapEditor.Graphics;

namespace ultima_map_editor
{

    public partial class MainForm : Form
    {

        private IWorldMap? worldMap_;
        private ITileSet? tileSet_;

        private Controls.TilePalettePanel tilePalettePanel;

        private Controls.WorldMinimapPanel minimapPanel;

        private string? worldMapFilename_;

        private bool isDirty_;

        private readonly Stack<TileEdit> undoStack_ = new();
        private readonly Stack<TileEdit> redoStack_ = new();

        private const int MinDrawTileSize = 16;
        private const int MaxDrawTileSize = 128;
        private const int ZoomStep = 8;

        private int drawTileSize_ = 32;

        private int viewX_;
        private int viewY_;

        private bool isPanning_;
        private Point panStartMouse_;
        private int panStartViewX_;
        private int panStartViewY_;

        private int historyPosition_;
        private int savedHistoryPosition_;

        private bool isPainting_;
        private Point lastPaintedWorldTile_ = new(-1, -1);

        private enum GameType
        {
            Ultima1,
            Ultima2,
            Ultima3,
            Ultima4
        }

        private GameType? currentGame_;

        public MainForm()
        {
            InitializeComponent();

            Text = $"Ultima Map Editor (Version {AppVersion.Version})";

            FormClosing += MainForm_FormClosing;

            saveToolStripMenuItem.Enabled = false;
            saveAsToolStripMenuItem.Enabled = false;
            redoToolStripMenuItem.Enabled = false;
            undoToolStripMenuItem.Enabled = false;

            PositionMinimap();
            SetMapControlsEnabled(false);
        }

        private void openToolStripMenuItem_Click(
        object sender,
        EventArgs e)
        {
            if (!ConfirmDiscardChanges())
                return;

            using OpenFileDialog dialog = new();

            dialog.Title = "Open Ultima Map File";
            dialog.Filter =
    "Ultima Maps (MAP.BIN;WORLD.MAP;SOSARIA.ULT;MAP*)|" +
    "MAP.BIN;WORLD.MAP;SOSARIA.ULT;MAP*|" +
    "Ultima I MAP.BIN|MAP.BIN|" +
    "Ultima II Maps (MAP*)|MAP*|" +
    "Ultima III SOSARIA.ULT|SOSARIA.ULT|" +
    "Ultima IV WORLD.MAP|WORLD.MAP|" +
    "All files (*.*)|*.*";


            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                LoadWorldMap(dialog.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Unable to Open Map",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SetDirty(bool dirty)
        {
            if (isDirty_ == dirty)
                return;

            isDirty_ = dirty;

            UpdateWindowTitle();
        }

        private void UpdateDirtyFromHistory()
        {
            SetDirty(
                historyPosition_ !=
                savedHistoryPosition_);
        }

        private void UpdateWindowTitle()
        {
            string gameName =
                currentGame_ switch
                {
                    GameType.Ultima1 => "Ultima I",
                    GameType.Ultima2 => "Ultima II",
                    GameType.Ultima3 => "Ultima III",
                    GameType.Ultima4 => "Ultima IV",
                    _ => "Ultima"
                };

            string title =
                $"{gameName} Map Editor";

            if (!string.IsNullOrEmpty(worldMapFilename_))
            {
                title +=
                    $" - {Path.GetFileName(worldMapFilename_)}";
            }

            if (isDirty_)
                title += " *";

            Text = title;
        }

        private void PositionMinimap()
        {
            const int Margin = 12;

            minimapPanel.Location =
                new Point(
                    Math.Max(
                        Margin,
                        mapPanel.ClientSize.Width -
                        minimapPanel.Width -
                        Margin),
                    Margin);
        }

        private void LoadWorldMap(string filename)
        {
            string fileName =
        Path.GetFileName(filename);

            long fileSize =
                new FileInfo(filename).Length;

            if (fileName.Equals(
        "MAP.BIN",
        StringComparison.OrdinalIgnoreCase) &&
        fileSize == Ultima1WorldMap.MapDataSize)
            {
                LoadUltima1Map(filename);
            }
            else if (fileName.Equals(
                "SOSARIA.ULT",
                StringComparison.OrdinalIgnoreCase))
            {
                LoadUltima3Map(filename);
            }
            else if (fileName.Equals(
                "WORLD.MAP",
                StringComparison.OrdinalIgnoreCase))
            {
                LoadUltima4Map(filename);
            }
            else if (fileSize == Ultima2WorldMap.MapDataSize)
            {
                LoadUltima2Map(filename);
            }
            else
            {
                throw new InvalidDataException(
                    "The selected file is not a recognized " +
                    "Ultima II, III, or IV map.");
            }

            worldMapFilename_ =
                filename;

            viewX_ = 0;
            viewY_ = 0;

            undoStack_.Clear();
            redoStack_.Clear();

            historyPosition_ = 0;
            savedHistoryPosition_ = 0;

            UpdateDirtyFromHistory();
            UpdateUndoRedoState();

            ClampViewPosition();
            UpdateMinimapViewport();

            SetMapControlsEnabled(true);

            //saveToolStripMenuItem.Enabled = true;
            //saveAsToolStripMenuItem.Enabled = true;

            UpdateWindowTitle();

            mapPanel.Invalidate();
        }

        private void LoadTileSet(string worldMapFilename)
        {
            string? directory =
                Path.GetDirectoryName(worldMapFilename);

            if (string.IsNullOrEmpty(directory))
                return;

            string shapesFilename =
                Path.Combine(directory, "SHAPES.EGA");

            if (!File.Exists(shapesFilename))
            {
                throw new FileNotFoundException(
                    "SHAPES.EGA was not found in the same directory as WORLD.MAP.",
                    shapesFilename);
            }

            tileSet_?.Dispose();

            tileSet_ =
                new Ultima4TileSet(shapesFilename);

            tilePalettePanel.SetTileSet(tileSet_);
        }

        private static string CreateBackup(string filename)
        {
            string backupFilename =
                filename + ".bak";

            File.Copy(
                filename,
                backupFilename,
                overwrite: true);

            return backupFilename;
        }

        private bool SaveWorldMap(string filename)
        {
            if (worldMap_ == null)
                return false;

            try
            {
                string? backupFilename = null;

                // Back up an existing map before overwriting it.
                if (File.Exists(filename))
                {
                    backupFilename =
                        CreateBackup(filename);
                }

                File.WriteAllBytes(
            filename,
            worldMap_.ToArray());

                worldMapFilename_ =
                    filename;

                savedHistoryPosition_ =
                    historyPosition_;

                UpdateDirtyFromHistory();

                UpdateWindowTitle();

                string message =
                    $"Saved {Path.GetFileName(filename)}";

                if (backupFilename != null)
                {
                    message +=
                        $" - Backup: {Path.GetFileName(backupFilename)}";
                }

                statusLabel.Text =
                    message;


                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Unable to Save Map",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        private bool SaveWorldMapAs()
        {
            if (worldMap_ == null)
                return false;

            using SaveFileDialog dialog =
                new();

            dialog.Title =
                "Save Ultima IV WORLD.MAP";

            dialog.Filter =
                "Ultima IV World Map (*.MAP)|*.MAP|" +
                "All files (*.*)|*.*";

            dialog.FileName =
                string.IsNullOrEmpty(worldMapFilename_)
                    ? "WORLD.MAP"
                    : Path.GetFileName(worldMapFilename_);

            if (!string.IsNullOrEmpty(worldMapFilename_))
            {
                dialog.InitialDirectory =
                    Path.GetDirectoryName(
                        worldMapFilename_);
            }

            if (dialog.ShowDialog(this) !=
                DialogResult.OK)
            {
                return false;
            }

            return SaveWorldMap(
                dialog.FileName);
        }

        private bool SaveCurrentWorldMap()
        {
            if (worldMap_ == null)
                return false;

            if (string.IsNullOrEmpty(worldMapFilename_))
                return SaveWorldMapAs();

            return SaveWorldMap(
                worldMapFilename_);
        }

        private void mapPanel_Paint(
            object? sender,
            PaintEventArgs e)
        {
            if (worldMap_ == null ||
                tileSet_ == null)
            {
                return;
            }

            e.Graphics.InterpolationMode =
                System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;

            e.Graphics.PixelOffsetMode =
                System.Drawing.Drawing2D.PixelOffsetMode.Half;

            DrawWorldMap(e.Graphics);
        }

        private void DrawWorldMap(System.Drawing.Graphics graphics)
        {
            if (worldMap_ == null ||
                tileSet_ == null)
            {
                return;
            }

            int visibleColumns =
                (mapPanel.ClientSize.Width / drawTileSize_) + 1;

            int visibleRows =
                (mapPanel.ClientSize.Height / drawTileSize_) + 1;

            for (int screenY = 0;
                 screenY < visibleRows;
                 screenY++)
            {
                int mapY =
                    viewY_ + screenY;

                if (mapY >= worldMap_.Height)
                    break;

                for (int screenX = 0;
                     screenX < visibleColumns;
                     screenX++)
                {
                    int mapX =
                        viewX_ + screenX;

                    if (mapX >= worldMap_.Width)
                        break;

                    byte tileId =
                        worldMap_.GetTile(mapX, mapY);

                    Bitmap tile =
                        tileSet_.GetTile(tileId);

                    Rectangle destination =
                        new(
                            screenX * drawTileSize_,
                            screenY * drawTileSize_,
                            drawTileSize_,
                            drawTileSize_);

                    graphics.DrawImage(
                        tile,
                        destination,
                        0,
                        0,
                        tileSet_.TileWidth,
                        tileSet_.TileHeight,
                        GraphicsUnit.Pixel);
                }
            }
        }

        protected override bool ProcessCmdKey(
        ref Message msg,
        Keys keyData)
        {
            if (worldMap_ == null)
                return base.ProcessCmdKey(ref msg, keyData);

            switch (keyData)
            {
                case Keys.Left:
                    MoveView(-1, 0);
                    return true;

                case Keys.Right:
                    MoveView(1, 0);
                    return true;

                case Keys.Up:
                    MoveView(0, -1);
                    return true;

                case Keys.Down:
                    MoveView(0, 1);
                    return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ClampViewPosition()
        {
            int visibleColumns =
        Math.Max(
            1,
            mapPanel.ClientSize.Width / drawTileSize_);

            int visibleRows =
                Math.Max(
                    1,
                    mapPanel.ClientSize.Height / drawTileSize_);

            int maxX =
                Math.Max(
                    0,
                    worldMap_.Width - visibleColumns);

            int maxY =
                Math.Max(
                    0,
                    worldMap_.Height - visibleRows);

            viewX_ =
                Math.Clamp(viewX_, 0, maxX);

            viewY_ =
                Math.Clamp(viewY_, 0, maxY);
        }

        private void MoveView(int dx, int dy)
        {
            viewX_ += dx;
            viewY_ += dy;

            ClampViewPosition();

            UpdateMinimapViewport();

            statusLabel.Text =
                $"Map ({viewX_}, {viewY_})";

            mapPanel.Invalidate();
        }

        private void PaintWorldTile(Point mousePosition)
        {
            if (worldMap_ == null)
                return;

            int screenTileX =
                mousePosition.X / drawTileSize_;

            int screenTileY =
                mousePosition.Y / drawTileSize_;

            int worldX =
                viewX_ + screenTileX;

            int worldY =
                viewY_ + screenTileY;

            if (worldX < 0 ||
                worldX >= worldMap_.Width ||
                worldY < 0 ||
                worldY >= worldMap_.Height)
            {
                return;
            }

            Point worldTile =
        new(worldX, worldY);

            // Avoid repeatedly processing the same tile
            // during one mouse drag.
            if (worldTile == lastPaintedWorldTile_)
                return;

            lastPaintedWorldTile_ =
                worldTile;

            byte newTileId =
                tilePalettePanel.SelectedTileId;

            byte oldTileId =
                worldMap_.GetTile(worldX, worldY);

            // Nothing changed.
            if (oldTileId == newTileId)
                return;

            worldMap_.SetTile(
                worldX,
                worldY,
                newTileId);

            undoStack_.Push(
            new TileEdit(
            worldX,
            worldY,
            oldTileId,
            newTileId));

            // A new edit invalidates redo history.
            redoStack_.Clear();

            //SetDirty(true);
            historyPosition_++;

            UpdateDirtyFromHistory();
            UpdateUndoRedoState();

            // Update only this pixel on the minimap.
            minimapPanel.UpdateTile(
                worldX,
                worldY);

            statusLabel.Text =
                $"Tile ({worldX}, {worldY}) = " +
                $"{newTileId} (0x{newTileId:X2})";

            mapPanel.Invalidate();
        }

        private void UpdateUndoRedoState()
        {
            undoToolStripMenuItem.Enabled =
                undoStack_.Count > 0;

            redoToolStripMenuItem.Enabled =
                redoStack_.Count > 0;
        }

        private void UpdateMouseCoordinates(Point mousePosition)
        {
            if (worldMap_ == null)
                return;

            int screenTileX =
                mousePosition.X / drawTileSize_;

            int screenTileY =
                mousePosition.Y / drawTileSize_;

            int worldX =
                viewX_ + screenTileX;

            int worldY =
                viewY_ + screenTileY;

            if (worldX < 0 ||
                worldX >= worldMap_.Width ||
                worldY < 0 ||
                worldY >= worldMap_.Height)
            {
                statusLabel.Text = string.Empty;
                return;
            }

            byte tileId =
                worldMap_.GetTile(worldX, worldY);

            statusLabel.Text =
                $"World: ({worldX}, {worldY})  " +
                $"Tile: {tileId} (0x{tileId:X2})  " +
                $"Zoom: {drawTileSize_}px";
        }

        private void UpdateMinimapViewport()
        {
            if (worldMap_ == null)
                return;

            int visibleColumns =
                Math.Max(
                    1,
                    mapPanel.ClientSize.Width /
                    drawTileSize_);

            int visibleRows =
                Math.Max(
                    1,
                    mapPanel.ClientSize.Height /
                    drawTileSize_);

            minimapPanel.SetViewport(
                viewX_,
                viewY_,
                visibleColumns,
                visibleRows);
        }

        private void Undo()
        {
            if (worldMap_ == null ||
                undoStack_.Count == 0)
            {
                return;
            }

            TileEdit edit =
                undoStack_.Pop();

            worldMap_.SetTile(
                edit.X,
                edit.Y,
                edit.OldTileId);

            redoStack_.Push(edit);

            minimapPanel.UpdateTile(
                edit.X,
                edit.Y);

            SetDirty(true);

            UpdateUndoRedoState();
            historyPosition_--;

            UpdateDirtyFromHistory();

            statusLabel.Text =
                $"Undo: ({edit.X}, {edit.Y}) = " +
                $"{edit.OldTileId} (0x{edit.OldTileId:X2})";

            mapPanel.Invalidate();
        }

        private void Redo()
        {
            if (worldMap_ == null ||
                redoStack_.Count == 0)
            {
                return;
            }

            TileEdit edit =
                redoStack_.Pop();

            worldMap_.SetTile(
                edit.X,
                edit.Y,
                edit.NewTileId);

            undoStack_.Push(edit);

            minimapPanel.UpdateTile(
                edit.X,
                edit.Y);

            SetDirty(true);

            UpdateUndoRedoState();

            historyPosition_++;

            UpdateDirtyFromHistory();

            statusLabel.Text =
                $"Redo: ({edit.X}, {edit.Y}) = " +
                $"{edit.NewTileId} (0x{edit.NewTileId:X2})";

            mapPanel.Invalidate();
        }

        private void mapPanel_MouseLeave(
    object? sender,
    EventArgs e)
        {
            if (!isPanning_)
                statusLabel.Text = string.Empty;
        }

        private void mapPanel_Resize(
            object? sender,
            EventArgs e)
        {
            ClampViewPosition();
            PositionMinimap();
            UpdateMinimapViewport();

            mapPanel.Invalidate();
        }

        private void mapPanel_MouseWheel(
    object? sender,
    MouseEventArgs e)
        {
            if (worldMap_ == null)
                return;

            int oldTileSize = drawTileSize_;

            int newTileSize = e.Delta > 0
        ? oldTileSize + ZoomStep
        : oldTileSize - ZoomStep;

            newTileSize = Math.Clamp(
                newTileSize,
                MinDrawTileSize,
                MaxDrawTileSize);

            if (newTileSize == oldTileSize)
                return;

            // Determine which world tile is underneath the mouse.
            int mouseTileX =
                viewX_ + (e.X / oldTileSize);

            int mouseTileY =
                viewY_ + (e.Y / oldTileSize);

            drawTileSize_ = newTileSize;

            // Keep that tile approximately underneath the mouse
            // after changing the zoom.
            viewX_ =
                mouseTileX - (e.X / newTileSize);

            viewY_ =
                mouseTileY - (e.Y / newTileSize);

            ClampViewPosition();

            UpdateMinimapViewport();

            statusLabel.Text =
                $"Map ({viewX_}, {viewY_}) - " +
                $"Zoom {drawTileSize_}px";

            mapPanel.Invalidate();
        }

        private void mapPanel_MouseDown(
    object? sender,
    MouseEventArgs e)
        {
            if (worldMap_ == null)
                return;

            // Paint map tile.
            if (e.Button == MouseButtons.Left)
            {
                isPainting_ = true;
                lastPaintedWorldTile_ = new Point(-1, -1);

                PaintWorldTile(e.Location);

                mapPanel.Capture = true;
                return;
            }

            // Begin panning.
            if (e.Button == MouseButtons.Middle)
            {
                isPanning_ = true;

                panStartMouse_ = e.Location;
                panStartViewX_ = viewX_;
                panStartViewY_ = viewY_;

                mapPanel.Cursor =
                    Cursors.SizeAll;

                mapPanel.Capture = true;
            }
        }

        private void mapPanel_MouseMove(
    object? sender,
    MouseEventArgs e)
        {
            if (worldMap_ == null)
                return;

            // Handle middle-mouse panning.
            if (isPanning_)
            {
                int deltaPixelsX =
                    e.X - panStartMouse_.X;

                int deltaPixelsY =
                    e.Y - panStartMouse_.Y;

                int deltaTilesX =
                    deltaPixelsX / drawTileSize_;

                int deltaTilesY =
                    deltaPixelsY / drawTileSize_;

                viewX_ =
                    panStartViewX_ - deltaTilesX;

                viewY_ =
                    panStartViewY_ - deltaTilesY;

                ClampViewPosition();

                UpdateMinimapViewport();

                mapPanel.Invalidate();
            }
            else if (isPainting_ &&
             (e.Button & MouseButtons.Left) != 0)
            {
                PaintWorldTile(e.Location);
            }

            UpdateMouseCoordinates(e.Location);
        }

        private void mapPanel_MouseUp(
    object? sender,
    MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isPainting_ = false;
                lastPaintedWorldTile_ = new Point(-1, -1);

                mapPanel.Capture = false;
                return;
            }

            if (e.Button == MouseButtons.Middle)
            {
                isPanning_ = false;

                mapPanel.Cursor = Cursors.Default;
                mapPanel.Capture = false;
            }
        }

        private void exitToolStripMenuItem_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }

        private void tilePalettePanel_SelectedTileChanged(
    object? sender,
    EventArgs e)
        {
            byte tile =
                tilePalettePanel.SelectedTileId;

            selectedTileLabel.Text =
                $"Tile: {tile} (0x{tile:X2})";

            statusLabel.Text =
                $"Selected tile {tile} (0x{tile:X2})";
        }

        private void minimapPanel_NavigateRequested(
    object? sender,
    Controls.MinimapNavigateEventArgs e)
        {
            int visibleColumns =
                Math.Max(
                    1,
                    mapPanel.ClientSize.Width /
                    drawTileSize_);

            int visibleRows =
                Math.Max(
                    1,
                    mapPanel.ClientSize.Height /
                    drawTileSize_);

            viewX_ =
                e.WorldX -
                visibleColumns / 2;

            viewY_ =
                e.WorldY -
                visibleRows / 2;

            ClampViewPosition();

            UpdateMinimapViewport();

            mapPanel.Invalidate();
        }

        private void saveToolStripMenuItem_Click(
    object? sender,
    EventArgs e)
        {
            SaveCurrentWorldMap();
        }

        private void saveAsToolStripMenuItem_Click(
    object? sender,
    EventArgs e)
        {
            SaveWorldMapAs();
        }

        private void MainForm_FormClosing(
    object? sender,
    FormClosingEventArgs e)
        {
            if (!ConfirmDiscardChanges())
            {
                e.Cancel = true;
            }
        }

        private void undoToolStripMenuItem_Click(
    object? sender,
    EventArgs e)
        {
            Undo();
        }

        private void redoToolStripMenuItem_Click(
    object? sender,
    EventArgs e)
        {
            Redo();
        }

        private bool ConfirmDiscardChanges()
        {
            if (!isDirty_)
                return true;

            DialogResult result =
                MessageBox.Show(
                    this,
                    "The WORLD.MAP has unsaved changes.\n\n" +
                    "Would you like to save them?",
                    "Unsaved Changes",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

            switch (result)
            {
                case DialogResult.Yes:
                    return SaveCurrentWorldMap();

                case DialogResult.No:
                    return true;

                default:
                    return false;
            }
        }

        private void LoadUltima1Map(string filename)
        {
            byte[] data =
                File.ReadAllBytes(filename);

            worldMap_ =
                new Ultima1WorldMap(data);

            currentGame_ =
                GameType.Ultima1;

            string directory =
                Path.GetDirectoryName(filename)
                ?? string.Empty;

            string egaFilename =
        Path.Combine(
            directory,
            "EGATILES.BIN");

            string tandyFilename =
                Path.Combine(
                    directory,
                    "T1KTILES.BIN");

            string cgaFilename =
                Path.Combine(
                    directory,
                    "CGATILES.BIN");

            string tileFilename;

            if (File.Exists(egaFilename))
            {
                tileFilename =
                    egaFilename;
            }
            else if (File.Exists(tandyFilename))
            {
                tileFilename =
                    tandyFilename;
            }
            else if (File.Exists(cgaFilename))
            {
                tileFilename =
                    cgaFilename;
            }
            else
            {
                throw new FileNotFoundException(
                    "Could not find EGATILES.BIN, " +
                    "T1KTILES.BIN, or CGATILES.BIN " +
                    "beside MAP.BIN.");
            }

            tileSet_?.Dispose();

            tileSet_ =
                new Ultima1TileSet(
                    tileFilename);

            tilePalettePanel.SetTileSet(
                tileSet_);

            minimapPanel.SetMap(
                worldMap_,
                tileSet_);
        }

        private void LoadUltima2Map(string filename)
        {
            byte[] data =
                File.ReadAllBytes(filename);

            worldMap_ =
                new Ultima2WorldMap(data);

            currentGame_ =
                GameType.Ultima2;

            string directory =
                Path.GetDirectoryName(filename)
                ?? string.Empty;

            string executableFilename =
                Path.Combine(
                    directory,
                    "ULTIMAII.EXE");

            if (!File.Exists(executableFilename))
            {
                throw new FileNotFoundException(
                    "ULTIMAII.EXE was not found beside the map file.",
                    executableFilename);
            }

            tileSet_?.Dispose();

            tileSet_ =
                new Ultima2TileSet(
                    executableFilename);

            tilePalettePanel.SetTileSet(
                tileSet_);

            minimapPanel.SetMap(
                worldMap_,
                tileSet_);
        }

        private void LoadUltima3Map(string filename)
        {
            byte[] data =
                File.ReadAllBytes(filename);

            worldMap_ =
                new Ultima3WorldMap(data);

            currentGame_ =
                GameType.Ultima3;

            string directory =
                Path.GetDirectoryName(filename)
                ?? string.Empty;

            string shapesFilename =
                Path.Combine(
                    directory,
                    "SHAPES.ULT");

            if (!File.Exists(shapesFilename))
            {
                throw new FileNotFoundException(
                    "SHAPES.ULT was not found beside SOSARIA.ULT.",
                    shapesFilename);
            }

            tileSet_?.Dispose();

            tileSet_ =
                new Ultima3TileSet(
                    shapesFilename);

            tilePalettePanel.SetTileSet(
                tileSet_);

            minimapPanel.SetMap(
                worldMap_,
                tileSet_);
        }

        private void LoadUltima4Map(string filename)
        {
            worldMap_ =
                Ultima4WorldMapFile.Load(filename);

            currentGame_ =
                GameType.Ultima4;

            string directory =
                Path.GetDirectoryName(filename)
                ?? string.Empty;

            string shapesFilename =
                Path.Combine(
                    directory,
                    "SHAPES.EGA");

            if (!File.Exists(shapesFilename))
            {
                throw new FileNotFoundException(
                    "SHAPES.EGA was not found beside WORLD.MAP.",
                    shapesFilename);
            }

            tileSet_?.Dispose();

            tileSet_ =
                new Ultima4TileSet(
                    shapesFilename);

            tilePalettePanel.SetTileSet(
                tileSet_);

            minimapPanel.SetMap(
                worldMap_,
                tileSet_);
        }

        private void SetMapControlsEnabled(bool enabled)
        {
            mapPanel.Enabled = enabled;
            tileSidebarPanel.Enabled = enabled;
            minimapPanel.Enabled = enabled;

            saveToolStripMenuItem.Enabled = enabled;
            saveAsToolStripMenuItem.Enabled = enabled;

            if (!enabled)
            {
                undoToolStripMenuItem.Enabled = false;
                redoToolStripMenuItem.Enabled = false;
            }
            else
            {
                UpdateUndoRedoState();
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var dialog = new AboutForm();

            dialog.ShowDialog(
                this);
        }
    }
}
