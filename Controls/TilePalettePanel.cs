using ultima_map_editor.Graphics;

namespace ultima_map_editor.Controls;

public sealed class TilePalettePanel : Panel
{
    private const int PaletteTileSize = 32;
    private const int Columns = 4;

    private ITileSet? tileSet_;

    public byte SelectedTileId { get; private set; }

    public event EventHandler? SelectedTileChanged;

    public TilePalettePanel()
    {
        DoubleBuffered = true;

        AutoScroll = true;

        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer,
            true);

        Paint += TilePalettePanel_Paint;
        MouseDown += TilePalettePanel_MouseDown;
    }

    public void SetTileSet(ITileSet tileSet)
    {
        tileSet_ = tileSet;

        int rows =
            (tileSet.TileCount + Columns - 1) /
            Columns;

        AutoScrollMinSize =
            new Size(
                Columns * PaletteTileSize,
                rows * PaletteTileSize);

        SelectedTileId = 0;

        Invalidate();
    }

    private void TilePalettePanel_Paint(
        object? sender,
        PaintEventArgs e)
    {
        if (tileSet_ == null)
            return;

        e.Graphics.InterpolationMode =
            System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;

        e.Graphics.PixelOffsetMode =
            System.Drawing.Drawing2D.PixelOffsetMode.Half;

        Point scroll =
            AutoScrollPosition;

        for (int tileIndex = 0;
             tileIndex < tileSet_.TileCount;
             tileIndex++)
        {
            int column =
                tileIndex % Columns;

            int row =
                tileIndex / Columns;

            int x =
                column * PaletteTileSize +
                scroll.X;

            int y =
                row * PaletteTileSize +
                scroll.Y;

            Rectangle destination =
                new(
                    x,
                    y,
                    PaletteTileSize,
                    PaletteTileSize);

            if (!e.ClipRectangle.IntersectsWith(destination))
                continue;

            Bitmap tile =
                tileSet_.GetTile((byte)tileIndex);

            e.Graphics.DrawImage(
                tile,
                destination,
                0,
                0,
                tileSet_.TileWidth,
                tileSet_.TileHeight,
                GraphicsUnit.Pixel);

            // Highlight the selected tile.
            if (tileIndex == SelectedTileId)
            {
                using Pen pen =
                    new(Color.Yellow, 3);

                Rectangle selectionRect =
                    destination;

                selectionRect.Width -= 1;
                selectionRect.Height -= 1;

                e.Graphics.DrawRectangle(
                    pen,
                    selectionRect);
            }
        }
    }

    private void TilePalettePanel_MouseDown(
        object? sender,
        MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left ||
            tileSet_ == null)
        {
            return;
        }

        int mapX =
            e.X - AutoScrollPosition.X;

        int mapY =
            e.Y - AutoScrollPosition.Y;

        int column =
            mapX / PaletteTileSize;

        int row =
            mapY / PaletteTileSize;

        if (column < 0 ||
            column >= Columns ||
            row < 0)
        {
            return;
        }

        int tileIndex =
            row * Columns + column;

        if (tileIndex < 0 ||
            tileIndex >= tileSet_.TileCount)
        {
            return;
        }

        SelectedTileId =
            (byte)tileIndex;

        SelectedTileChanged?.Invoke(
            this,
            EventArgs.Empty);

        Invalidate();
    }
}