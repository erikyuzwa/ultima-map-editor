namespace ultima_map_editor.Controls;

public sealed class MapPanel : Panel
{
    public MapPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        TabStop = true;

        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.Selectable,
            true);

        MouseEnter += (_, _) => Focus();
    }
}