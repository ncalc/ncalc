using System.Runtime.CompilerServices;
using NCalc.Visitors;

namespace NCalc.Helpers;

internal static class TypedAsyncEvaluationHelper
{
    internal static async ValueTask<object?> EvaluateBinaryTypedAsync(
        BinaryExpressionType type,
        LogicalExpression left,
        LogicalExpression right,
        AsyncEvaluationVisitor visitor,
        ExpressionEvaluationOptions options,
        CultureInfo cultureInfo)
    {
        var (lv, rv) = await EvaluateBinaryOperandsAsync(left, right, visitor, options, cultureInfo).ConfigureAwait(false);

        if (TypedEvaluationHelper.ShouldFallbackToLegacyBinary(lv, rv, options))
            return EvaluationVisitorHelper.EvaluateBinary(type, lv.Value, rv.Value, options, cultureInfo);

        return TypedEvaluationHelper.Apply(type, lv, rv, options, cultureInfo).Value;
    }

    private static async ValueTask<(EvaluationValue Left, EvaluationValue Right)> EvaluateBinaryOperandsAsync(
        LogicalExpression left,
        LogicalExpression right,
        AsyncEvaluationVisitor visitor,
        ExpressionEvaluationOptions options,
        CultureInfo cultureInfo)
    {
        if (options.ConcurrentAsyncEvaluation)
        {
            var leftTask = EvaluateToTypedAsync(left, visitor, options, cultureInfo);
            var rightTask = EvaluateToTypedAsync(right, visitor, options, cultureInfo);

            if (leftTask.IsCompletedSuccessfully && rightTask.IsCompletedSuccessfully)
                return (leftTask.Result, rightTask.Result);

            var leftAsTask = leftTask.AsTask();
            var rightAsTask = rightTask.AsTask();

            await Task.WhenAll(leftAsTask, rightAsTask).ConfigureAwait(false);
            return (leftAsTask.Result, rightAsTask.Result);
        }

        var lv = await EvaluateToTypedAsync(left, visitor, options, cultureInfo).ConfigureAwait(false);
        var rv = await EvaluateToTypedAsync(right, visitor, options, cultureInfo).ConfigureAwait(false);
        return (lv, rv);
    }

    private static ValueTask<EvaluationValue> EvaluateToTypedAsync(
        LogicalExpression expr,
        AsyncEvaluationVisitor visitor,
        ExpressionEvaluationOptions options,
        CultureInfo cultureInfo)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        return expr switch
        {
            ValueExpression ve => new ValueTask<EvaluationValue>(EvaluationValue.FromObject(ve.Value)),
            BinaryExpression be => EvaluateBinaryToTypedAsync(be, visitor, options, cultureInfo),
            UnaryExpression ue => EvaluateUnaryToTypedAsync(ue, visitor, options, cultureInfo),
            TernaryExpression te => EvaluateTernaryToTypedAsync(te, visitor, options, cultureInfo),
            _ => FallbackAsync(expr, visitor)
        };

        static async ValueTask<EvaluationValue> FallbackAsync(LogicalExpression e, AsyncEvaluationVisitor v)
            => EvaluationValue.FromObject(await e.Accept(v).ConfigureAwait(false));
    }

    internal static async ValueTask<EvaluationValue> EvaluateBinaryToTypedAsync(
        BinaryExpression be,
        AsyncEvaluationVisitor visitor,
        ExpressionEvaluationOptions options,
        CultureInfo cultureInfo)
    {
        if (be.Type is not (BinaryExpressionType.Plus or BinaryExpressionType.Minus or
            BinaryExpressionType.Times or BinaryExpressionType.Div or BinaryExpressionType.Modulo))
        {
            return EvaluationValue.FromObject(await visitor.Visit(be).ConfigureAwait(false));
        }

        var (lv, rv) = await EvaluateBinaryOperandsAsync(be.LeftExpression, be.RightExpression, visitor, options, cultureInfo).ConfigureAwait(false);

        if (TypedEvaluationHelper.ShouldFallbackToLegacyBinary(lv, rv, options))
        {
            return EvaluationValue.FromObject(
                EvaluationVisitorHelper.EvaluateBinary(be.Type, lv.Value, rv.Value, options, cultureInfo));
        }

        return TypedEvaluationHelper.Apply(be.Type, lv, rv, options, cultureInfo);
    }

    internal static async ValueTask<EvaluationValue> EvaluateUnaryToTypedAsync(
        UnaryExpression ue,
        AsyncEvaluationVisitor visitor,
        ExpressionEvaluationOptions options,
        CultureInfo cultureInfo)
    {
        var operand = await EvaluateToTypedAsync(ue.Expression, visitor, options, cultureInfo).ConfigureAwait(false);
        return TypedEvaluationHelper.ApplyUnary(ue, operand, options, cultureInfo);
    }

    internal static async ValueTask<EvaluationValue> EvaluateTernaryToTypedAsync(
        TernaryExpression te,
        AsyncEvaluationVisitor visitor,
        ExpressionEvaluationOptions options,
        CultureInfo cultureInfo)
    {
        var condition = await EvaluateToTypedAsync(te.LeftExpression, visitor, options, cultureInfo).ConfigureAwait(false);
        var truth = condition.TryGetValue(out bool b)
            ? b : Convert.ToBoolean(condition.Value, cultureInfo);

        return truth
            ? await EvaluateToTypedAsync(te.MiddleExpression, visitor, options, cultureInfo).ConfigureAwait(false)
            : await EvaluateToTypedAsync(te.RightExpression, visitor, options, cultureInfo).ConfigureAwait(false);
    }
}