using Microsoft.Graphics.Canvas;
using System;

namespace WindowsExtendedColorBasic.Core.Graphics
{
    public interface IGraphicsDevice
    {
        event EventHandler? FrameInvalidated;

        void Reset();
        void Enqueue(DrawCommand cmd);

        // Called by the View (Canvas_Draw)
        void Render(CanvasDrawingSession ds, float width, float height);
    }

}