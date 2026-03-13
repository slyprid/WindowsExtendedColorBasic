using System.Diagnostics;

namespace WindowsExtendedColorBasic.Services
{
    public class LogService
        : ILogService
    {
        public void Write(string message)
        {
            Debug.WriteLine(message);
        }
    }
}