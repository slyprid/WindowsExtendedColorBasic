using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace WindowsExtendedColorBasic.Core.Basic
{
    public static class Parser
    {
        private static readonly Regex LineRegex = new(@"^\s*(\d+)\s+(.*)$", RegexOptions.Compiled);

        public static SortedDictionary<int, IStatement> ParseProgram(string src)
        {
            var dict = new SortedDictionary<int, IStatement>();
            var lines = src.Replace("\r\n", "\n").Split('\n');

            foreach (var raw in lines)
            {
                var line = raw.TrimEnd();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var m = LineRegex.Match(line);
                if (!m.Success) throw new Exception("Expected line number at start.");

                int num = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
                string code = m.Groups[2].Value.Trim();

                dict[num] = ParseStatement(code);
            }

            return dict;
        }

        public static IStatement ParseStatement(string code)
        {
            // Simple split by spaces (good enough to start)
            var upper = code.Trim();
            var tokens = Tokenize(upper);

            if (tokens.Count == 0) return new EndStatement();

            string head = tokens[0].ToUpperInvariant();

            // PRINT
            if (head == "PRINT" || head == "?")
            {
                var exprText = code.Substring(code.IndexOf(tokens[0], StringComparison.Ordinal) + tokens[0].Length).Trim();
                return new PrintStatement(Expression.Parse(exprText));
            }

            // END
            if (head == "END" || head == "STOP")
                return new EndStatement();

            // GOTO
            if (head == "GOTO")
                return new GotoStatement(int.Parse(tokens[1], CultureInfo.InvariantCulture));

            // IF <expr> THEN <line>
            if (head == "IF")
            {
                var thenIndex = tokens.FindIndex(t => t.Equals("THEN", StringComparison.OrdinalIgnoreCase));
                if (thenIndex < 0) throw new Exception("IF missing THEN");
                var condText = string.Join(" ", tokens.Skip(1).Take(thenIndex - 1));
                var target = int.Parse(tokens[thenIndex + 1], CultureInfo.InvariantCulture);
                return new IfThenStatement(Expression.Parse(condText), target);
            }

            // FOR I=1 TO 10
            if (head == "FOR")
            {
                // FOR <var>=<start> TO <end>
                var eqIndex = code.IndexOf('=');
                if (eqIndex < 0) throw new Exception("FOR missing =");
                var varName = tokens[1];
                var toIndex = tokens.FindIndex(t => t.Equals("TO", StringComparison.OrdinalIgnoreCase));
                if (toIndex < 0) throw new Exception("FOR missing TO");

                var startText = string.Join(" ", tokens.Skip(2)).Split("TO", StringSplitOptions.RemoveEmptyEntries)[0].Trim();
                var endText = string.Join(" ", tokens.Skip(toIndex + 1));

                return new ForStatement(varName, Expression.Parse(startText), Expression.Parse(endText));
            }

            // NEXT I
            if (head == "NEXT")
                return new NextStatement(tokens.Count > 1 ? tokens[1] : "");

            // Graphics
            if (head == "CLS") return new ClsStatement();
            if (head == "COLOR") return new ColorStatement(int.Parse(tokens[1], CultureInfo.InvariantCulture));

            if (head == "PSET")
            {
                var args = ParseCsvArgs(code, "PSET");
                return new PSetStatement(args[0], args[1]);
            }

            if (head == "LINE")
            {
                var args = ParseCsvArgs(code, "LINE");
                return new LineStatement(args[0], args[1], args[2], args[3]);
            }

            if (head == "CIRCLE")
            {
                var args = ParseCsvArgs(code, "CIRCLE");
                return new CircleStatement(args[0], args[1], args[2]);
            }

            // LET or implicit assignment: A=expr
            if (head == "LET" || code.Contains('='))
            {
                string assignment = head == "LET" ? code.Substring(3).Trim() : code.Trim();
                var parts = assignment.Split('=', 2);
                var name = parts[0].Trim();
                var expr = Expression.Parse(parts[1].Trim());
                return new LetStatement(name, expr);
            }

            throw new Exception($"Unknown statement: {code}");
        }

        private static List<string> Tokenize(string code)
            => Regex.Matches(code, "\"[^\"]*\"|[^\\s]+").Select(m => m.Value).ToList();

        private static float[] ParseCsvArgs(string code, string keyword)
        {
            var i = code.IndexOf(keyword, StringComparison.OrdinalIgnoreCase);
            var rest = code.Substring(i + keyword.Length).Trim();
            var parts = rest.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            return parts.Select(p => float.Parse(p, CultureInfo.InvariantCulture)).ToArray();
        }
    }

}