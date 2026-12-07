using Solutions.RangeSumQueryImmutable;
using Xunit;

namespace LeetCodeSolutions.Tests;

public class RangeSumQueryImmutableTests
{
    [Theory]
    [InlineData(0, 2, 1)]
    [InlineData(2, 5, -1)]
    [InlineData(0, 5, -3)]
    [InlineData(0, 0, -2)]
    [InlineData(5, 5, -1)]
    [InlineData(1, 3, -2)]
    public void SumRange_MixedNumbers_ReturnsExpectedSum(int left, int right, int expected)
    {
        var numArray = new NumArray([-2, 0, 3, -5, 2, -1]);

        int result = numArray.SumRange(left, right);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void SumRange_SingleElementArray_ReturnsElement()
    {
        var numArray = new NumArray([42]);

        int result = numArray.SumRange(0, 0);

        Assert.Equal(42, result);
    }

    [Theory]
    [InlineData(0, 4, 15)]
    [InlineData(1, 3, 9)]
    [InlineData(3, 4, 9)]
    public void SumRange_PositiveNumbers_ReturnsExpectedSum(int left, int right, int expected)
    {
        var numArray = new NumArray([1, 2, 3, 4, 5]);

        int result = numArray.SumRange(left, right);

        Assert.Equal(expected, result);
    }
}
