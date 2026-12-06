using System.Runtime.CompilerServices;

namespace NCalc.Visitors;

internal static class TypedAsyncEvaluationHelper
{
    internal static async ValueTask<object?> EvaluateBinaryTypedAsync(
        BinaryExpressionType type,
        LogicalExpression left,
        LogicalExpression right,
        AsyncEvaluationVisitor visitor)
    {
        var options = visitor.Options;
        var cultureInfo = visitor.CultureInfo;

        EvaluationValue lv, rv;
        if (options.ConcurrentAsyncEvaluation)
        {
            var leftTask = EvaluateToTypedAsync(left, visitor);
            var rightTask = EvaluateToTypedAsync(right, visitor);

            if (leftTask.IsCompletedSuccessfully && rightTask.IsCompletedSuccessfully)
            {
                lv = leftTask.Result;
                rv = rightTask.Result;
            }
            else
            {
                var leftAsTask = leftTask.AsTask();
                var rightAsTask = rightTask.AsTask();

                await Task.WhenAll(leftAsTask, rightAsTask).ConfigureAwait(false);

                lv = leftAsTask.Result;
                rv = rightAsTask.Result;
            }
        }
        else
        {
            lv = TryGetImmediateValue(left, out var immediateLeft)
                ? immediateLeft
                : await EvaluateToTypedAsync(left, visitor).ConfigureAwait(false);

            rv = TryGetImmediateValue(right, out var immediateRight)
                ? immediateRight
                : await EvaluateToTypedAsync(right, visitor).ConfigureAwait(false);
        }

        if (TypedEvaluationHelper.ShouldFallbackToLegacyBinary(lv, rv, options))
            return EvaluationVisitorHelper.EvaluateBinary(type, lv.Value, rv.Value, options, cultureInfo);

        return TypedEvaluationHelper.Apply(type, lv, rv, options, cultureInfo).Value;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ValueTask<EvaluationValue> EvaluateToTypedAsync(
        LogicalExpression expr,
        AsyncEvaluationVisitor visitor)
    {
        return expr switch
        {
            ValueExpression ve => new ValueTask<EvaluationValue>(EvaluationValue.FromObject(ve.Value)),
            BinaryExpression be => EvaluateBinaryToTypedAsync(be, visitor),
            UnaryExpression ue => EvaluateUnaryToTypedAsync(ue, visitor),
            TernaryExpression te => EvaluateTernaryToTypedAsync(te, visitor),
            _ => FallbackAsync(expr, visitor)
        };

        static async ValueTask<EvaluationValue> FallbackAsync(LogicalExpression e, AsyncEvaluationVisitor v)
            => EvaluationValue.FromObject(await e.Accept(v).ConfigureAwait(false));
    }

    internal static async ValueTask<EvaluationValue> EvaluateBinaryToTypedAsync(
        BinaryExpression be,
        AsyncEvaluationVisitor visitor)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        if (be.Type is not (BinaryExpressionType.Plus or BinaryExpressionType.Minus or
            BinaryExpressionType.Times or BinaryExpressionType.Div or BinaryExpressionType.Modulo))
        {
            return EvaluationValue.FromObject(await visitor.Visit(be).ConfigureAwait(false));
        }

        var options = visitor.Options;
        var cultureInfo = visitor.CultureInfo;

        EvaluationValue lv, rv;
        if (options.ConcurrentAsyncEvaluation)
        {
            var leftTask = EvaluateToTypedAsync(be.LeftExpression, visitor);
            var rightTask = EvaluateToTypedAsync(be.RightExpression, visitor);

            if (leftTask.IsCompletedSuccessfully && rightTask.IsCompletedSuccessfully)
            {
                lv = leftTask.Result;
                rv = rightTask.Result;
            }
            else
            {
                var leftAsTask = leftTask.AsTask();
                var rightAsTask = rightTask.AsTask();

                await Task.WhenAll(leftAsTask, rightAsTask).ConfigureAwait(false);

                lv = leftAsTask.Result;
                rv = rightAsTask.Result;
            }
        }
        else
        {
            lv = TryGetImmediateValue(be.LeftExpression, out var immediateLeft)
                ? immediateLeft
                : await EvaluateToTypedAsync(be.LeftExpression, visitor).ConfigureAwait(false);

            rv = TryGetImmediateValue(be.RightExpression, out var immediateRight)
                ? immediateRight
                : await EvaluateToTypedAsync(be.RightExpression, visitor).ConfigureAwait(false);
        }

        if (TypedEvaluationHelper.ShouldFallbackToLegacyBinary(lv, rv, options))
        {
            return EvaluationValue.FromObject(
                EvaluationVisitorHelper.EvaluateBinary(be.Type, lv.Value, rv.Value, options, cultureInfo));
        }

        return TypedEvaluationHelper.Apply(be.Type, lv, rv, options, cultureInfo);
    }

    internal static async ValueTask<EvaluationValue> EvaluateUnaryToTypedAsync(
        UnaryExpression ue,
        AsyncEvaluationVisitor visitor)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        var operand = TryGetImmediateValue(ue.Expression, out var immediate)
            ? immediate
            : await EvaluateToTypedAsync(ue.Expression, visitor).ConfigureAwait(false);

        return TypedEvaluationHelper.ApplyUnary(ue, operand, visitor.Options, visitor.CultureInfo);
    }

    internal static async ValueTask<EvaluationValue> EvaluateTernaryToTypedAsync(
        TernaryExpression te,
        AsyncEvaluationVisitor visitor)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        var cultureInfo = visitor.CultureInfo;
        var condition = TryGetImmediateValue(te.LeftExpression, out var immediateCond)
            ? immediateCond
            : await EvaluateToTypedAsync(te.LeftExpression, visitor).ConfigureAwait(false);

        var truth = condition.TryGetValue(out bool b)
            ? b : Convert.ToBoolean(condition.Value, cultureInfo);

        if (truth)
        {
            return TryGetImmediateValue(te.MiddleExpression, out var immediateMiddle)
                ? immediateMiddle
                : await EvaluateToTypedAsync(te.MiddleExpression, visitor).ConfigureAwait(false);
        }

        return TryGetImmediateValue(te.RightExpression, out var immediateRight)
            ? immediateRight
            : await EvaluateToTypedAsync(te.RightExpression, visitor).ConfigureAwait(false);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool TryGetImmediateValue(LogicalExpression expr, out EvaluationValue value)
    {
        if (expr is ValueExpression ve)
        {
            value = EvaluationValue.FromObject(ve.Value);
            return true;
        }

        value = default;
        return false;
    }
}