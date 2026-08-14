namespace ultima_map_editor.Maps;

public static class Ultima4WorldMapFile
{
    public const int ExpectedFileSize =
        WorldMap.MapWidth * WorldMap.MapHeight;

    public static WorldMap Load(string filename)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filename);

        byte[] data = File.ReadAllBytes(filename);

        if (data.Length != ExpectedFileSize)
        {
            throw new InvalidDataException(
                $"The selected file is {data.Length:N0} bytes. " +
                $"WORLD.MAP should be {ExpectedFileSize:N0} bytes.");
        }

        return new WorldMap(data);
    }

    public static void Save(
    WorldMap worldMap,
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