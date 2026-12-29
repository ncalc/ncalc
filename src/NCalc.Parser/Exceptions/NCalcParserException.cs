// ReSharper disable once CheckNamespace
namespace NCalc.Exceptions;

public sealed class NCalcParserException : NCalcException
{
    /// <summary>
    /// Gets the 1-based line where parsing failed. Zero when the position is unknown.
    /// </summary>
    public int Line { get; }

    /// <summary>
    /// Gets the 1-based column where parsing failed. Zero when the position is unknown.
    /// </summary>
    public int Column { get; }

    public NCalcParserException(string message) : base(message)
    {
    }

    public NCalcParserException(string message, Exception exception) : base(message, exception)
    {
    }

    public NCalcParserException(string message, int line, int column) : base(message)
    {
        Line = line;
        Column = column;
    }

    public NCalcParserException(string message, Exception exception, int line, int column) : base(message, exception)
    {
        Line = line;
        Column = column;
    }
}
