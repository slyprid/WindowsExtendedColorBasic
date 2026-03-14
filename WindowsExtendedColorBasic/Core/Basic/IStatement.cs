using System.Linq.Expressions;

namespace WindowsExtendedColorBasic.Core.Basic
{
    public interface IStatement { }

    public sealed record PrintStatement(Expression Expression) : IStatement;
    public sealed record LetStatement(string Name, Expression Expression) : IStatement;
    public sealed record IfThenStatement(Expression Condition, int TargetLine) : IStatement;
    public sealed record GotoStatement(int TargetLine) : IStatement;
    public sealed record EndStatement() : IStatement;

    public sealed record ForStatement(string VarName, Expression Start, Expression End) : IStatement;
    public sealed record NextStatement(string VarName) : IStatement;

    // Graphics
    public sealed record ClsStatement() : IStatement;
    public sealed record ColorStatement(int ColorIndex) : IStatement;
    public sealed record PSetStatement(float X, float Y) : IStatement;
    public sealed record LineStatement(float X1, float Y1, float X2, float Y2) : IStatement;
    public sealed record CircleStatement(float X, float Y, float Radius) : IStatement;

}