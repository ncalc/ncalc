using System.Runtime.CompilerServices;
using NCalc.Factories;
using NCalc.Handlers;
using NCalc.Helpers;
using NCalc.Exceptions;
using static NCalc.Helpers.EvaluationHelper;

namespace NCalc.Visitors;

/// <summary>
/// Class responsible to synchronously evaluating <see cref="LogicalExpression"/>.
/// </summary>
public class EvaluationVisitor(
    ExpressionContext context,
    ExpressionEvaluationOptions options,
    CultureInfo cultureInfo,
    IEvaluationVisitorFactory? evaluationVisitorFactory = null,
    CancellationToken cancellationToken = default) : ILogicalExpressionVisitor<object?>
{
    internal ExpressionEvaluationOptions Options => options;
    internal CultureInfo CultureInfo => cultureInfo;
    internal bool CanUseFastPath =>
        context.EvaluateBinaryHandler == null && GetType() == typeof(EvaluationVisitor);

    protected CancellationToken CancellationToken { get; } = cancellationToken;
    protected IEvaluationVisitorFactory? EvaluationVisitorFactory { get; } = evaluationVisitorFactory;

    protected AsyncEvaluationVisitor CreateAsyncEvaluationVisitor()
    {
        return EvaluationVisitorFactory?.CreateAsyncEvaluationVisitor(context, options, cultureInfo, CancellationToken)
               ?? new AsyncEvaluationVisitor(context, options, cultureInfo, cancellationToken: CancellationToken);
    }

    public virtual object? Visit(TernaryExpression expression)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var left = Convert.ToBoolean(expression.LeftExpression.Accept(this), cultureInfo);

        return left
            ? expression.MiddleExpression.Accept(this)
            : expression.RightExpression.Accept(this);
    }

    public virtual object? Visit(BinaryExpression expression)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        if (context.EvaluateBinaryHandler != null || GetType() != typeof(EvaluationVisitor))
        {
            var binaryEventArgs = new BinaryEventArgs(expression, this, CreateAsyncEvaluationVisitor(), CancellationToken);
            OnEvaluateBinary(binaryEventArgs);

            if (binaryEventArgs.HasResult)
                return binaryEventArgs.Result;

            return EvaluateBinaryCore(expression.Type, binaryEventArgs);
        }

        return expression.Type switch
        {
            BinaryExpressionType.Plus or BinaryExpressionType.Minus or
            BinaryExpressionType.Times or BinaryExpressionType.Div or
            BinaryExpressionType.Modulo => TypedEvaluationHelper.EvaluateBinaryToTyped(expression, this).Value,
            _ => EvaluateBinaryCore(expression.Type, expression.LeftExpression, expression.RightExpression)
        };
    }

    private object? EvaluateBinaryCore(BinaryExpressionType type, BinaryEventArgs args)
    {
        return type switch
        {
            BinaryExpressionType.And => BoxedValues.Box(Convert.ToBoolean(args.LeftValue(), cultureInfo) && Convert.ToBoolean(args.RightValue(), cultureInfo)),
            BinaryExpressionType.Or => BoxedValues.Box(Convert.ToBoolean(args.LeftValue(), cultureInfo) || Convert.ToBoolean(args.RightValue(), cultureInfo)),
            BinaryExpressionType.Coalesce => args.LeftValue() ?? args.RightValue(),
            _ => EvaluationVisitorHelper.EvaluateBinary(type, args.LeftValue(), args.RightValue(), options, cultureInfo)
        };
    }

    private object? EvaluateBinaryCore(BinaryExpressionType type, LogicalExpression left, LogicalExpression right)
    {
        return type switch
        {
            BinaryExpressionType.And => BoxedValues.Box(Convert.ToBoolean(left.Accept(this), cultureInfo) && Convert.ToBoolean(right.Accept(this), cultureInfo)),
            BinaryExpressionType.Or => BoxedValues.Box(Convert.ToBoolean(left.Accept(this), cultureInfo) || Convert.ToBoolean(right.Accept(this), cultureInfo)),
            BinaryExpressionType.Coalesce => left.Accept(this) ?? right.Accept(this),
            _ => EvaluationVisitorHelper.EvaluateBinary(type, left.Accept(this), right.Accept(this), options, cultureInfo)
        };
    }

    public virtual object? Visit(UnaryExpression expression)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var result = expression.Expression.Accept(this);

        return Unary(expression, result, options, cultureInfo);
    }

    public virtual object? Visit(Function function)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var functionName = function.Identifier.Name;
        var hasHandler = context.EvaluateFunctionHandler != null || GetType() != typeof(EvaluationVisitor);

        ExpressionFunction? expressionFunction = null;
        if (!hasHandler)
            context.TryGetFunction(functionName, out expressionFunction);

        var asyncVisitor = (hasHandler || expressionFunction != null) ? CreateAsyncEvaluationVisitor() : null;
        var functionData = new FunctionData(
            function.Identifier.Id,
            function.Parameters,
            context,
            options,
            cultureInfo,
            this,
            asyncVisitor,
            CancellationToken);

        if (hasHandler)
        {
            var functionArgs = new FunctionEventArgs(functionData);
            OnEvaluateFunction(functionName, functionArgs);

            if (functionArgs.HasResult)
                return functionArgs.Result;

            context.TryGetFunction(functionName, out expressionFunction);
        }

        if (expressionFunction != null)
            return expressionFunction(functionData);

        return BuiltInFunctionHelper.Evaluate(functionName, functionData);
    }

    public virtual object? Visit(Identifier identifier)
    {
        var value = GetIdentifierValue(identifier);

        return value is Expression expression ? expression.Evaluate(CancellationToken) : value;
    }

    public virtual object? Visit(ValueExpression expression) => expression.Value;

    public virtual object? Visit(LogicalExpressionList list)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (list.Count == 0)
            return Array.Empty<object?>();

        var expressions = list.AsSpan();
        var listCount = expressions.Length;

        var result = new object?[listCount];

        for (var index = 0; index < listCount; index++)
        {
            result[index] = expressions[index].Accept(this);
        }

        return result;
    }

    protected void OnEvaluateFunction(string name, FunctionEventArgs args)
    {
        context.EvaluateFunctionHandler?.Invoke(name, args);
    }

    protected void OnEvaluateBinary(BinaryEventArgs args)
    {
        context.EvaluateBinaryHandler?.Invoke(args);
    }

    internal EvaluationValue EvaluateTyped(LogicalExpression expression)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        if (GetType() == typeof(EvaluationVisitor))
        {
            switch (expression)
            {
                case ValueExpression ve:
                    return EvaluationValue.FromObject(ve.Value);

                case BinaryExpression be when context.EvaluateBinaryHandler == null &&
                    be.Type is BinaryExpressionType.Plus or BinaryExpressionType.Minus or
                    BinaryExpressionType.Times or BinaryExpressionType.Div or BinaryExpressionType.Modulo:
                    return TypedEvaluationHelper.EvaluateBinaryToTyped(be, this);

                case UnaryExpression ue:
                    return TypedEvaluationHelper.EvaluateUnaryToTyped(ue, this);

                case TernaryExpression te:
                    return TypedEvaluationHelper.EvaluateTernaryToTyped(te, this);
            }
        }

        return EvaluationValue.FromObject(expression.Accept(this));
    }

    private object? GetIdentifierValue(Identifier identifier)
    {
        var identifierName = identifier.Name;

        if (context.EvaluateParameterHandler != null)
        {
            var parameterArgs = new ParameterEventArgs(identifier.Id, CancellationToken);
            context.EvaluateParameterHandler(identifierName, parameterArgs);

            if (parameterArgs.HasResult)
                return parameterArgs.Result;
        }

        if (context.TryGetParameter(identifierName, out var parameter))
        {
            if (parameter is Expression expression)
                return EvaluateChildExpression(expression);

            return parameter;
        }

        if (context.TryGetDynamicParameter(identifierName, out var dynamicParameter))
            return dynamicParameter(new ParameterData(identifier.Id, context, CancellationToken));

        if (identifierName.Equals("null", StringComparison.InvariantCultureIgnoreCase) &&
            options.AllowNullParameter)
        {
            return null;
        }

        throw new NCalcParameterNotDefinedException(identifierName);
    }

    private object? EvaluateChildExpression(Expression expression)
    {
        var childContext = expression.Context;
        context.ShareParametersWith(childContext);
        expression.SetEvaluationVisitorFactory(EvaluationVisitorFactory);

        using (childContext.AttachHandlersFrom(context))
        {
            return expression.Evaluate(CancellationToken);
        }
    }
}
