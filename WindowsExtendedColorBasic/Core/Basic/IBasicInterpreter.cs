using System.Threading;
using System.Threading.Tasks;

namespace WindowsExtendedColorBasic.Core.Basic
{
    public interface IBasicInterpreter
    {
        Task RunAsync(string source, CancellationToken ct);
    }

}