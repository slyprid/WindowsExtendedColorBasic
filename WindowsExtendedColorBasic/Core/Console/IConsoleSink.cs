using System;

namespace WindowsExtendedColorBasic.Core.Console
{
    public interface IConsoleSink
    {
        event EventHandler? Updated;
        void Write(string text);
        void WriteLine(string line);
        void Clear();
        string GetText();
    }

}