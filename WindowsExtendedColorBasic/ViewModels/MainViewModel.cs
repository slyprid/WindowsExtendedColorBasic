using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading;
using System.Threading.Tasks;
using WindowsExtendedColorBasic.Core.Basic;
using WindowsExtendedColorBasic.Core.Console;
using WindowsExtendedColorBasic.Services;

namespace WindowsExtendedColorBasic.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {

        private readonly IBasicInterpreter _interpreter;
        private readonly IConsoleSink _console;

        private bool CanRun() => _cts is null;
        private bool CanStop() => _cts is not null;
        private CancellationTokenSource? _cts;

        [ObservableProperty]
        private string sourceText = "10 CLS\r\n"
            + "20 COLOR 4\r\n"
            + "30 LINE 10,10,310,10\r\n"
            + "40 CIRCLE 160,90,50\r\n"
            + "50 PRINT \"HELLO FROM BASIC\"\r\n"
            + "60 END";

        [ObservableProperty] private string outputText = "";
        [ObservableProperty] private string status = "Ready";

        public MainViewModel(IBasicInterpreter interpreter, IConsoleSink console)
        {
            _interpreter = interpreter;
            _console = console;

            _console.Updated += (_, _) => OutputText = _console.GetText();
        }

        [RelayCommand(CanExecute = nameof(CanRun))]
        private async Task Run()
        {
            Status = "Running…";
            _console.Clear();
            _cts = new CancellationTokenSource();

            try
            {
                await _interpreter.RunAsync(SourceText, _cts.Token);
                Status = "Done";
            }
            catch (OperationCanceledException)
            {
                Status = "Stopped";
            }
            catch (System.Exception ex)
            {
                _console.WriteLine($"?ERROR: {ex.Message}");
                Status = "Error";
            }
            finally
            {
                _cts?.Dispose();
                _cts = null;
                RunCommand.NotifyCanExecuteChanged();
                StopCommand.NotifyCanExecuteChanged();
            }
        }


        [RelayCommand(CanExecute = nameof(CanStop))]
        private void Stop()
        {
            _cts?.Cancel();
        }


    }
}
