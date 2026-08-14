namespace ultima_map_editor.Maps;

public static class Ultima4WorldMapFile
{
    public const int ExpectedFileSize =
        Ultima4WorldMap.MapWidth * Ultima4WorldMap.MapHeight;

    public static Ultima4WorldMap Load(string filename)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filename);

        byte[] data = File.ReadAllBytes(filename);

        if (data.Length != ExpectedFileSize)
        {
            throw new InvalidDataException(
                $"The selected file is {data.Length:N0} bytes. " +
                $"WORLD.MAP should be {ExpectedFileSize:N0} bytes.");
        }

        return new Ultima4WorldMap(data);
    }

    public static void Save(
    Ultima4WorldMap worldMap,
    string filename)
    {
        ArgumentNullException.ThrowIfNull(worldMap);

        ArgumentException.ThrowIfNullOrWhiteSpace(
            filename);

        File.WriteAllBytes(
            filename,
            worldMap.ToArray());
    }
}