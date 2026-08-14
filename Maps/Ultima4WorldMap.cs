namespace ultima_map_editor.Maps;

public sealed class Ultima4WorldMap : IWorldMap
{
    public const int MapWidth = 256;
    public const int MapHeight = 256;

    public int Width => MapWidth;
    public int Height => MapHeight;

    public const int ChunkSize = 32;
    public const int ChunksWide = MapWidth / ChunkSize;
    public const int ChunksHigh = MapHeight / ChunkSize;

    private readonly byte[] tiles_;

    public Ultima4WorldMap(byte[] tiles)
    {
        ArgumentNullException.ThrowIfNull(tiles);

        if (tiles.Length != Width * Height)
        {
            throw new ArgumentException(
                $"Expected {Width * Height} bytes, but received {tiles.Length}.",
                nameof(tiles));
        }

        tiles_ = tiles;
    }

    public byte GetTile(int x, int y)
    {
        ValidateCoordinates(x, y);

        return tiles_[GetIndex(x, y)];
    }

    public void SetTile(int x, int y, byte tile)
    {
        ValidateCoordinates(x, y);

        tiles_[GetIndex(x, y)] = tile;
    }

    public byte[] ToArray()
    {
        return (byte[])tiles_.Clone();
    }

    private static int GetIndex(int x, int y)
    {
        int chunkX = x / ChunkSize;
        int chunkY = y / ChunkSize;

        int localX = x % ChunkSize;
        int localY = y % ChunkSize;

        int chunkIndex =
            chunkY * ChunksWide +
            chunkX;

        int tileIndexWithinChunk =
            localY * ChunkSize +
            localX;

        return
            chunkIndex * ChunkSize * ChunkSize +
            tileIndexWithinChunk;
    }

    private static void ValidateCoordinates(int x, int y)
    {
        if (x < 0 || x >= MapWidth)
            throw new ArgumentOutOfRangeException(nameof(x));

        if (y < 0 || y >= MapHeight)
            throw new ArgumentOutOfRangeException(nameof(y));
    }
}