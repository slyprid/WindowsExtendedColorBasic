
using Microsoft.UI;
using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Windows.UI;
using WindowsExtendedColorBasic.Core.Console;
using WindowsExtendedColorBasic.Core.Graphics;

namespace WindowsExtendedColorBasic.Core.Basic
{

    public sealed class BasicInterpreter : IBasicInterpreter
    {
        private readonly IConsoleSink _console;
        private readonly IGraphicsDevice _gfx;

        public BasicInterpreter(IConsoleSink console, IGraphicsDevice gfx)
        {
            _console = console;
            _gfx = gfx;
        }

        public Task RunAsync(string source, CancellationToken ct)
            => Task.Run(() => RunInternal(source, ct), ct);

        private void RunInternal(string source, CancellationToken ct)
        {
            _gfx.Reset();

            var program = Parser.ParseProgram(source);
            var runtime = new RuntimeState(program);

            while (runtime.HasLine)
            {
                ct.ThrowIfCancellationRequested();

                var (lineNumber, stmt) = runtime.Current;
                try
                {
                    Execute(stmt, runtime, ct);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Line {lineNumber}: {ex.Message}", ex);
                }
            }
        }

        private void Execute(IStatement stmt, RuntimeState rt, CancellationToken ct)
        {
            switch (stmt)
            {
                case PrintStatement p:
                    var val = rt.Eval(p.Expression);
                    _console.WriteLine(val.ToString(CultureInfo.InvariantCulture));
                    rt.Next();
                    break;

                case LetStatement l:
                    rt.Vars[l.Name] = rt.Eval(l.Expression);
                    rt.Next();
                    break;

                case GotoStatement g:
                    rt.Goto(g.TargetLine);
                    break;

                case IfThenStatement it:
                    var cond = rt.Eval(it.Condition);
                    if (cond != 0) rt.Goto(it.TargetLine);
                    else rt.Next();
                    break;

                case EndStatement:
                    rt.Stop();
                    break;

                case ForStatement f:
                    rt.BeginFor(f);
                    rt.Next();
                    break;

                case NextStatement n:
                    if (!rt.EndFor(n.VarName))
                        rt.Next();
                    break;

                // --- Graphics subset ---
                case ClsStatement:
                    _gfx.Enqueue(new ClearCommand(Colors.Black));
                    rt.Next();
                    break;

                case ColorStatement cs:
                    rt.PenColor = MapColor(cs.ColorIndex);
                    rt.Next();
                    break;

                case PSetStatement ps:
                    _gfx.Enqueue(new PixelCommand(ps.X, ps.Y, rt.PenColor));
                    rt.Next();
                    break;

                case LineStatement ls:
                    _gfx.Enqueue(new LineCommand(ls.X1, ls.Y1, ls.X2, ls.Y2, rt.PenColor));
                    rt.Next();
                    break;

                case CircleStatement c:
                    _gfx.Enqueue(new CircleCommand(c.X, c.Y, c.Radius, rt.PenColor));
                    rt.Next();
                    break;

                default:
                    throw new NotSupportedException($"Unsupported statement: {stmt.GetType().Name}");
            }
        }

        // CoCo-ish palette feel (not ROM-accurate).
        private static Color MapColor(int idx) => idx switch
        {
            0 => Colors.Black,
            1 => Colors.Green,
            2 => Colors.Yellow,
            3 => Colors.Blue,
            4 => Colors.Red,
            5 => Colors.Brown,
            6 => Colors.Magenta,
            7 => Colors.Orange,
            8 => Colors.White,
            _ => Colors.White
        };
    }

}