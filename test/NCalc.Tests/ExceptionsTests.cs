using NCalc.Exceptions;
using NCalc.Factories;
using System.Threading.Tasks;

namespace NCalc.Tests;

[Property("Category", "Exceptions")]
public class ExceptionsTests
{
    [Test]
    [Arguments("ifs()")]
    [Arguments("ifs([divider] > 0)")]
    [Arguments("ifs([divider] > 0, [divider] / [divided])")]
    [Arguments("ifs([divider] > 0, [divider] / [divided], [divider < 0], [divider] + [divided])")]
    public void Ifs_With_Improper_Arguments_Should_Throw_Exceptions(string expression)
    {
        Assert.Throws<NCalcEvaluationException>(() => new Expression(expression)
            .Evaluate(CancellationToken.None));
    }

    [Test]
    [Arguments("()>0.")]
    [Arguments("009&()")]
    [Arguments("0000000000000000<<()")]
    [Arguments("(' (' +'2(' , 2)/--1")]
    [Arguments("!() --19")]
    public async Task Should_Wrap_Invalid_Cast_During_Evaluation(string expression)
    {
        var exception = Assert.Throws<NCalcEvaluationException>(() => new Expression(expression)
            .Evaluate(CancellationToken.None));

        await Assert.That(exception.InnerException).IsTypeOf<InvalidCastException>();
    }

    [Test]
    public async Task Should_Wrap_Typed_Evaluation_Conversion_Failures()
    {
        var exception = Assert.Throws<NCalcCastException>(() => new Expression("'abc'")
            .Evaluate<int>(CancellationToken.None));

        await Assert.That(exception.SourceValue).IsEqualTo("abc");
        await Assert.That(exception.TargetType).IsEqualTo(typeof(int));
        await Assert.That(exception.InnerException).IsTypeOf<FormatException>();
    }

    [Test]
    public async Task Should_Wrap_Async_Typed_Evaluation_Conversion_Failures()
    {
        var expression = new Expression("'abc'");

        var exception = await Assert.ThrowsAsync<NCalcCastException>(async () =>
            await expression.EvaluateAsync<int>(CancellationToken.None));

        await Assert.That(exception.SourceValue).IsEqualTo("abc");
        await Assert.That(exception.TargetType).IsEqualTo(typeof(int));
        await Assert.That(exception.InnerException).IsTypeOf<FormatException>();
    }

    [Test]
    [Arguments(". + 2")]
    [Arguments("(3 + 2")]
    [Arguments("42a")]
    [Arguments("42a.3")]
    [Arguments("42.3a")]
    [Arguments("42a.3b")]
    [Arguments("42.3e-5a")]
    [Arguments("42 + [a + 10")]
    [Arguments("42 a")]
    [Arguments("42 '")]
    [Arguments("Abs(-1) ]")]
    [Arguments("42. 3")]
    [Arguments("42 .3")]
    [Arguments("42 . 3")]
    public void Should_Throw_Parse_Exception(string expression)
    {
        Assert.Throws<NCalcParserException>(() => new Expression(expression).Evaluate(CancellationToken.None));
    }

    [Test]
    public async Task Should_Detect_Syntax_Errors_Before_Evaluation()
    {
        //Yes, I know at v3 the test was a + b * ( , but it's impossible to define an empty expression.
        var e = new Expression("a + b * ( 1 + 1");
        await Assert.That(e.Error).IsNull();
        await Assert.That(e.HasErrors(CancellationToken.None)).IsTrue();
        await Assert.That(e.Error).IsNotNull();

        e = new Expression("* b ");
        await Assert.That(e.Error).IsNull();
        await Assert.That(e.HasErrors(CancellationToken.None)).IsTrue();
        await Assert.That(e.Error).IsNotNull();
    }

    [Test]
    public void Should_Display_Error_If_UncompatibleTypes()
    {
        var e = new Expression("(a > b) + 10")
        {
            Parameters =
            {
                ["a"] = 1,
                ["b"] = 2
            }
        };

        Assert.Throws<InvalidOperationException>(() =>
        {
            e.Evaluate(CancellationToken.None);
        });
    }

    [Test]
    public async Task Should_Throw_Exception_On_Lexer_Errors_Issue_6()
    {
        Assert.Throws<NCalcParserException>(() => LogicalExpressionFactory.Create("#t -chers", cancellationToken: CancellationToken.None));

        var dateSeparator = CultureInfo.CurrentCulture.DateTimeFormat.DateSeparator;
        string dateStr = $"#13{dateSeparator}13{dateSeparator}2222#";
        var invalidDateException = Assert.Throws<FormatException>(() =>
            LogicalExpressionFactory.Create(dateStr, cancellationToken: CancellationToken.None));
        await Assert.That(invalidDateException).IsTypeOf<FormatException>();

        //At v4, DateTime is better handled, and this should no longer cause errors.
        // https://github.com/ncalc/ncalc-async/issues/6
        try
        {
            LogicalExpressionFactory.Create("Format(\"{0:(###) ###-####}\", \"9999999999\")", cancellationToken: CancellationToken.None);
        }
        catch
        {
            Assert.Fail("Assertion failure");
        }
    }

