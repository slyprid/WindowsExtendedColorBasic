using System;
using System.Text;
using WindowsExtendedColorBasic.Views;

namespace WindowsExtendedColorBasic.Core.Console
{
    public sealed class ConsoleBuffer : IConsoleSink
    {
        private readonly StringBuilder _sb = new();
        public event EventHandler? Updated;

        public void Write(string text)
        {
            MainWindow.DQ.TryEnqueue(() =>
            {
                _sb.Append(text);
                Updated?.Invoke(this, EventArgs.Empty);
            });
        }

        public void WriteLine(string line)
        {
            MainWindow.DQ.TryEnqueue(() =>
            {
                _sb.AppendLine(line);
                Updated?.Invoke(this, EventArgs.Empty);
            });
        }

        public void Clear()
        {
            MainWindow.DQ.TryEnqueue(() =>
            {
                _sb.Clear();
                Updated?.Invoke(this, EventArgs.Empty);
            });
        }

        public string GetText() => _sb.ToString();
    }

}