
using Microsoft.Graphics.Canvas;
using Microsoft.UI;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Windows.UI;


namespace WindowsExtendedColorBasic.Core.Graphics
{
    public sealed class GraphicsDevice : IGraphicsDevice
    {
        private readonly ConcurrentQueue<DrawCommand> _queue = new();
        private readonly List<DrawCommand> _scene = new(); // retained list
        private Color _clear = Colors.Black;

        public event EventHandler? FrameInvalidated;

        public void Reset()
        {
            _scene.Clear();
            _queue.Clear();
            _clear = Colors.Black;
            FrameInvalidated?.Invoke(this, EventArgs.Empty);
        }

        public void Enqueue(DrawCommand cmd)
        {
            _queue.Enqueue(cmd);
            FrameInvalidated?.Invoke(this, EventArgs.Empty);
        }

        public void Render(CanvasDrawingSession ds, float width, float height)
        {
            // Apply queued commands to retained scene
            while (_queue.TryDequeue(out var cmd))
            {
                if (cmd is ClearCommand cc)
                {
                    _scene.Clear();
                    _clear = cc.Color;
                }
                else
                {
                    _scene.Add(cmd);
                }
            }

            ds.Clear(_clear);

            foreach (var cmd in _scene)
            {
                switch (cmd)
                {
                    case LineCommand l:
                        ds.DrawLine(l.X1, l.Y1, l.X2, l.Y2, l.Color, l.Stroke);
                        break;
                    case PixelCommand p:
                        ds.DrawRectangle(p.X, p.Y, 1, 1, p.Color, 1);
                        break;
                    case CircleCommand c:
                        ds.DrawCircle(c.X, c.Y, c.Radius, c.Color, c.Stroke);
                        break;
                }
            }
        }
    }

}