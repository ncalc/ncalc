using NCalc.Helpers;
using NCalc.Tests.Attributes;
using NCalc.Visitors;

namespace NCalc.Tests;

[Property("Category", "TypedArithmetic")]
public class TypedArithmeticTests
{
    [Test]
    [Arguments("1 + 2", 3)]
    [Arguments("10 - 3", 7)]
    [Arguments("4 * 5", 20)]
    [Arguments("10 % 3", 1)]
    [Arguments("1 + 2 * 3", 7)]
    [Arguments("(1 + 2) * 3", 9)]
    public async Task Basic_Arithmetic(string expression, object expected)
    {
        await Assert.That(new Expression(expression).Evaluate()).IsEqualTo(expected);
    }

    [Test]
    public async Task Division_Produces_Double()
    {
        var result = new Expression("10 / 3").Evaluate();
        await Assert.That(result).IsTypeOf<double>();
        await Assert.That((double)result!).IsEqualTo(10.0 / 3.0);
    }

    [Test]
    public async Task Mixed_Int_Double_Promotes()
    {
        var result = new Expression("1 + 2.5").Evaluate();
        await Assert.That(result).IsTypeOf<double>();
        await Assert.That(result).IsEqualTo(3.5);
    }

    [Test]
    public async Task Mixed_Int_Long_Produces_Long()
    {
        var result = new Expression($"1 + {int.MaxValue + 1L}").Evaluate();
        await Assert.That(result).IsTypeOf<long>();
    }

    [Test]
    public async Task OverflowProtection_Checked()
    {
        var expr = new Expression($"{int.MaxValue} + 1", new ExpressionConfiguration
        {
            Evaluation = new ExpressionEvaluationOptions
            {
                Math = new MathOptions { OverflowProtection = true }
            }
        });
        Assert.Throws<OverflowException>(() => expr.Evaluate());
    }

    [Test]
    public async Task OverflowProtection_Unchecked_Wraps()
    {
        await Assert.That(new Expression($"{int.MaxValue} + 1").Evaluate()).IsEqualTo(int.MinValue);
    }

    [Test]
    public async Task Negate_Respects_OverflowProtection()
    {
        var config = new ExpressionConfiguration
        {
            Evaluation = new ExpressionEvaluationOptions
            {
                Math = new MathOptions { OverflowProtection = true }
            }
        };
        var expr = new Expression("-[x]", config);
        expr.Parameters["x"] = int.MinValue;
        Assert.Throws<OverflowException>(() => expr.Evaluate());
    }

    // ── Semantic guards: the regressions caught in PR #655 review ──

    [Test]
    public async Task And_ShortCircuits_RightSide()
    {
        await Assert.That(new Expression("false and (1/0 > 0)").Evaluate()).IsEqualTo(false);
    }

    [Test]
    public async Task Or_ShortCircuits_RightSide()
    {
        await Assert.That(new Expression("true or (1/0 > 0)").Evaluate()).IsEqualTo(true);
    }

    [Test]
    public async Task Coalesce_RightSide_Lazy()
    {
        await Assert.That(new Expression("1 ?? (1/0)").Evaluate()).IsEqualTo(1);
    }

    [Test]
    public async Task Nested_ShortCircuit_Inside_Arithmetic()
    {
        // (false and ...) must not evaluate 1/0 even though the result feeds arithmetic.
        var expr = new Expression("if(false and (1/0 > 0), 1, 0) + 1");
        await Assert.That(expr.Evaluate()).IsEqualTo(1);
    }

    [Test]
    public async Task Handler_Path_Not_Affected()
    {
        var expr = new Expression("1 + 2");
        var called = false;
        expr.EvaluateBinary += (args) =>
        {
            called = true;
            args.Result = 999;
        };
        await Assert.That(expr.Evaluate()).IsEqualTo(999);
        await Assert.That(called).IsTrue();
    }

    [Test]
    public async Task Subclass_Path_Not_Affected()
    {
        var expr = new Expression("1 + 2");
        var logical = expr.GetLogicalExpression();

        var visitor = new CustomEvaluationVisitor(expr.Context, expr.EvaluationOptions, expr.CultureInfo);
        await Assert.That(logical!.Accept(visitor)).IsEqualTo(3);
    }

    private class CustomEvaluationVisitor(ExpressionContext ctx, ExpressionEvaluationOptions opts, CultureInfo ci)
        : EvaluationVisitor(ctx, opts, ci);

    // ── Options and coercion ──

    [Test]
    public async Task String_Concat_Still_Works()
    {
        await Assert.That(new Expression("'hello' + ' world'", ExpressionOptions.StringConcat).Evaluate())
            .IsEqualTo("hello world");
    }

    [Test]
    public async Task Null_Coalesce_Still_Works()
    {
        var expr = new Expression("[x] ?? 42", ExpressionOptions.AllowNullParameter)
        {
            Parameters = { ["x"] = null }
        };
        await Assert.That(expr.Evaluate()).IsEqualTo(42);
    }

    [Test]
    public async Task Decimal_Arithmetic()
    {
        var expr = new Expression("1.1 + 2.2", ExpressionOptions.DecimalAsDefault);
        await Assert.That(expr.Evaluate()).IsEqualTo(3.3m);
    }

    [Test]
    public async Task Boolean_Calculation_Option()
    {
        var config = new ExpressionConfiguration
        {
            Evaluation = new ExpressionEvaluationOptions
            {
                Math = new MathOptions { AllowBooleanCalculation = true }
            }
        };
        await Assert.That(new Expression("true + true", config).Evaluate()).IsEqualTo(2);
    }

    [Test]
    public async Task Comparisons_Unchanged()
    {
        await Assert.That(new Expression("1.0 > 0.5").Evaluate()).IsEqualTo(true);
        await Assert.That(new Expression("1.0 < 0.5").Evaluate()).IsEqualTo(false);
        await Assert.That(new Expression("1.0 == 1.0").Evaluate()).IsEqualTo(true);
    }

    [Test]
    public async Task Benchmark_Expression_Result()
    {
        var expr = new Expression(
            "1 - (3 + 2.5) * 4 - 1 / 2 + 1 - (3 + 2.5) * 4 - 1 / 2 + 1 - (3 + 2.5) * 4 - 1 / 2");
        await Assert.That(expr.Evaluate()).IsEqualTo(-64.5);
    }

    [Test]
    public async Task Mutated_Value_Still_Evaluates_Correctly()
    {
        var ve = new ValueExpression(1);
        ve.Value = 5; // evaluation reads Value, not the stale TypedValue
        var expr = new Expression(new BinaryExpression(BinaryExpressionType.Plus, ve, new ValueExpression(2)));
        await Assert.That(expr.Evaluate()).IsEqualTo(7);
    }

    [Test]
    [SkipInNativeAot]
    public async Task Serialization_Roundtrip()
    {
        var original = new ValueExpression(42);
        var json = System.Text.Json.JsonSerializer.Serialize(original);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<ValueExpression>(json);
        await Assert.That(deserialized).IsNotNull();
        await Assert.That(deserialized!.Value).IsEqualTo(42L);
    }
}