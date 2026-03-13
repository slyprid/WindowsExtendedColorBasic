using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using WindowsExtendedColorBasic.Basic;
using WindowsExtendedColorBasic.ViewModels;

namespace WindowsExtendedColorBasic.Views
{
    public sealed partial class MainPage : Page
    {
        public MainViewModel ViewModel { get; }

        private Interpreter _interpreter;

        public MainPage()
        {
            InitializeComponent();
            ViewModel = App.GetService<MainViewModel>();
            _interpreter = new Interpreter(Screen);
        }


        private void Input_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Enter)
            {
                string code = Input.Text;
                Screen.WriteLine($"> {code}");
                _interpreter.Execute(code);
                Input.Text = "";
            }
        }

    }
}
