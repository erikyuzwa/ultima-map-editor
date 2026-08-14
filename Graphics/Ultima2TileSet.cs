using System.Drawing;
using System.Drawing.Imaging;

namespace ultima_map_editor.Graphics;

public sealed class Ultima2TileSet : ITileSet
{
    public const int TileCountValue = 64;
    public const int TileWidthValue = 16;
    public const int TileHeightValue = 16;

    // FreeBASIC reference uses Seek 31811.
    // FileStream offsets are zero-based.
    private const int TileDataOffset = 31810;

    private const int BytesPerRow = 4;
    private const int PixelDataBytesPerTile =
        TileHeightValue * BytesPerRow; // 64

    // The documented data includes 2 bytes
    // following each tile.
    private const int TileRecordSize = 66;

    private readonly Bitmap[] tiles_ =
        new Bitmap[TileCountValue];

    public int TileWidth => TileWidthValue;
    public int TileHeight => TileHeightValue;
    public int TileCount => TileCountValue;

    public Ultima2TileSet(string filename)
    {
        Load(filename);
    }

    public Bitmap GetTile(byte tileId)
    {
        if (tileId >= TileCountValue)
            throw new ArgumentOutOfRangeException(nameof(tileId));

        return tiles_[tileId];
    }

    private void Load(string filename)
    {
        byte[] data =
            File.ReadAllBytes(filename);

        int requiredLength =
            TileDataOffset +
            TileCountValue * TileRecordSize;

        if (data.Length < requiredLength)
        {
            throw new InvalidDataException(
                "ULTIMAII.EXE is too small to contain " +
                "the expected Ultima II tile graphics.");
        }

        for (int tileId = 0;
             tileId < TileCountValue;
             tileId++)
        {
            tiles_[tileId] =
                DecodeTile(data, tileId);
        }
    }

    private static Bitmap DecodeTile(
        byte[] data,
        int tileId)
    {
        Bitmap bitmap =
            new(
                TileWidthValue,
                TileHeightValue,
                PixelFormat.Format32bppArgb);

        int tileOffset =
            TileDataOffset +
            tileId * TileRecordSize;

        for (int y = 0;
             y < TileHeightValue;
             y++)
        {
            int rowOffset =
                tileOffset +
                y * BytesPerRow;

            for (int byteX = 0;
                 byteX < BytesPerRow;
                 byteX++)
            {
                byte packed =
                    data[rowOffset + byteX];

                for (int pixel = 0;
                     pixel < 4;
                     pixel++)
                {
                    int shift =
                        6 - pixel * 2;

                    int colorIndex =
                        (packed >> shift) & 0x03;

                    int x =
                        byteX * 4 + pixel;

                    bitmap.SetPixel(
                        x,
                        y,
                        CgaPalette[colorIndex]);
                }
            }
        }

        return bitmap;
    }

    private static readonly Color[] CgaPalette =
    [
        Color.Black,
        Color.Cyan,
        Color.Magenta,
        Color.LightGray
    ];

    public void Dispose()
    {
        foreach (Bitmap? tile in tiles_)
            tile?.Dispose();
    }
}