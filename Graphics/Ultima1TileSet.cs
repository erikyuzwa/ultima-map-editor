using System.Drawing;
using System.Drawing.Imaging;

namespace ultima_map_editor.Graphics;

public sealed class Ultima1TileSet : ITileSet
{
    public const int TileWidthValue = 16;
    public const int TileHeightValue = 16;

    // MAP.BIN contains eight logical terrain values: 0-7.
    public const int EditableTileCount = 8;

    // The graphics files themselves contain 52 tiles.
    private const int SourceTileCount = 52;

    private readonly Bitmap[] tiles_ =
        new Bitmap[EditableTileCount];

    public int TileWidth => TileWidthValue;
    public int TileHeight => TileHeightValue;
    public int TileCount => EditableTileCount;

    private enum GraphicsFormat
    {
        Cga,
        Ega,
        Tandy
    }

    /*
     * MAP.BIN logical terrain value -> graphics tile index.
     *
     * 0 Water            -> 0
     * 1 Grass            -> 1
     * 2 Forest           -> 2
     * 3 Mountain         -> 3
     * 4 Castle           -> 4
     * 5 Signpost         -> 6
     * 6 Town             -> 7
     * 7 Dungeon Entrance -> 9
     */
    private static readonly int[] MapTileToGraphicsTile =
    [
        0,
        1,
        2,
        3,
        4,
        6,
        7,
        9
    ];

