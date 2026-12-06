using System.Runtime.CompilerServices;
using NCalc.Helpers;

namespace NCalc.Visitors;

internal static class TypedEvaluationHelper
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool TryGetImmediateValue(LogicalExpression expr, out EvaluationValue value)
    {
        if (expr is ValueExpression ve)
        {
            value = EvaluationValue.FromObject(ve.Value);
            return true;
        }

        value = default;
        return false;
    }

    internal static object? EvaluateBinaryTyped(
        BinaryExpressionType type,
        LogicalExpression left,
        LogicalExpression right,
        EvaluationVisitor visitor)
    {
        var options = visitor.Options;
        var cultureInfo = visitor.CultureInfo;

        var lv = TryGetImmediateValue(left, out var immediateLeft)
            ? immediateLeft
            : EvaluateToTyped(left, visitor);

        var rv = TryGetImmediateValue(right, out var immediateRight)
            ? immediateRight
            : EvaluateToTyped(right, visitor);

        if (ShouldFallbackToLegacyBinary(lv, rv, options))
            return EvaluationVisitorHelper.EvaluateBinary(type, lv.Value, rv.Value, options, cultureInfo);

        return Apply(type, lv, rv, options, cultureInfo).Value;
    }

    internal static T? CastResult<T>(in EvaluationValue result, CultureInfo cultureInfo)
    {
        if (!result.HasValue)
            return default;

        if (typeof(T) == typeof(double) && result.TryGetValue(out double d))
            return Unsafe.As<double, T>(ref d);

        if (typeof(T) == typeof(int) && result.TryGetValue(out int i))
            return Unsafe.As<int, T>(ref i);

        if (typeof(T) == typeof(bool) && result.TryGetValue(out bool b))
            return Unsafe.As<bool, T>(ref b);

        if (typeof(T) == typeof(decimal) && result.TryGetValue(out decimal m))
            return Unsafe.As<decimal, T>(ref m);

        if (typeof(T) == typeof(long) && result.TryGetValue(out long l))
            return Unsafe.As<long, T>(ref l);

        if (typeof(T) == typeof(float) && result.TryGetValue(out float f))
            return Unsafe.As<float, T>(ref f);

        if (typeof(T) == typeof(short) && result.TryGetValue(out short s))
            return Unsafe.As<short, T>(ref s);

        if (typeof(T) == typeof(byte) && result.TryGetValue(out byte by))
            return Unsafe.As<byte, T>(ref by);

        return Expression.CastResult<T>(result.Value, cultureInfo);
    }

    internal static bool ShouldFallbackToLegacyBinary(
        in EvaluationValue lv, in EvaluationValue rv, ExpressionEvaluationOptions options)
    {
        // Strings, nulls and coercion-sensitive options keep the legacy behavior.
        return !lv.HasValue || !rv.HasValue ||
               lv.TryGetValue(out string _) || rv.TryGetValue(out string _) ||
               options.StringConcat || options.NoStringTypeCoercion ||
               options.ArithmeticNullOrEmptyStringAsZero;
    }

    internal static EvaluationValue Apply(
        BinaryExpressionType type, in EvaluationValue lv, in EvaluationValue rv,
        ExpressionEvaluationOptions options, CultureInfo cultureInfo) => type switch
        {
            BinaryExpressionType.Plus => EvaluationValueArithmetic.Add(lv, rv, options.Math, cultureInfo),
            BinaryExpressionType.Minus => EvaluationValueArithmetic.Subtract(lv, rv, options.Math, cultureInfo),
            BinaryExpressionType.Times => EvaluationValueArithmetic.Multiply(lv, rv, options.Math, cultureInfo),
            BinaryExpressionType.Div => EvaluationValueArithmetic.Divide(lv, rv, options.Math, cultureInfo),
            BinaryExpressionType.Modulo => EvaluationValueArithmetic.Modulo(lv, rv, options.Math, cultureInfo),
            _ => EvaluationValue.FromObject(EvaluationVisitorHelper.EvaluateBinary(type, lv.Value, rv.Value, options, cultureInfo))
        };

    internal static EvaluationValue ApplyUnary(
        UnaryExpression ue, in EvaluationValue operand,
        ExpressionEvaluationOptions options, CultureInfo cultureInfo)
    {
        switch (ue.Type)
        {
            case UnaryExpressionType.Positive:
                return operand;

            case UnaryExpressionType.Negate when operand.HasValue:
                if (operand.TryGetValue(out double d)) return new EvaluationValue(-d);
                if (operand.TryGetValue(out float f)) return new EvaluationValue(-f);
                if (operand.TryGetValue(out string _) || !operand.HasValue) break;
                return EvaluationValueArithmetic.Subtract(new EvaluationValue(0), operand, options.Math, cultureInfo);
        }

        return EvaluationValue.FromObject(EvaluationHelper.Unary(ue, operand.Value, options, cultureInfo));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static EvaluationValue EvaluateToTyped(LogicalExpression expr, EvaluationVisitor visitor)
    {
        return expr switch
        {
            ValueExpression ve => EvaluationValue.FromObject(ve.Value),
            BinaryExpression be => EvaluateBinaryToTyped(be, visitor),
            UnaryExpression ue => EvaluateUnaryToTyped(ue, visitor),
            TernaryExpression te => EvaluateTernaryToTyped(te, visitor),
            _ => EvaluationValue.FromObject(expr.Accept(visitor))
        };
    }

    internal static EvaluationValue EvaluateBinaryToTyped(BinaryExpression be, EvaluationVisitor visitor)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        if (be.Type is not (BinaryExpressionType.Plus or BinaryExpressionType.Minus or
            BinaryExpressionType.Times or BinaryExpressionType.Div or BinaryExpressionType.Modulo))
        {
            return EvaluationValue.FromObject(visitor.Visit(be));
        }

        var options = visitor.Options;
        var cultureInfo = visitor.CultureInfo;

        var lv = TryGetImmediateValue(be.LeftExpression, out var immediateLeft)
            ? immediateLeft
            : EvaluateToTyped(be.LeftExpression, visitor);

        var rv = TryGetImmediateValue(be.RightExpression, out var immediateRight)
            ? immediateRight
            : EvaluateToTyped(be.RightExpression, visitor);

        if (ShouldFallbackToLegacyBinary(lv, rv, options))
        {
            return EvaluationValue.FromObject(
                EvaluationVisitorHelper.EvaluateBinary(be.Type, lv.Value, rv.Value, options, cultureInfo));
        }

        return Apply(be.Type, lv, rv, options, cultureInfo);
    }

    internal static EvaluationValue EvaluateUnaryToTyped(UnaryExpression ue, EvaluationVisitor visitor)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        var operand = TryGetImmediateValue(ue.Expression, out var immediate)
            ? immediate
            : EvaluateToTyped(ue.Expression, visitor);

        return ApplyUnary(ue, operand, visitor.Options, visitor.CultureInfo);
    }

    internal static EvaluationValue EvaluateTernaryToTyped(TernaryExpression te, EvaluationVisitor visitor)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        var cultureInfo = visitor.CultureInfo;
        var condition = TryGetImmediateValue(te.LeftExpression, out var immediateCond)
            ? immediateCond
            : EvaluateToTyped(te.LeftExpression, visitor);

        var truth = condition.TryGetValue(out bool b)
            ? b : Convert.ToBoolean(condition.Value, cultureInfo);

        if (truth)
        {
            return TryGetImmediateValue(te.MiddleExpression, out var immediateMiddle)
                ? immediateMiddle
                : EvaluateToTyped(te.MiddleExpression, visitor);
        }

        return TryGetImmediateValue(te.RightExpression, out var immediateRight)
            ? immediateRight
            : EvaluateToTyped(te.RightExpression, visitor);
    }
}