using NCalc.Exceptions;

namespace NCalc.Tests;

[Property("Category", "Strings")]
public class StringTests
{
    [Test]
    [Arguments("経済協力開発機構", "'経済協力開発機構'")]
    [Arguments("Hello", @"'\u0048\u0065\u006C\u006C\u006F'")]
    [Arguments("だ", @"'\u3060'")]
    [Arguments("\u0100", @"'\u0100'")]
    public async Task ShouldHandleUnicode(string expected, string expression)
    {
        await Assert.That(expression).Expression().IsEqualTo(expected);
    }

    [Test]
    [Arguments("'hello'", @"'\'hello\''")]
    [Arguments(" ' hel lo ' ", @"' \' hel lo \' '")]
    [Arguments("hel\nlo", @"'hel\nlo'")]
    [Arguments("hello\nworld", @"'hello\nworld'")]
    [Arguments("hello\r\nworld", "\"hello\\r\\nworld\"")]
    [Arguments("tab\there\b\f", @"'tab\there\b\f'")]
    [Arguments(@"C:\Temp\unknown\z", @"'C:\Temp\unknown\z'")]
    [Arguments(@"\", @"'\\'")]
    [Arguments(@"\u0041", @"'\\u0041'")]
    [Arguments(@"\u0041", "\"\\\\u0041\"")]
    [Arguments(@"C:\users\u0041", @"'C:\\users\\u0041'")]
    [Arguments(@"\u12G4", @"'\u12G4'")]
    [Arguments(@"\u12", @"'\u12'")]
    [Arguments(@"A C:\Temp\z", @"'\u0041 C:\Temp\z'")]
    [Arguments(@"It's ""ok""", @"'It\'s ""ok""'")]
    [Arguments("Say \"hi\" and 'bye'", "\"Say \\\"hi\\\" and \\'bye\\'\"")]
    public async Task ShouldEscapeCharacters(string expected, string expression)
    {
        await Assert.That(expression).Expression().IsEqualTo(expected);
    }

    [Test]
    public async Task ShouldNotEscapeValidAndInvalidUnicode()
    {
        var expression = new Expression(@"'\u0041\u12'");
        await Assert.That(expression).Expression().IsEqualTo(@"\u0041\u12");
    }

    [Test]
    [Arguments("'line1\nline2'")]
    [Arguments("'line1\rline2'")]
    [Arguments("'line1\r\nline2'")]
    [Arguments("\"line1\nline2\"")]
    [Arguments("\"line1\rline2\"")]
    [Arguments("\"line1\r\nline2\"")]
    public void ShouldFailOnRawNewLinesInStrings(string expressionText)
    {
        var expression = new Expression(expressionText);

        Assert.Throws<NCalcParserException>(() => expression.Evaluate());
    }

    [Test]
    [Arguments("'to' + 'to'", "toto")]
    [Arguments("'one' + 2", "one2")]
    [Arguments("2 + 'one'", "2one")]
    [Arguments("'1' + '2'", "12")]
    public async Task ShouldHandleStringConcatenation(string expression, object expected)
    {
        var e = new Expression(expression, ExpressionOptions.StringConcat);
        await Assert.That(e).Expression().IsEqualTo(expected);
    }

    [Test]
    [Arguments("1 + '2'")]
    [Arguments("'1' + 2")]
    [Arguments("'1' + '2'")]
    public async Task ShouldHandleStringAddition(string expr)
    {
        var e = new Expression(expr, ExpressionOptions.DecimalAsDefault);
        await Assert.That(e).Expression().IsEqualTo(3m);
    }
}
