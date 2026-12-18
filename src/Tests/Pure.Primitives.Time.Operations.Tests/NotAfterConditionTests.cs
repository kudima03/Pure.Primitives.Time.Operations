using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Number;
using Pure.Primitives.Random.Time;

namespace Pure.Primitives.Time.Operations.Tests;

public sealed record NotAfterConditionTests
{
    [Fact]
    public void TakesPositiveResultOnSameValues()
    {
        IBool equality = new NotAfterCondition(
            new Time(new TimeOnly(1, 2, 3, 4, 5)),
            new Time(new TimeOnly(1, 2, 3, 4, 5)),
            new Time(new TimeOnly(1, 2, 3, 4, 5)),
            new Time(new TimeOnly(1, 2, 3, 4, 5)),
            new Time(new TimeOnly(1, 2, 3, 4, 5))
        );

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnTwoSameValues()
    {
        IBool equality = new NotAfterCondition(
            new Time(new TimeOnly(1, 2, 3, 4, 5)),
            new Time(new TimeOnly(1, 2, 3, 4, 5))
        );

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAscending()
    {
        IBool equality = new NotAfterCondition(
            new Time(new TimeOnly(1, 1, 1, 1, 1)),
            new Time(
                new UShort(1),
                new UShort(1),
                new UShort(1),
                new UShort(1),
                new UShort(1),
                new UShort(1)
            ),
            new Time(new TimeOnly(1, 1, 1, 1, 2)),
            new Time(new TimeOnly(1, 1, 1, 2, 1)),
            new Time(new TimeOnly(1, 1, 2, 1, 1)),
            new Time(new TimeOnly(1, 2, 1, 1, 1)),
            new Time(new TimeOnly(2, 1, 1, 1, 1))
        );

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAscendingOneSame()
    {
        IBool equality = new NotAfterCondition(
            new Time(new TimeOnly(1, 1, 1, 1, 1)),
            new Time(
                new UShort(1),
                new UShort(1),
                new UShort(1),
                new UShort(1),
                new UShort(1),
                new UShort(1)
            ),
            new Time(new TimeOnly(1, 1, 1, 1, 2)),
            new Time(new TimeOnly(1, 1, 1, 2, 1)),
            new Time(new TimeOnly(1, 1, 2, 1, 1)),
            new Time(new TimeOnly(1, 2, 1, 1, 1)),
            new Time(new TimeOnly(2, 1, 1, 1, 1)),
            new Time(new TimeOnly(2, 1, 1, 1, 1))
        );

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnDescending()
    {
        IBool equality = new NotAfterCondition(
            new Time(new TimeOnly(2, 1, 1, 1, 1)),
            new Time(new TimeOnly(1, 2, 1, 1, 1)),
            new Time(new TimeOnly(1, 1, 2, 1, 1)),
            new Time(new TimeOnly(1, 1, 1, 2, 1)),
            new Time(new TimeOnly(1, 1, 1, 1, 2)),
            new Time(new TimeOnly(1, 1, 1, 1, 1))
        );

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAllDescendingOneSame()
    {
        IBool equality = new NotAfterCondition(
            new Time(new TimeOnly(2, 1, 1, 1, 1)),
            new Time(new TimeOnly(1, 2, 1, 1, 1)),
            new Time(new TimeOnly(1, 1, 2, 1, 1)),
            new Time(new TimeOnly(1, 1, 1, 2, 1)),
            new Time(new TimeOnly(1, 1, 1, 1, 2)),
            new Time(new TimeOnly(1, 1, 1, 1, 2))
        );

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void ProduceTrueOnSingleElementInCollection()
    {
        IBool equality = new NotAfterCondition(new CurrentTime());
        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyArguments()
    {
        IBool equality = new NotAfterCondition();
        _ = Assert.Throws<ArgumentException>(() => equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotAfterCondition(new RandomTime()).Equals(
                new NotAfterCondition(new RandomTime())
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotAfterCondition(new RandomTime()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotAfterCondition(new RandomTime()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotAfterCondition(new RandomTime()).ToString()
        );
    }
}
