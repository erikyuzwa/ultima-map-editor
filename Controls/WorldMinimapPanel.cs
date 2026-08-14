using ultima_map_editor.Graphics;
using ultima_map_editor.Maps;


namespace ultima_map_editor.Controls;

public sealed class WorldMinimapPanel : Panel
{
    private WorldMap? worldMap_;
    private Ultima4TileSet? tileSet_;
    private Bitmap? minimapBitmap_;

    private Rectangle viewportWorldRect_;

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
        WorldMap worldMap,
        Ultima4TileSet tileSet)
    {
        worldMap_ = worldMap;
        tileSet_ = tileSet;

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

        minimapBitmap_ =
            new Bitmap(WorldMap.Width, WorldMap.Height);

        if (worldMap_ == null ||
            tileSet_ == null)
        {
            return;
        }

        for (int y = 0; y < WorldMap.Height; y++)
        {
            for (int x = 0; x < WorldMap.Width; x++)
            {
                byte tileId =
                    worldMap_.GetTile(x, y);

                Bitmap tile =
                    tileSet_.GetTile(tileId);

                // For the minimap use the center pixel
                // as a representative map color.
                Color color =
                    tile.GetPixel(
                        Ultima4TileSet.TileWidth / 2,
                        Ultima4TileSet.TileHeight / 2);

                minimapBitmap_.SetPixel(
                    x,
                    y,
                    color);
            }
        }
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

    private void DrawViewportRectangle(
        System.Drawing.Graphics graphics)
    {
        float scaleX =
            ClientSize.Width /
            (float)WorldMap.Width;

        float scaleY =
            ClientSize.Height /
            (float)WorldMap.Height;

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
        if (e.Button == MouseButtons.Left)
            Navigate(e.Location);
    }

    private void WorldMinimapPanel_MouseMove(
        object? sender,
        MouseEventArgs e)
    {
        if ((e.Button & MouseButtons.Left) != 0)
            Navigate(e.Location);
    }

    private void Navigate(Point location)
    {
        int worldX =
            (int)(
                location.X /
                (float)ClientSize.Width *
                WorldMap.Width);

        int worldY =
            (int)(
                location.Y /
                (float)ClientSize.Height *
                WorldMap.Height);

        worldX =
            Math.Clamp(
                worldX,
                0,
                WorldMap.Width - 1);

        worldY =
            Math.Clamp(
                worldY,
                0,
                WorldMap.Height - 1);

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