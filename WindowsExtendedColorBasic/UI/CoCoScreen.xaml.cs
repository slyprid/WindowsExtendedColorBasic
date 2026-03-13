using Microsoft.UI.Xaml.Controls;

namespace WindowsExtendedColorBasic.UI
{

    public sealed partial class CoCoScreen : UserControl
    {
        public CoCoScreen()
        {
            this.InitializeComponent();
        }

        public void WriteLine(string text)
        {
            Screen.Text += text + "\n";
        }

        public void Clear()
        {
            Screen.Text = string.Empty;
        }
    }

}
