
namespace ultima_map_editor.Graphics;

public interface ITileSet : IDisposable
{
    int TileWidth { get; }
    int TileHeight { get; }
    int TileCount { get; }

    Bitmap GetTile(byte tileId);
}