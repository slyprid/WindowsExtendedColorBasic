using System;
using System.Collections.Generic;
using System.Linq;
using Windows.UI;

namespace WindowsExtendedColorBasic.Core.Basic
{

    public sealed class RuntimeState
    {
        private readonly List<int> _lines;
        private readonly SortedDictionary<int, IStatement> _program;
        private int _ip;

        public Dictionary<string, double> Vars { get; } = new(StringComparer.OrdinalIgnoreCase);
        public Color PenColor { get; set; } = Color.FromArgb(255, 255, 255, 255);

        private readonly Stack<ForFrame> _for = new();

        public RuntimeState(SortedDictionary<int, IStatement> program)
        {
            _program = program;
            _lines = program.Keys.ToList();
            _ip = 0;
        }

        public bool HasLine => _ip >= 0 && _ip < _lines.Count;

        public (int lineNumber, IStatement stmt) Current
            => (_lines[_ip], _program[_lines[_ip]]);

        public void Next() => _ip++;
        public void Stop() => _ip = int.MaxValue;

        public void Goto(int line)
        {
            var idx = _lines.BinarySearch(line);
            if (idx < 0) throw new Exception($"Undefined line {line}");
            _ip = idx;
        }

        public double Eval(Expression e) => e.Evaluate(Vars);

        public void BeginFor(ForStatement f)
        {
            var start = Eval(f.Start);
            var end = Eval(f.End);

            Vars[f.VarName] = start;
            _for.Push(new ForFrame(f.VarName, end, _ip));
        }

        public bool EndFor(string name)
        {
            if (_for.Count == 0) throw new Exception("NEXT without FOR");

            var top = _for.Peek();
            if (!string.IsNullOrEmpty(name) && !name.Equals(top.VarName, StringComparison.OrdinalIgnoreCase))
                throw new Exception($"NEXT {name} does not match FOR {top.VarName}");

            var cur = Vars.TryGetValue(top.VarName, out var v) ? v : 0;
            cur += 1;
            Vars[top.VarName] = cur;

            if (cur <= top.EndValue)
            {
                _ip = top.ForLineIndex + 1; // loop back to line after FOR
                return true; // we changed IP
            }
            else
            {
                _for.Pop();
                return false;
            }
        }

        private sealed record ForFrame(string VarName, double EndValue, int ForLineIndex);
    }

}