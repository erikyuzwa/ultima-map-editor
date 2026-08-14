namespace ultima_map_editor.Maps;

public sealed class Ultima3WorldMap : IWorldMap
{
    public const int MapWidth = 64;
    public const int MapHeight = 64;

    public const int MapDataSize =
        MapWidth * MapHeight; // 0x1000

    private readonly byte[] fileData_;

    public int Width => MapWidth;
    public int Height => MapHeight;

    public Ultima3WorldMap(byte[] fileData)
    {
        ArgumentNullException.ThrowIfNull(fileData);

        if (fileData.Length < MapDataSize)
        {
            throw new ArgumentException(
                $"SOSARIA.ULT must contain at least " +
                $"{MapDataSize} bytes.",
                nameof(fileData));
        }

        // Keep the ENTIRE file because everything after
        // 0x1000 contains Ultima III world state.
        fileData_ = (byte[])fileData.Clone();
    }

    public byte GetTile(int x, int y)
    {
        ValidateCoordinates(x, y);

        byte rawTile =
            fileData_[GetIndex(x, y)];

        return (byte)(rawTile >> 2);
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
                "Ultima III world tile IDs must be 0-63.");
        }

        fileData_[GetIndex(x, y)] =
            (byte)(tileId << 2);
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