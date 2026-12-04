using System.Runtime.CompilerServices;
using NCalc.Helpers;

namespace NCalc.Visitors;

internal static class TypedEvaluationHelper
{
    internal static object? EvaluateBinaryTyped(
        BinaryExpressionType type,
        LogicalExpression left,
        LogicalExpression right,
        EvaluationVisitor visitor,
        ExpressionEvaluationOptions options,
        CultureInfo cultureInfo)
    {
        var lv = EvaluateToTyped(left, visitor, options, cultureInfo);
        var rv = EvaluateToTyped(right, visitor, options, cultureInfo);

        // Strings, nulls and coercion-sensitive options keep the legacy behavior.
        if (!lv.HasValue || !rv.HasValue ||
            lv.TryGetValue(out string _) || rv.TryGetValue(out string _) ||
            options.StringConcat || options.NoStringTypeCoercion ||
            options.ArithmeticNullOrEmptyStringAsZero)
        {
            return EvaluationVisitorHelper.EvaluateBinary(type, lv.Value, rv.Value, options, cultureInfo);
        }

        return Apply(type, lv, rv, options, cultureInfo).Value;
    }

    private static EvaluationValue Apply(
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

    private static EvaluationValue EvaluateToTyped(
        LogicalExpression expr, EvaluationVisitor visitor,
        ExpressionEvaluationOptions options, CultureInfo cultureInfo)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        return expr switch
        {
            ValueExpression ve => EvaluationValue.FromObject(ve.Value),
            BinaryExpression be => EvaluateBinaryToTyped(be, visitor, options, cultureInfo),
            UnaryExpression ue => EvaluateUnaryToTyped(ue, visitor, options, cultureInfo),
            TernaryExpression te => EvaluateTernaryToTyped(te, visitor, options, cultureInfo),
            _ => EvaluationValue.FromObject(expr.Accept(visitor))
        };
    }

    private static EvaluationValue EvaluateBinaryToTyped(
        BinaryExpression be, EvaluationVisitor visitor,
        ExpressionEvaluationOptions options, CultureInfo cultureInfo)
    {
        if (be.Type is not (BinaryExpressionType.Plus or BinaryExpressionType.Minus or
            BinaryExpressionType.Times or BinaryExpressionType.Div or BinaryExpressionType.Modulo))
        {
            return EvaluationValue.FromObject(visitor.Visit(be));
        }

        var lv = EvaluateToTyped(be.LeftExpression, visitor, options, cultureInfo);
        var rv = EvaluateToTyped(be.RightExpression, visitor, options, cultureInfo);

        if (!lv.HasValue || !rv.HasValue ||
            lv.TryGetValue(out string _) || rv.TryGetValue(out string _) ||
            options.StringConcat || options.NoStringTypeCoercion ||
            options.ArithmeticNullOrEmptyStringAsZero)
        {
            return EvaluationValue.FromObject(
                EvaluationVisitorHelper.EvaluateBinary(be.Type, lv.Value, rv.Value, options, cultureInfo));
        }

        return Apply(be.Type, lv, rv, options, cultureInfo);
    }

    private static EvaluationValue EvaluateUnaryToTyped(
        UnaryExpression ue, EvaluationVisitor visitor,
        ExpressionEvaluationOptions options, CultureInfo cultureInfo)
    {
        var operand = EvaluateToTyped(ue.Expression, visitor, options, cultureInfo);

        switch (ue.Type)
        {
            case UnaryExpressionType.Positive:
                return operand;

            case UnaryExpressionType.Negate when operand.HasValue:
                if (operand.TryGetValue(out double d)) return new EvaluationValue(-d);
                if (operand.TryGetValue(out float f)) return new EvaluationValue(-f);
                if (operand.TryGetValue(out string _) || !operand.HasValue) break;
                return EvaluationValueArithmetic.Subtract(new EvaluationValue(0), operand, options.Math, cultureInfo);

            default:
                break;
        }

        return EvaluationValue.FromObject(EvaluationHelper.Unary(ue, operand.Value, options, cultureInfo));
    }

    private static EvaluationValue EvaluateTernaryToTyped(
        TernaryExpression te, EvaluationVisitor visitor,
        ExpressionEvaluationOptions options, CultureInfo cultureInfo)
    {
        var condition = EvaluateToTyped(te.LeftExpression, visitor, options, cultureInfo);
        var truth = condition.TryGetValue(out bool b)
            ? b
            : Convert.ToBoolean(condition.Value, cultureInfo);

        return truth
            ? EvaluateToTyped(te.MiddleExpression, visitor, options, cultureInfo)
            : EvaluateToTyped(te.RightExpression, visitor, options, cultureInfo);
    }
}