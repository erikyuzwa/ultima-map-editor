namespace ultima_map_editor.Maps;

public interface IWorldMap
{
    int Width { get; }
    int Height { get; }

    byte GetTile(int x, int y);
    void SetTile(int x, int y, byte tileId);

    byte[] ToArray();
}