    public Ultima1TileSet(string filename)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filename);

        Load(filename);
    }

    public Bitmap GetTile(byte tileId)
    {
        if (tileId >= EditableTileCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(tileId),
                $"Ultima I map tile IDs must be 0-{EditableTileCount - 1}.");
        }

        return tiles_[tileId];
    }

    private void Load(string filename)
    {
        if (!File.Exists(filename))
        {
            throw new FileNotFoundException(
                "Ultima I tile graphics file was not found.",
                filename);
        }

        GraphicsFormat format =
            DetermineFormat(filename);

        byte[] data =
            File.ReadAllBytes(filename);

        ValidateFileSize(
            filename,
            data,
            format);

        for (int logicalTileId = 0;
             logicalTileId < EditableTileCount;
             logicalTileId++)
        {
            int graphicsTileId =
                MapTileToGraphicsTile[logicalTileId];

            tiles_[logicalTileId] =
                format switch
                {
                    GraphicsFormat.Cga =>
                        DecodeCgaTile(
                            data,
                            graphicsTileId),

                    GraphicsFormat.Ega =>
                        DecodeEgaTile(
                            data,
                            graphicsTileId),

                    GraphicsFormat.Tandy =>
                        DecodeTandyTile(
                            data,
                            graphicsTileId),

                    _ =>
                        throw new InvalidOperationException(
                            "Unknown Ultima I graphics format.")
                };
        }
    }

    private static GraphicsFormat DetermineFormat(
        string filename)
    {
        string name =
            Path.GetFileName(filename);

        if (name.StartsWith(
            "CGA",
            StringComparison.OrdinalIgnoreCase))
        {
            return GraphicsFormat.Cga;
        }

        if (name.StartsWith(
            "EGA",
            StringComparison.OrdinalIgnoreCase))
        {
            return GraphicsFormat.Ega;
        }

        if (name.StartsWith(
            "T1K",
            StringComparison.OrdinalIgnoreCase))
        {
            return GraphicsFormat.Tandy;
        }

        throw new InvalidDataException(
            $"Unable to determine Ultima I graphics format " +
            $"from '{name}'. Expected CGATILES.BIN, " +
            $"EGATILES.BIN, or T1KTILES.BIN.");
    }

    private static void ValidateFileSize(
        string filename,
        byte[] data,
        GraphicsFormat format)
    {
        int bytesPerTile =
            format switch
            {
                GraphicsFormat.Cga => 64,
                GraphicsFormat.Ega => 128,
                GraphicsFormat.Tandy => 128,
                _ => throw new InvalidOperationException()
            };

        int expectedSize =
            SourceTileCount * bytesPerTile;

        if (data.Length != expectedSize)
        {
            throw new InvalidDataException(
                $"{Path.GetFileName(filename)} has an unexpected size. " +
                $"Expected {expectedSize:N0} bytes, " +
                $"but found {data.Length:N0}.");
        }
    }

    // ---------------------------------------------------------
    // CGA
    // ---------------------------------------------------------

    private static Bitmap DecodeCgaTile(
        byte[] data,
        int tileIndex)
    {
        const int BytesPerRow = 4;
        const int BytesPerTile =
            TileHeightValue * BytesPerRow;

        int tileOffset =
            tileIndex * BytesPerTile;

        Bitmap bitmap =
            new(
                TileWidthValue,
                TileHeightValue,
                PixelFormat.Format32bppArgb);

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

                // Four 2-bit pixels:
                //
                // 76 54 32 10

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

    // ---------------------------------------------------------
    // EGA
    // ---------------------------------------------------------

    private static Bitmap DecodeEgaTile(
        byte[] data,
        int tileIndex)
    {
        /*
         * Ultima I EGA world tiles use row-planar data.
         *
         * Each row is:
         *
         *   BB GG RR II
         *
         * Because the tile is 16 pixels wide there are
         * two bytes for each plane:
         *
         *   Blue[2]
         *   Green[2]
         *   Red[2]
         *   Intensity[2]
         *
         * = 8 bytes per row
         * = 128 bytes per tile
         */

        const int PlaneBytesPerRow = 2;
        const int BytesPerRow =
            PlaneBytesPerRow * 4;

        const int BytesPerTile =
            TileHeightValue * BytesPerRow;

        int tileOffset =
            tileIndex * BytesPerTile;

        Bitmap bitmap =
            new(
                TileWidthValue,
                TileHeightValue,
                PixelFormat.Format32bppArgb);

        for (int y = 0;
             y < TileHeightValue;
             y++)
        {
            int rowOffset =
                tileOffset +
                y * BytesPerRow;

            int blueOffset =
                rowOffset;

            int greenOffset =
                blueOffset +
                PlaneBytesPerRow;

            int redOffset =
                greenOffset +
                PlaneBytesPerRow;

            int intensityOffset =
                redOffset +
                PlaneBytesPerRow;

            for (int byteIndex = 0;
                 byteIndex < PlaneBytesPerRow;
                 byteIndex++)
            {
                byte blue =
                    data[blueOffset + byteIndex];

                byte green =
                    data[greenOffset + byteIndex];

                byte red =
                    data[redOffset + byteIndex];

                byte intensity =
                    data[intensityOffset + byteIndex];

                for (int bit = 0;
                     bit < 8;
                     bit++)
                {
                    int mask =
                        1 << (7 - bit);

                    int colorIndex = 0;

                    if ((blue & mask) != 0)
                        colorIndex |= 0x01;

                    if ((green & mask) != 0)
                        colorIndex |= 0x02;

                    if ((red & mask) != 0)
                        colorIndex |= 0x04;

                    if ((intensity & mask) != 0)
                        colorIndex |= 0x08;

                    int x =
                        byteIndex * 8 + bit;

                    bitmap.SetPixel(
                        x,
                        y,
                        EgaPalette[colorIndex]);
                }
            }
        }

        return bitmap;
    }

    // ---------------------------------------------------------
    // Tandy 1000
    // ---------------------------------------------------------

    private static Bitmap DecodeTandyTile(
        byte[] data,
        int tileIndex)
    {
        /*
         * Tandy tiles use linear 4-bit pixels.
         *
         * High nibble = first pixel
         * Low nibble  = second pixel
         */

        const int BytesPerRow = 8;

        const int BytesPerTile =
            TileHeightValue * BytesPerRow;

        int tileOffset =
            tileIndex * BytesPerTile;

        Bitmap bitmap =
            new(
                TileWidthValue,
                TileHeightValue,
                PixelFormat.Format32bppArgb);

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

    // ---------------------------------------------------------
    // Palettes
    // ---------------------------------------------------------

    private static readonly Color[] CgaPalette =
    [
        Color.FromArgb(0x00, 0x00, 0x00),
        Color.FromArgb(0x00, 0xAA, 0xAA),
        Color.FromArgb(0xAA, 0x00, 0xAA),
        Color.FromArgb(0xAA, 0xAA, 0xAA)
    ];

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

    // ---------------------------------------------------------
    // Dispose
    // ---------------------------------------------------------

    public void Dispose()
    {
        foreach (Bitmap? bitmap in tiles_)
        {
            bitmap?.Dispose();
        }
    }
}