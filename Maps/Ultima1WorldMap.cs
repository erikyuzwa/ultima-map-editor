namespace ultima_map_editor.Maps;


public sealed class Ultima1WorldMap : IWorldMap
{
    public const int MapWidth = 168;
    public const int MapHeight = 156;

    public const int MapDataSize =
        (MapWidth * MapHeight) / 2; // 13,104 bytes

    private readonly byte[] fileData_;

    public int Width => MapWidth;
    public int Height => MapHeight;

    public Ultima1WorldMap(byte[] fileData)
    {
        ArgumentNullException.ThrowIfNull(fileData);

        if (fileData.Length != MapDataSize)
        {
            throw new ArgumentException(
                $"MAP.BIN should be {MapDataSize:N0} bytes, " +
                $"but received {fileData.Length:N0}.",
                nameof(fileData));
        }

        fileData_ =
            (byte[])fileData.Clone();
    }

    public byte GetTile(int x, int y)
    {
        ValidateCoordinates(x, y);

        int tileIndex =
            y * MapWidth + x;

        int byteIndex =
            tileIndex / 2;

        byte packed =
            fileData_[byteIndex];

        // First tile is stored in the low nibble,
        // second tile in the high nibble.
        if ((tileIndex & 1) == 0)
        {
            return (byte)(packed & 0x0F);
        }

        return (byte)((packed >> 4) & 0x0F);
    }

    public void SetTile(
        int x,
        int y,
        byte tileId)
    {
        ValidateCoordinates(x, y);

        if (tileId > 0x0F)
        {
            throw new ArgumentOutOfRangeException(
                nameof(tileId),
                "Ultima I world tile IDs must be 0-15.");
        }

        int tileIndex =
            y * MapWidth + x;

        int byteIndex =
            tileIndex / 2;

        byte packed =
            fileData_[byteIndex];

        if ((tileIndex & 1) == 0)
        {
            // Replace low nibble.
            packed =
                (byte)(
                    (packed & 0xF0) |
                    tileId);
        }
        else
        {
            // Replace high nibble.
            packed =
                (byte)(
                    (packed & 0x0F) |
                    (tileId << 4));
        }

        fileData_[byteIndex] =
            packed;
    }

    public byte[] ToArray()
    {
        return (byte[])fileData_.Clone();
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