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
        var e = new Expression(expression);

        var result = e.Evaluate();
        await Assert.That(result).IsEqualTo(expected);

        var typedResult = e.Evaluate<int>();
        await Assert.That(typedResult).IsEqualTo((int)result);
    }

    [Test]
    public async Task Division_Produces_Double()
    {
        var e = new Expression("10 / 3");

        var result = e.Evaluate();
        await Assert.That(result).IsTypeOf<double>();
        await Assert.That(result).IsEqualTo(10.0 / 3.0);

        var typedResult = e.Evaluate<double>();
        await Assert.That(typedResult).IsEqualTo((double)result);
    }

    [Test]
    public async Task Mixed_Int_Double_Promotes()
    {
        var e = new Expression("1 + 2.5");

        var result = e.Evaluate();
        await Assert.That(result).IsTypeOf<double>();
        await Assert.That(result).IsEqualTo(3.5);

        var typedResult = e.Evaluate<double>();
        await Assert.That(typedResult).IsEqualTo((double)result);
    }

    [Test]
    public async Task Mixed_Int_Long_Produces_Long()
    {
        var e = new Expression($"1 + {int.MaxValue + 1L}");

        var result = e.Evaluate();
        await Assert.That(result).IsTypeOf<long>();

        var typeResult = e.Evaluate<long>();
        await Assert.That(typeResult).IsEqualTo((long)result);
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
        Assert.Throws<OverflowException>(() => expr.Evaluate<int>());
    }

    [Test]
    public async Task OverflowProtection_Unchecked_Wraps()
    {
        var e = new Expression($"{int.MaxValue} + 1");
        await Assert.That(e.Evaluate()).IsEqualTo(int.MinValue);
        await Assert.That(e.Evaluate<int>()).IsEqualTo(int.MinValue);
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
        Assert.Throws<OverflowException>(() => expr.Evaluate<int>());
    }

    // ── Semantic guards: the regressions caught in PR #655 review ──

    [Test]
    public async Task And_ShortCircuits_RightSide()
    {
        var e = new Expression("false and (1/0 > 0)");

        await Assert.That(e.Evaluate()).IsEqualTo(false);
        await Assert.That(e.Evaluate<bool>()).IsEqualTo(false);
    }

    [Test]
    public async Task Or_ShortCircuits_RightSide()
    {
        var e = new Expression("true or (1/0 > 0)");

        await Assert.That(e.Evaluate()).IsEqualTo(true);
        await Assert.That(e.Evaluate<bool>()).IsEqualTo(true);
    }

    [Test]
    public async Task Coalesce_RightSide_Lazy()
    {
        var e = new Expression("1 ?? (1/0)");

        await Assert.That(e.Evaluate()).IsEqualTo(1);
        await Assert.That(e.Evaluate<int>()).IsEqualTo(1);
    }

    [Test]
    public async Task Nested_ShortCircuit_Inside_Arithmetic()
    {
        // (false and ...) must not evaluate 1/0 even though the result feeds arithmetic.
        var expr = new Expression("if(false and (1/0 > 0), 1, 0) + 1");
        await Assert.That(expr.Evaluate()).IsEqualTo(1);
        await Assert.That(expr.Evaluate<int>()).IsEqualTo(1);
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

        called = false;
        await Assert.That(expr.Evaluate<int>()).IsEqualTo(999);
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
        var e = new Expression("'hello' + ' world'", ExpressionOptions.StringConcat);

        var result = e.Evaluate();
        await Assert.That(result).IsEqualTo("hello world");

        var typedResult = e.Evaluate<string>();
        await Assert.That(typedResult).IsEqualTo((string)result);
    }

    [Test]
    public async Task Null_Coalesce_Still_Works()
    {
        var expr = new Expression("[x] ?? 42", ExpressionOptions.AllowNullParameter)
        {
            Parameters = { ["x"] = null }
        };

        await Assert.That(expr.Evaluate()).IsEqualTo(42);
        await Assert.That(expr.Evaluate<int>()).IsEqualTo(42);
    }

    [Test]
    public async Task Decimal_Arithmetic()
    {
        var expr = new Expression("1.1 + 2.2", ExpressionOptions.DecimalAsDefault);
        await Assert.That(expr.Evaluate()).IsEqualTo(3.3m);
        await Assert.That(expr.Evaluate<decimal>()).IsEqualTo(3.3m);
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

        var e = new Expression("true + true", config);
        await Assert.That(e.Evaluate()).IsEqualTo(2);
        await Assert.That(e.Evaluate<int>()).IsEqualTo(2);
    }

    [Test]
    public async Task Comparisons_Unchanged()
    {
        await Assert.That(new Expression("1.0 > 0.5").Evaluate()).IsEqualTo(true);
        await Assert.That(new Expression("1.0 < 0.5").Evaluate()).IsEqualTo(false);
        await Assert.That(new Expression("1.0 == 1.0").Evaluate()).IsEqualTo(true);

        await Assert.That(new Expression("1.0 > 0.5").Evaluate<bool>()).IsEqualTo(true);
        await Assert.That(new Expression("1.0 < 0.5").Evaluate<bool>()).IsEqualTo(false);
        await Assert.That(new Expression("1.0 == 1.0").Evaluate<bool>()).IsEqualTo(true);
    }

    [Test]
    public async Task Benchmark_Expression_Result()
    {
        var expr = new Expression(
            "1 - (3 + 2.5) * 4 - 1 / 2 + 1 - (3 + 2.5) * 4 - 1 / 2 + 1 - (3 + 2.5) * 4 - 1 / 2");
        await Assert.That(expr.Evaluate()).IsEqualTo(-64.5);
        await Assert.That(expr.Evaluate<double>()).IsEqualTo(-64.5);
    }

    [Test]
    public async Task Mutated_Value_Still_Evaluates_Correctly()
    {
        var ve = new ValueExpression(1);
        ve.Value = 5; // evaluation reads Value, not the stale TypedValue
        var expr = new Expression(new BinaryExpression(BinaryExpressionType.Plus, ve, new ValueExpression(2)));
        await Assert.That(expr.Evaluate()).IsEqualTo(7);
        await Assert.That(expr.Evaluate<int>()).IsEqualTo(7);
    }

    [Test]
    public async Task Evaluate_Generic_Fallback_When_Type_Differs()
    {
        var e = new Expression("1 + 2");

        await Assert.That(e.Evaluate<double>()).IsEqualTo(3.0);
        await Assert.That(e.Evaluate<long>()).IsEqualTo(3L);
        await Assert.That(e.Evaluate<decimal>()).IsEqualTo(3m);
    }

    [Test]
    public async Task Evaluate_Generic_Nullable_Types()
    {
        var eValue = new Expression("1 + 2.5");
        await Assert.That(eValue.Evaluate<double?>()).IsEqualTo(3.5);

        var eNull = new Expression("x") { Parameters = { ["x"] = null } };
        await Assert.That(eNull.Evaluate<int?>()).IsNull();
        await Assert.That(eNull.Evaluate<double?>()).IsNull();
        await Assert.That(eNull.Evaluate<Guid?>()).IsNull();
    }

    [Test]
    public async Task Evaluate_Generic_Reference_And_Large_Types()
    {
        var guid = Guid.NewGuid();
        var date = new DateTime(2026, 12, 13, 12, 0, 0, DateTimeKind.Utc);

        var eGuid = new Expression("g") { Parameters = { ["g"] = guid } };
        await Assert.That(eGuid.Evaluate<Guid>()).IsEqualTo(guid);
        await Assert.That(eGuid.Evaluate<Guid?>()).IsEqualTo(guid);

        var eDate = new Expression("d") { Parameters = { ["d"] = date } };
        await Assert.That(eDate.Evaluate<DateTime>()).IsEqualTo(date);
        await Assert.That(eDate.Evaluate<DateTime?>()).IsEqualTo(date);

        var eObj = new Expression("1 + 2.5");
        var objResult = eObj.Evaluate<object>();
        await Assert.That(objResult).IsTypeOf<double>();
        await Assert.That(objResult).IsEqualTo(3.5);
    }

    [Test]
    public async Task EvaluateAsync_Generic_Matches_Untyped()
    {
        var e = new Expression("1 - (3 + 2.5) * 4 + f(2)");
        e.AsyncFunctions["f"] = async args =>
        {
            await Task.Yield();
            var arg = await args.EvaluateAsync(0);
            return Convert.ToDouble(arg) * 10;
        };

        var untyped = await e.EvaluateAsync();
        var typed = await e.EvaluateAsync<double>();

        await Assert.That(typed).IsEqualTo((double)untyped!);
        await Assert.That(typed).IsEqualTo(-1.0);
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