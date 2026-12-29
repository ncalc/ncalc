using System.Text;
using NCalc.Exceptions;

#if PARLOT_FLUENT
namespace NCalc.Benchmarks;

internal static partial class FluentExpressionParser
#else
namespace NCalc;

public static partial class LogicalExpressionParser
#endif
{
    private static readonly LogicalExpression True = new ValueExpression(true);
    private static readonly LogicalExpression False = new ValueExpression(false);

    private const double MinDecDouble = (double)decimal.MinValue;
    private const double MaxDecDouble = (double)decimal.MaxValue;

    private static LogicalExpression ParseSingleQuotedString(ReadOnlySpan<char> span, bool allowCharValues)
    {
        return allowCharValues && span.Length == 1
            ? new ValueExpression(span[0])
            : new ValueExpression(span.ToString());
    }

    private static LogicalExpression ParseDoubleQuotedString(ReadOnlySpan<char> span)
    {
        return new ValueExpression(span.ToString());
    }

    private static LogicalExpression CreateValueExpression(int value) => new ValueExpression(value);
    private static LogicalExpression CreateValueExpression(long value) => new ValueExpression(value);
    private static LogicalExpression CreateValueExpression(decimal value) => new ValueExpression(value);
    private static LogicalExpression CreateValueExpression(double value) => new ValueExpression(value);
    private static LogicalExpression CreateValueExpression(string value) => new ValueExpression(value);

    private static LogicalExpression ParseBasedInteger(long value)
    {
        return value is > int.MaxValue or < int.MinValue
            ? new ValueExpression(value)
            : new ValueExpression((int)value);
    }

    private static LogicalExpression ParseDecimalFallback(double value)
    {
        return value switch
        {
            > MaxDecDouble => new ValueExpression(double.PositiveInfinity),
            < MinDecDouble => new ValueExpression(double.NegativeInfinity),
            _ => new ValueExpression((decimal)value)
        };
    }

    private static LogicalExpression ParseGuid(ReadOnlySpan<char> value)
    {
        return new ValueExpression(Guid.Parse(value));
    }

    private static LogicalExpression ParseDate(ReadOnlySpan<char> first, ReadOnlySpan<char> second, ReadOnlySpan<char> third, CultureInfo culture)
    {
        var separator = culture.DateTimeFormat.DateSeparator;

#if NET6_0_OR_GREATER
        var value = $"{first}{separator}{second}{separator}{third}";
#else
        var value = $"{first.ToString()}{separator}{second.ToString()}{separator}{third.ToString()}";
#endif

        if (DateTime.TryParse(value, culture, DateTimeStyles.None, out var result))
            return new ValueExpression(result);

        throw new FormatException("Invalid DateTime format.");
    }

    private static LogicalExpression ParseTime(ReadOnlySpan<char> hour, ReadOnlySpan<char> minute, ReadOnlySpan<char> second, ReadOnlySpan<char> fraction, CultureInfo culture)
    {
        var timeSeparator = culture.DateTimeFormat.TimeSeparator;
        var decSeparator = fraction.IsEmpty ? string.Empty : culture.NumberFormat.NumberDecimalSeparator;

#if NET6_0_OR_GREATER
        var value = $"{hour}{timeSeparator}{minute}{timeSeparator}{second}{decSeparator}{fraction}";
#else
        string fractionVal = fraction.IsEmpty ? string.Empty : fraction.ToString();
        var value = $"{hour.ToString()}{timeSeparator}{minute.ToString()}{timeSeparator}{second.ToString()}{decSeparator}{fractionVal}";
#endif

        if (TimeSpan.TryParse(value, culture, out var result))
            return new ValueExpression(result);

        throw new FormatException("Invalid TimeSpan format.");
    }

    private static LogicalExpression ParseDateAndTime(
        ReadOnlySpan<char> first, ReadOnlySpan<char> second, ReadOnlySpan<char> third, ReadOnlySpan<char> hour, ReadOnlySpan<char> minute, ReadOnlySpan<char> seconds, ReadOnlySpan<char> fraction,
        CultureInfo culture)
    {
        var dateSeparator = culture.DateTimeFormat.DateSeparator;
        var timeSeparator = culture.DateTimeFormat.TimeSeparator;
        var decSeparator = fraction.IsEmpty ? string.Empty : culture.NumberFormat.NumberDecimalSeparator;

#if NET6_0_OR_GREATER
        var value = $"{first}{dateSeparator}{second}{dateSeparator}{third} {hour}{timeSeparator}{minute}{timeSeparator}{seconds}{decSeparator}{fraction}";
#else
        string fractionVal = fraction.IsEmpty ? string.Empty : fraction.ToString();
        var value =  $"{first.ToString()}{dateSeparator}{second.ToString()}{dateSeparator}{third.ToString()} {hour.ToString()}{timeSeparator}{minute.ToString()}{timeSeparator}{seconds.ToString()}{decSeparator}{fractionVal}";
#endif

        if (DateTime.TryParse(value, culture, DateTimeStyles.None, out var result))
            return new ValueExpression(result);

        throw new FormatException("Invalid DateTime format.");
    }

    private static LogicalExpression ThrowUnknownOperatorSequence(LogicalExpression _, LogicalExpression __)
    {
        throw new InvalidOperationException("Unknown operator sequence.");
    }

    private static NCalcParserException CreateParserException(string message, string text, int offset)
    {
        GetLineAndColumn(text, offset, out var line, out var column);
        return new NCalcParserException(message, line, column);
    }

    /// <summary>
    /// Converts a 0-based character offset into 1-based line and column.
    /// <c>\n</c> and <c>\r\n</c> each start a new line; a lone <c>\r</c> is treated as a line break as well.
    /// </summary>
    private static void GetLineAndColumn(string text, int offset, out int line, out int column)
    {
        line = 1;
        column = 1;

        if (string.IsNullOrEmpty(text) || offset <= 0)
            return;

        var length = text.Length;
        if (offset > length)
            offset = length;

        for (var i = 0; i < offset; i++)
        {
            var c = text[i];
            if (c == '\r')
            {
                if (i + 1 < length && text[i + 1] == '\n')
                    i++;

                line++;
                column = 1;
            }
            else if (c == '\n')
            {
                line++;
                column = 1;
            }
            else
            {
                column++;
            }
        }
    }
}
