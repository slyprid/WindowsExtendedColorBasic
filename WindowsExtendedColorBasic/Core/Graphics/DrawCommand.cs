namespace WindowsExtendedColorBasic.Core.Graphics
{

    public abstract record DrawCommand;

    public sealed record ClearCommand(Windows.UI.Color Color) : DrawCommand;
    public sealed record LineCommand(float X1, float Y1, float X2, float Y2, Windows.UI.Color Color, float Stroke = 2) : DrawCommand;
    public sealed record PixelCommand(float X, float Y, Windows.UI.Color Color) : DrawCommand;
    public sealed record CircleCommand(float X, float Y, float Radius, Windows.UI.Color Color, float Stroke = 2) : DrawCommand;

}