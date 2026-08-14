using ultima_map_editor.Graphics;
using ultima_map_editor.Maps;


namespace ultima_map_editor.Controls;

public sealed class WorldMinimapPanel : Panel
{
    private IWorldMap? worldMap_;
    private ITileSet? tileSet_;
    private Bitmap? minimapBitmap_;

    private Rectangle viewportWorldRect_;

    private Color[] tileColors_;

    public event EventHandler<MinimapNavigateEventArgs>? NavigateRequested;

    public WorldMinimapPanel()
    {
        DoubleBuffered = true;

        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer,
            true);

        Size = new Size(260, 260);
        BorderStyle = BorderStyle.FixedSingle;

        MouseDown += WorldMinimapPanel_MouseDown;
        MouseMove += WorldMinimapPanel_MouseMove;
    }

    public void SetMap(
        IWorldMap worldMap,
    ITileSet tileSet)
    {
        worldMap_ = worldMap;
        tileSet_ = tileSet;

        tileColors_ =
        new Color[tileSet_.TileCount];

        BuildTileColorTable();
        BuildMinimap();

        Invalidate();
    }

    public void SetViewport(
        int x,
        int y,
        int width,
        int height)
    {
        viewportWorldRect_ =
            new Rectangle(x, y, width, height);

        Invalidate();
    }

    private void BuildMinimap()
    {
        minimapBitmap_?.Dispose();

        if (worldMap_ == null)
        {
            minimapBitmap_ = null;
            return;
        }

        minimapBitmap_ =
            new Bitmap(
                worldMap_.Width,
                worldMap_.Height);

        for (int y = 0;
             y < worldMap_.Height;
             y++)
        {
            for (int x = 0;
                 x < worldMap_.Width;
                 x++)
            {
                minimapBitmap_.SetPixel(
                    x,
                    y,
                    GetMinimapColor(x, y));
            }
        }
    }

    private void BuildTileColorTable()
    {
        if (tileSet_ == null)
            return;

        for (int tileId = 0;
             tileId < tileSet_.TileCount;
             tileId++)
        {
            Bitmap tile =
                tileSet_.GetTile((byte)tileId);

            tileColors_[tileId] =
                GetAverageTileColor(tile);
        }
    }

    private Color GetMinimapColor(int worldX, int worldY)
    {
        if (worldMap_ == null)
            return Color.Black;

        byte tileId =
            worldMap_.GetTile(worldX, worldY);

        if (tileId >= tileColors_.Length)
            return Color.Black;

        return tileColors_[tileId];
    }

    public void UpdateTile(int worldX, int worldY)
    {
        if (worldMap_ == null ||
            tileSet_ == null ||
            minimapBitmap_ == null)
        {
            return;
        }

        if (worldX < 0 ||
            worldX >= worldMap_.Width ||
            worldY < 0 ||
            worldY >= worldMap_.Height)
        {
            return;
        }

        byte tileId =
            worldMap_.GetTile(worldX, worldY);

        Bitmap tile =
            tileSet_.GetTile(tileId);

        Color color =
            tile.GetPixel(
                tileSet_.TileWidth / 2,
                tileSet_.TileHeight / 2);

        minimapBitmap_.SetPixel(
            worldX,
            worldY,
            color);

        Invalidate();
    }

    protected override void OnPaint(
        PaintEventArgs e)
    {
        base.OnPaint(e);

        if (minimapBitmap_ == null)
            return;

        Rectangle target =
            ClientRectangle;

        e.Graphics.InterpolationMode =
            System.Drawing.Drawing2D
                .InterpolationMode.NearestNeighbor;

        e.Graphics.DrawImage(
            minimapBitmap_,
            target);

        DrawViewportRectangle(e.Graphics);
    }

    private static Color GetAverageTileColor(Bitmap tile)
    {
        long totalR = 0;
        long totalG = 0;
        long totalB = 0;
        int pixelCount = 0;

        for (int y = 0; y < tile.Height; y++)
        {
            for (int x = 0; x < tile.Width; x++)
            {
                Color color =
                    tile.GetPixel(x, y);

                totalR += color.R;
                totalG += color.G;
                totalB += color.B;

                pixelCount++;
            }
        }

        if (pixelCount == 0)
            return Color.Black;

        int r = (int)(totalR / pixelCount);
        int g = (int)(totalG / pixelCount);
        int b = (int)(totalB / pixelCount);

        const float Brightness = 1.35f;

        r = Math.Min(255, (int)(r * Brightness));
        g = Math.Min(255, (int)(g * Brightness));
        b = Math.Min(255, (int)(b * Brightness));

        return Color.FromArgb(r, g, b);
    }

    private void DrawViewportRectangle(
        System.Drawing.Graphics graphics)
    {
        float scaleX =
            ClientSize.Width /
            (float)worldMap_.Width;

        float scaleY =
            ClientSize.Height /
            (float)worldMap_.Height;

        Rectangle viewportRect =
            new(
                (int)(viewportWorldRect_.X * scaleX),
                (int)(viewportWorldRect_.Y * scaleY),
                Math.Max(
                    1,
                    (int)(viewportWorldRect_.Width * scaleX)),
                Math.Max(
                    1,
                    (int)(viewportWorldRect_.Height * scaleY)));

        using Pen shadowPen =
            new(Color.Black, 3);

        using Pen viewportPen =
            new(Color.White, 1);

        graphics.DrawRectangle(
            shadowPen,
            viewportRect);

        graphics.DrawRectangle(
            viewportPen,
            viewportRect);
    }

    private void WorldMinimapPanel_MouseDown(
        object? sender,
        MouseEventArgs e)
    {
        if (worldMap_ == null) return;

        if (e.Button == MouseButtons.Left)
            Navigate(e.Location);
    }

    private void WorldMinimapPanel_MouseMove(
        object? sender,
        MouseEventArgs e)
    {
        if (worldMap_ == null) return;

        if ((e.Button & MouseButtons.Left) != 0)
            Navigate(e.Location);
    }

    private void Navigate(Point location)
    {
        if (worldMap_ == null)
            return;

        if (ClientSize.Width <= 0 ||
            ClientSize.Height <= 0)
        {
            return;
        }

        int worldX =
            (int)(
                location.X /
                (float)ClientSize.Width *
                worldMap_.Width);

        int worldY =
            (int)(
                location.Y /
                (float)ClientSize.Height *
                worldMap_.Height);

        worldX =
            Math.Clamp(
                worldX,
                0,
                worldMap_.Width - 1);

        worldY =
            Math.Clamp(
                worldY,
                0,
                worldMap_.Height - 1);

        NavigateRequested?.Invoke(
            this,
            new MinimapNavigateEventArgs(
                worldX,
                worldY));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            minimapBitmap_?.Dispose();

        base.Dispose(disposing);
    }
}

public sealed class MinimapNavigateEventArgs : EventArgs
{
    public int WorldX { get; }
    public int WorldY { get; }

    public MinimapNavigateEventArgs(
        int worldX,
        int worldY)
    {
        WorldX = worldX;
        WorldY = worldY;
    }
}