using System.Collections.Generic;

namespace WindowsExtendedColorBasic.Core.Basic
{
    public enum TokenType
    {
        Number,
        Identifier,
        String,
        Keyword,
        Symbol,
        EOL
    }

    public class Token
    {
        public TokenType Type;
        public string Value;

        public Token(TokenType t, string v)
        {
            Type = t;
            Value = v;
        }
    }

    public class Tokenizer
    {
        private readonly string _src;
        private int _pos;

        public Tokenizer(string src) => _src = src;

        public List<Token> Tokenize()
        {
            var tokens = new List<Token>();

            while (_pos < _src.Length)
            {
                char c = _src[_pos];

                if (char.IsWhiteSpace(c)) { _pos++; continue; }

                if (char.IsDigit(c))
                {
                    string num = "";
                    while (_pos < _src.Length && char.IsDigit(_src[_pos]))
                        num += _src[_pos++];
                    tokens.Add(new Token(TokenType.Number, num));
                    continue;
                }

                if (char.IsLetter(c))
                {
                    string id = "";
                    while (_pos < _src.Length && char.IsLetter(_src[_pos]))
                        id += _src[_pos++];

                    tokens.Add(new Token(TokenType.Identifier, id.ToUpper()));
                    continue;
                }

                if (c == '"')
                {
                    _pos++;
                    string str = "";
                    while (_pos < _src.Length && _src[_pos] != '"')
                        str += _src[_pos++];
                    _pos++;
                    tokens.Add(new Token(TokenType.String, str));
                    continue;
                }

                tokens.Add(new Token(TokenType.Symbol, c.ToString()));
                _pos++;
            }

            tokens.Add(new Token(TokenType.EOL, ""));
            return tokens;
        }
    }
}