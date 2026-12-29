using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NCalc.Exceptions;
using NCalc.Extensions;
using NCalc.Logging;

namespace NCalc.Factories;

/// <summary>
/// Class responsible to create <see cref="LogicalExpression"/> objects. Parlot is used for parsing strings.
/// </summary>
public sealed class LogicalExpressionFactory(ILogger<LogicalExpressionFactory>? logger = null) : ILogicalExpressionFactory
{
    private readonly ILogger<LogicalExpressionFactory> _logger = logger ?? NullLogger<LogicalExpressionFactory>.Instance;
    private static readonly LogicalExpressionFactory Instance;

    static LogicalExpressionFactory()
    {
        Instance = new LogicalExpressionFactory(NullLoggerFactory.Instance.CreateLogger<LogicalExpressionFactory>());
    }

    public static LogicalExpressionFactory GetInstance() => Instance;

    LogicalExpression ILogicalExpressionFactory.Create(string expression, LogicalExpressionParserOptions? options, CultureInfo? cultureInfo, CancellationToken cancellationToken)
    {
        try
        {
            return Create(expression, options, cultureInfo, cancellationToken);
        }
        catch (Exception exception)
        {
            _logger.LogErrorCreatingLogicalExpression(exception, expression);
            if (exception is NCalcParserException parserException)
            {
                throw new NCalcParserException(
                    "Error parsing the expression.",
                    parserException,
                    parserException.Line,
                    parserException.Column);
            }

            throw new NCalcParserException("Error parsing the expression.", exception);
        }
    }

    public static LogicalExpression Create(string expression, LogicalExpressionParserOptions? options = null, CultureInfo? cultureInfo = null, CancellationToken cancellationToken = default)
    {
        return LogicalExpressionParser.Parse(expression, options, cultureInfo, cancellationToken);
    }
}
