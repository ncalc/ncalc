namespace NCalc.Tests;

[Property("Category", "EvaluationValue")]
public class EvaluationValueTests
{
    [Test]
    [Arguments(42)]
    [Arguments(-1)]
    [Arguments(int.MaxValue)]
    [Arguments(int.MinValue)]
    public async Task Int_Roundtrip(int value)
    {
        var ev = new EvaluationValue(value);
        await Assert.That(ev.TryGetValue(out int result)).IsTrue();
        await Assert.That(result).IsEqualTo(value);
        await Assert.That(ev.Value).IsEqualTo(value);
        await Assert.That(ev.HasValue).IsTrue();
    }

    [Test]
    [Arguments(3.14)]
    [Arguments(double.NaN)]
    [Arguments(double.PositiveInfinity)]
    [Arguments(double.NegativeInfinity)]
    [Arguments(0.0)]
    public async Task Double_Roundtrip(double value)
    {
        var ev = new EvaluationValue(value);
        await Assert.That(ev.TryGetValue(out double result)).IsTrue();
        if (double.IsNaN(value))
            await Assert.That(double.IsNaN(result)).IsTrue();
        else
            await Assert.That(result).IsEqualTo(value);
    }

    [Test]
    [Arguments(3.14f)]
    [Arguments(float.NaN)]
    [Arguments(float.PositiveInfinity)]
    [Arguments(float.MaxValue)]
    public async Task Float_Roundtrip(float value)
    {
        var ev = new EvaluationValue(value);
        await Assert.That(ev.TryGetValue(out float result)).IsTrue();
        if (float.IsNaN(value))
            await Assert.That(float.IsNaN(result)).IsTrue();
        else
            await Assert.That(result).IsEqualTo(value);
    }

    [Test]
    public async Task Default_Is_Null()
    {
        EvaluationValue ev = default;
        await Assert.That(ev.HasValue).IsFalse();
        await Assert.That(ev.Value).IsNull();
    }

    [Test]
    public async Task Null_Reference_Is_Null_Case()
    {
        var ev = new EvaluationValue((string)null!);
        await Assert.That(ev.HasValue).IsFalse();
        await Assert.That(ev.Value).IsNull();
    }

    [Test]
    public async Task WrongType_TryGetValue_Returns_False()
    {
        var ev = new EvaluationValue(42);
        await Assert.That(ev.TryGetValue(out double _)).IsFalse();
        await Assert.That(ev.TryGetValue(out string _)).IsFalse();
        await Assert.That(ev.TryGetValue(out decimal _)).IsFalse();
    }

    [Test]
    public async Task FromObject_All_Primitives()
    {
        object?[] values =
        [
            (byte)1, (sbyte)-1, (short)2, (ushort)3,
            4, 5u, 6L, 7UL, 'A', true,
            1.5f, 2.5, 3.5m, "hello",
            new DateTime(2026, 1, 1), TimeSpan.FromHours(1), Guid.NewGuid()
        ];

        foreach (var obj in values)
        {
            var ev = EvaluationValue.FromObject(obj);
            await Assert.That(ev.HasValue).IsTrue();
            await Assert.That(ev.Value).IsEqualTo(obj);
        }
    }

    [Test]
    public async Task FromObject_Null()
    {
        var ev = EvaluationValue.FromObject(null);
        await Assert.That(ev.HasValue).IsFalse();
        await Assert.That(ev.Value).IsNull();
    }

    [Test]
    public async Task Bool_Values()
    {
        await Assert.That(new EvaluationValue(true).TryGetValue(out bool t)).IsTrue();
        await Assert.That(t).IsTrue();
        await Assert.That(new EvaluationValue(false).TryGetValue(out bool f)).IsTrue();
        await Assert.That(f).IsFalse();
    }

    [Test]
    public async Task ULong_MaxValue()
    {
        var ev = new EvaluationValue(ulong.MaxValue);
        await Assert.That(ev.TryGetValue(out ulong result)).IsTrue();
        await Assert.That(result).IsEqualTo(ulong.MaxValue);
    }

    [Test]
    public async Task Decimal_Precision()
    {
        const decimal value = 123456789.123456789m;
        var ev = new EvaluationValue(value);
        await Assert.That(ev.TryGetValue(out decimal result)).IsTrue();
        await Assert.That(result).IsEqualTo(value);
    }

    [Test]
    public async Task All_Metadata_Types_Covered()
    {
        await Assert.That(new EvaluationValue((byte)1).TryGetValue(out byte _)).IsTrue();
        await Assert.That(new EvaluationValue((sbyte)-1).TryGetValue(out sbyte _)).IsTrue();
        await Assert.That(new EvaluationValue((short)1).TryGetValue(out short _)).IsTrue();
        await Assert.That(new EvaluationValue((ushort)1).TryGetValue(out ushort _)).IsTrue();
        await Assert.That(new EvaluationValue(1).TryGetValue(out int _)).IsTrue();
        await Assert.That(new EvaluationValue(1u).TryGetValue(out uint _)).IsTrue();
        await Assert.That(new EvaluationValue(1L).TryGetValue(out long _)).IsTrue();
        await Assert.That(new EvaluationValue(1UL).TryGetValue(out ulong _)).IsTrue();
        await Assert.That(new EvaluationValue('A').TryGetValue(out char _)).IsTrue();
        await Assert.That(new EvaluationValue(1.0f).TryGetValue(out float _)).IsTrue();
        await Assert.That(new EvaluationValue(1.0).TryGetValue(out double _)).IsTrue();
        await Assert.That(new EvaluationValue(1.0m).TryGetValue(out decimal _)).IsTrue();
    }
}