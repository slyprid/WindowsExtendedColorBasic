using System.Collections.Generic;
using WindowsExtendedColorBasic.UI;

namespace WindowsExtendedColorBasic.Core.Basic
{
    public class Interpreter
    {
        private readonly CoCoScreen _screen;
        private readonly Dictionary<string, double> _vars = new();

        public Interpreter(CoCoScreen screen)
        {
            _screen = screen;
        }

        public void Execute(string line)
        {
            var tokens = new Tokenizer(line).Tokenize();

            if (tokens.Count == 0) return;

            string cmd = tokens[0].Value;

            switch (cmd)
            {
                case "PRINT":
                    DoPrint(tokens);
                    break;

                case "LET":
                    DoLet(tokens);
                    break;

                case "CLS":
                    _screen.Clear();
                    break;

                case "PSET":
                    // placeholder – real graphics later
                    _screen.WriteLine("(PSET not yet implemented)");
                    break;

                default:
                    _screen.WriteLine($"?SYNTAX ERROR");
                    break;
            }
        }

        private void DoPrint(List<Token> tokens)
        {
            if (tokens.Count > 1)
                _screen.WriteLine(tokens[1].Value);
        }

        private void DoLet(List<Token> tokens)
        {
            if (tokens.Count < 4 || tokens[2].Value != "=")
            {
                _screen.WriteLine("?SYNTAX ERROR");
                return;
            }

            string varName = tokens[1].Value;
            double val = double.Parse(tokens[3].Value);

            _vars[varName] = val;
        }
    }
}