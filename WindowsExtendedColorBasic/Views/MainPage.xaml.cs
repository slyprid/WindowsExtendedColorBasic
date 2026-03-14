using Microsoft.Graphics.Canvas.UI.Xaml;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;
using WindowsExtendedColorBasic.Core.Graphics;
using WindowsExtendedColorBasic.ViewModels;

namespace WindowsExtendedColorBasic.Views
{
    public sealed partial class MainPage : Page
    {
        private readonly MainViewModel _vm;
        private readonly IGraphicsDevice _gfx;
        
        public MainPage()
        {
            InitializeComponent();

            _vm = App.GetService<MainViewModel>();
            _gfx = App.GetService<IGraphicsDevice>();
            DataContext = _vm;

            _gfx.FrameInvalidated += (_, _) => Canvas.Invalidate();
        }

        private void Canvas_Draw(CanvasControl sender, CanvasDrawEventArgs args)
        {
            _gfx.Render(args.DrawingSession, (float)sender.ActualWidth, (float)sender.ActualHeight);
        }
    }
}
