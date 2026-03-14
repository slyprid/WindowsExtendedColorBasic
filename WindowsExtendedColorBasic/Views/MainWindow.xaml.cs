using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace WindowsExtendedColorBasic.Views
{
    public sealed partial class MainWindow : Window
    {
        public static DispatcherQueue? DQ { get; private set; }

        public MainWindow()
        {
            InitializeComponent();
            RootFrame.Navigate(typeof(MainPage));

            DQ = DispatcherQueue.GetForCurrentThread();
        }
    }
}
