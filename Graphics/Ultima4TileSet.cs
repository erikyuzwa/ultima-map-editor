using System.Drawing;
using System.Drawing.Imaging;

namespace ultima_map_editor.Graphics;

public sealed class Ultima4TileSet : ITileSet
{
    public const int TileCountValue = 256;
    public const int TileWidthValue = 16;
    public const int TileHeightValue = 16;

    public int TileWidth => 16;
    public int TileHeight => 16;
    public int TileCount => 256;

    private const int BytesPerRow = 8;
    private const int BytesPerTile =
        TileHeightValue * BytesPerRow;

    private readonly Bitmap[] tiles_ =
        new Bitmap[TileCountValue];

    public Ultima4TileSet(string filename)
    {
        Load(filename);
    }

    public Bitmap GetTile(byte tileId)
    {
        return tiles_[tileId];
    }

    private void Load(string filename)
    {
        byte[] data = File.ReadAllBytes(filename);

        int expectedSize =
            TileCount * BytesPerTile;

        if (data.Length != expectedSize)
        {
            throw new InvalidDataException(
                $"SHAPES.EGA should be {expectedSize:N0} bytes, " +
                $"but this file contains {data.Length:N0} bytes.");
        }

        for (int tileIndex = 0;
             tileIndex < TileCount;
             tileIndex++)
        {
            tiles_[tileIndex] =
                DecodeTile(data, tileIndex);
        }
    }

    private static Bitmap DecodeTile(
        byte[] data,
        int tileIndex)
    {
        Bitmap bitmap = new(
            TileWidthValue,
            TileHeightValue,
            PixelFormat.Format32bppArgb);

        int tileOffset =
            tileIndex * BytesPerTile;

        for (int y = 0; y < TileHeightValue; y++)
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

                int leftColor =
                    (packed >> 4) & 0x0F;

                int rightColor =
                    packed & 0x0F;

                int x =
                    byteX * 2;

                bitmap.SetPixel(
                    x,
                    y,
                    EgaPalette[leftColor]);

                bitmap.SetPixel(
                    x + 1,
                    y,
                    EgaPalette[rightColor]);
            }
        }

        return bitmap;
    }

    private static readonly Color[] EgaPalette =
    [
        Color.FromArgb(0x00, 0x00, 0x00), // 0 black
        Color.FromArgb(0x00, 0x00, 0xAA), // 1 blue
        Color.FromArgb(0x00, 0xAA, 0x00), // 2 green
        Color.FromArgb(0x00, 0xAA, 0xAA), // 3 cyan
        Color.FromArgb(0xAA, 0x00, 0x00), // 4 red
        Color.FromArgb(0xAA, 0x00, 0xAA), // 5 magenta
        Color.FromArgb(0xAA, 0x55, 0x00), // 6 brown
        Color.FromArgb(0xAA, 0xAA, 0xAA), // 7 light gray

        Color.FromArgb(0x55, 0x55, 0x55), // 8 dark gray
        Color.FromArgb(0x55, 0x55, 0xFF), // 9 bright blue
        Color.FromArgb(0x55, 0xFF, 0x55), // A bright green
        Color.FromArgb(0x55, 0xFF, 0xFF), // B bright cyan
        Color.FromArgb(0xFF, 0x55, 0x55), // C bright red
        Color.FromArgb(0xFF, 0x55, 0xFF), // D bright magenta
        Color.FromArgb(0xFF, 0xFF, 0x55), // E yellow
        Color.FromArgb(0xFF, 0xFF, 0xFF)  // F white
    ];

    public void Dispose()
    {
        foreach (Bitmap? bitmap in tiles_)
        {
            bitmap?.Dispose();
        }
    }
}