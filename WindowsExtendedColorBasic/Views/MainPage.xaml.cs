using Microsoft.UI.Xaml.Controls;
using WindowsExtendedColorBasic.ViewModels;

namespace WindowsExtendedColorBasic.Views
{
    public sealed partial class MainPage : Page
    {
        public MainViewModel ViewModel { get; }

        public MainPage()
        {
            InitializeComponent();
            ViewModel = App.GetService<MainViewModel>();
        }
    }
}
