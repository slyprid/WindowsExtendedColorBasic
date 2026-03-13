using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WindowsExtendedColorBasic.Services;

namespace WindowsExtendedColorBasic.ViewModels
{
    public partial class MainViewModel(ILogService log) : ObservableObject
    {
        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private string _output = "";


        [RelayCommand]
        private async Task RunAsync()
        {
            IsBusy = true;

            //AppendLine($"Starting export...");
            //AppendLine($"Destination: {DestinationDirectory}");
            //AppendLine($"Platform: {SelectedPlatform}");
            //AppendLine($"Type: {SelectedType}");

            //// fake work
            //for (int i = 1; i <= 10; i++)
            //{
            //    await Task.Delay(150);
            //    Progress = i * 10;
            //    AppendLine($"Progress: {Progress}%");
            //}

            ///AppendLine("Done.");
            IsBusy = false;
        }

        private void AppendLine(string line)
        {
            log.Write(line);
            Output += line + "\r\n";
        }

    }
}
