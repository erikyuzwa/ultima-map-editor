namespace ultima_map_editor.Maps;

public sealed class Ultima2WorldMap : IWorldMap
{
    public const int MapWidth = 64;
    public const int MapHeight = 66;

    public const int MapDataSize =
        MapWidth * MapHeight; // 4224

    private readonly byte[] fileData_;

    public int Width => MapWidth;
    public int Height => MapHeight;

    public Ultima2WorldMap(byte[] fileData)
    {
        ArgumentNullException.ThrowIfNull(fileData);

        if (fileData.Length < MapDataSize)
        {
            throw new ArgumentException(
                $"Ultima II map must contain at least " +
                $"{MapDataSize} bytes.",
                nameof(fileData));
        }

        fileData_ =
            (byte[])fileData.Clone();
    }

    public byte GetTile(int x, int y)
    {
        ValidateCoordinates(x, y);

        byte rawTile =
            fileData_[GetIndex(x, y)];

        return (byte)(rawTile / 4);
    }

    public void SetTile(
        int x,
        int y,
        byte tileId)
    {
        ValidateCoordinates(x, y);

        if (tileId >= 64)
        {
            throw new ArgumentOutOfRangeException(
                nameof(tileId),
                "Ultima II tile IDs must be 0-63.");
        }

        fileData_[GetIndex(x, y)] =
            (byte)(tileId * 4);
    }

    public byte[] ToArray()
    {
        return (byte[])fileData_.Clone();
    }

    private static int GetIndex(
        int x,
        int y)
    {
        return y * MapWidth + x;
    }

    private static void ValidateCoordinates(
        int x,
        int y)
    {
        if (x < 0 || x >= MapWidth)
            throw new ArgumentOutOfRangeException(nameof(x));

        if (y < 0 || y >= MapHeight)
            throw new ArgumentOutOfRangeException(nameof(y));
    }
}