namespace ultima_map_editor.Editing;

public readonly record struct TileEdit(
    int X,
    int Y,
    byte OldTileId,
    byte NewTileId);