    [Test]
    public async Task ShouldProvideErrorPosition()
    {
        var expression = new Expression("42a");
        try
        {
            expression.Evaluate(CancellationToken.None);
            Assert.Fail("Expected a parser exception.");
        }
        catch (NCalcParserException ex)
        {
            await Assert.That(ex.InnerException.Message).IsEqualTo("Invalid token in expression at position (1:3)");
            await Assert.That(ex.Line).IsEqualTo(1);
            await Assert.That(ex.Column).IsEqualTo(3);
            await Assert.That(((NCalcParserException)ex.InnerException).Line).IsEqualTo(1);
            await Assert.That(((NCalcParserException)ex.InnerException).Column).IsEqualTo(3);
        }
    }

    [Test]
    public async Task ShouldReportLineAndColumnForSingleLineParseError()
    {
        var exception = Assert.Throws<NCalcParserException>(() => LogicalExpressionParser.Parse("42a"));

        await Assert.That(exception.Message).IsEqualTo("Invalid token in expression at position (1:3)");
        await Assert.That(exception.Line).IsEqualTo(1);
        await Assert.That(exception.Column).IsEqualTo(3);
    }

    [Test]
    [Arguments("1 +\n42a", 2, 3)]
    [Arguments("1 +\n2 +\n42a", 3, 3)]
    [Arguments("(1 +\n2", 2, 2)]
    public async Task ShouldReportLineAndColumnForMultiLineParseError(string text, int expectedLine, int expectedColumn)
    {
        var exception = Assert.Throws<NCalcParserException>(() => LogicalExpressionParser.Parse(text));

        await Assert.That(exception.Line).IsEqualTo(expectedLine);
        await Assert.That(exception.Column).IsEqualTo(expectedColumn);
    }

    [Test]
    [Arguments("1 +\r\n42a", 2, 3)]
    [Arguments("1 +\r\n2 +\r\n42a", 3, 3)]
    [Arguments("(1 +\r\n2", 2, 2)]
    public async Task ShouldReportLineAndColumnForCrLfParseError(string text, int expectedLine, int expectedColumn)
    {
        var exception = Assert.Throws<NCalcParserException>(() => LogicalExpressionParser.Parse(text));

        await Assert.That(exception.Line).IsEqualTo(expectedLine);
        await Assert.That(exception.Column).IsEqualTo(expectedColumn);
    }

    [Test]
    public async Task ShouldKeepExistingParserExceptionConstructors()
    {
        var withoutInner = new NCalcParserException("parse failed");
        var withInner = new NCalcParserException("parse failed", new InvalidOperationException("inner"));

        await Assert.That(withoutInner.Line).IsEqualTo(0);
        await Assert.That(withoutInner.Column).IsEqualTo(0);
        await Assert.That(withInner.Line).IsEqualTo(0);
        await Assert.That(withInner.Column).IsEqualTo(0);
        await Assert.That(withInner.InnerException).IsTypeOf<InvalidOperationException>();
    }

    [Test]
    public async Task Should_Throw_Function_Not_Found()
    {
        var expression = new Expression("drop_database()");
        var exception = Assert.Throws<NCalcFunctionNotFoundException>(() =>
            expression.Evaluate(CancellationToken.None));
        await Assert.That(exception.FunctionName).IsEqualTo("drop_database");
    }

    [Test]
    public async Task Should_Throw_Parameter_Not_Found()
    {
        var expression = new Expression("{Name} == 'Spinella'");
        var exception = Assert.Throws<NCalcParameterNotDefinedException>(() =>
            expression.Evaluate(CancellationToken.None));
        await Assert.That(exception.ParameterName).IsEqualTo("Name");
    }

    [Test]
    [Arguments("5+-*10")]
    [Arguments("5+*10")]
    [Arguments("5/-*10")]
    public void Should_Throw_Issue_195(string expressionString)
    {
        var expression = new Expression(expressionString);
        Assert.Throws<NCalcParserException>(() =>
            expression.Evaluate(CancellationToken.None));
    }

    [Test]
    public void Should_Throw_Issue_208()
    {
        var expression = new Expression("1.3,4.5");
        Assert.Throws<NCalcParserException>(() =>
            expression.Evaluate(CancellationToken.None));
    }

    [Test]
    public void ShouldThrowExceptionWhenNullOrEmpty()
    {
        Assert.Throws<NCalcException>(() =>
            new Expression("").Evaluate(CancellationToken.None));
        Assert.Throws<NCalcException>(() =>
            new Expression((string)null).Evaluate(CancellationToken.None));
    }

    [Test]
    public void DateAdditionShouldThrowException()
    {
        var exp = new Expression("[a] + [b]");
        exp.Parameters["a"] = DateTime.Now;
        exp.Parameters["b"] = DateTime.Now.Date;

        Assert.Throws<InvalidOperationException>(() => exp.Evaluate(CancellationToken.None));
    }

    [Test]
    public void ShouldCancelEvaluation()
    {
        var cts = new CancellationTokenSource();
        cts.Cancel();

        var exp = new Expression("11 + 33", ExpressionOptions.None);
        Assert.Throws<NCalcParserException>(() => exp.Evaluate(cts.Token));
    }
}
