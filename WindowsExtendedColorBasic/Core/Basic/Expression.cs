using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace WindowsExtendedColorBasic.Core.Basic
{

    public sealed class Expression
    {
        private readonly string _text;
        private Expression(string text) => _text = text;

        public static Expression Parse(string text) => new(text);

        public double Evaluate(Dictionary<string, double> vars)
        {
            var tokens = Tokenize(_text);
            var rpn = ToRpn(tokens);
            var stack = new Stack<double>();

            foreach (var t in rpn)
            {
                if (double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out var num))
                {
                    stack.Push(num);
                }
                else if (IsIdentifier(t))
                {
                    stack.Push(vars.TryGetValue(t, out var v) ? v : 0);
                }
                else
                {
                    var b = stack.Pop();
                    var a = stack.Pop();
                    stack.Push(t switch
                    {
                        "+" => a + b,
                        "-" => a - b,
                        "*" => a * b,
                        "/" => a / b,
                        _ => throw new Exception($"Bad operator {t}")
                    });
                }
            }
            return stack.Count == 0 ? 0 : stack.Pop();
        }

        private static List<string> Tokenize(string s)
        {
            s = s.Trim();
            if (s.StartsWith("\"") && s.EndsWith("\""))
            {
                // If you want string expressions later, this is where to extend.
                // For now, treat quoted text as 0 in numeric contexts.
                return new List<string> { "0" };
            }

            var matches = Regex.Matches(s, @"[A-Za-z_][A-Za-z0-9_]*|\d+(\.\d+)?|[()+\-*/]");
            return matches.Select(m => m.Value).ToList();
        }

        private static bool IsIdentifier(string s) => Regex.IsMatch(s, @"^[A-Za-z_][A-Za-z0-9_]*$");

        private static int Prec(string op) => op is "*" or "/" ? 2 : op is "+" or "-" ? 1 : 0;

        private static List<string> ToRpn(List<string> tokens)
        {
            var output = new List<string>();
            var ops = new Stack<string>();

            foreach (var t in tokens)
            {
                if (double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out _) || IsIdentifier(t))
                {
                    output.Add(t);
                }
                else if (t == "(")
                {
                    ops.Push(t);
                }
                else if (t == ")")
                {
                    while (ops.Count > 0 && ops.Peek() != "(") output.Add(ops.Pop());
                    if (ops.Count == 0) throw new Exception("Mismatched parentheses");
                    ops.Pop();
                }
                else
                {
                    while (ops.Count > 0 && Prec(ops.Peek()) >= Prec(t)) output.Add(ops.Pop());
                    ops.Push(t);
                }
            }

            while (ops.Count > 0)
            {
                var op = ops.Pop();
                if (op is "(" or ")") throw new Exception("Mismatched parentheses");
                output.Add(op);
            }
            return output;
        }

        public override string ToString() => _text;
    }

}