using System.Drawing;
using System.Drawing.Imaging;
using ultima_map_editor.Graphics;

namespace Ultima4MapEditor.Graphics;

public sealed class Ultima3TileSet : ITileSet
{
    public const int TileCountValue = 0x50;
    public const int TileWidthValue = 16;
    public const int TileHeightValue = 16;

    private const int BytesPerTile = 0x40;
    private const int BytesPerPlane = 0x20;
    private const int BytesPerRow = 4;

    private readonly Bitmap[] tiles_ =
        new Bitmap[TileCountValue];

    public int TileWidth => TileWidthValue;
    public int TileHeight => TileHeightValue;
    public int TileCount => TileCountValue;

    public Ultima3TileSet(string filename)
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

        int expectedSize =
            TileCountValue * BytesPerTile;

        if (data.Length < expectedSize)
        {
            throw new InvalidDataException(
                $"SHAPES.ULT is too small. " +
                $"Expected at least {expectedSize:N0} bytes.");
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
            tileId * BytesPerTile;

        for (int y = 0;
             y < TileHeightValue;
             y++)
        {
            // Even rows are in the first plane,
            // odd rows are in the second.
            int planeOffset =
                (y % 2 == 0)
                    ? 0
                    : BytesPerPlane;

            int rowWithinPlane =
                y / 2;

            int rowOffset =
                tileOffset +
                planeOffset +
                rowWithinPlane * BytesPerRow;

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
        Color.White
    ];

    public void Dispose()
    {
        foreach (Bitmap? bitmap in tiles_)
            bitmap?.Dispose();
    }
}