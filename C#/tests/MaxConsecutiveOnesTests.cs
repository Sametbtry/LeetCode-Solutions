using LeetCodeSolutions.solutions;
using Xunit;

namespace LeetCodeSolutions.Tests;

public class MaxConsecutiveOnesTests
{
    [Theory]
    [InlineData(new[] { 1, 1, 0, 1, 1, 1 }, 3)]
    [InlineData(new[] { 1, 0, 1, 1, 0, 1 }, 2)]
    [InlineData(new[] { 1, 1, 1, 0, 1 }, 3)]
    [InlineData(new[] { 0, 1, 1, 1, 0, 1, 1 }, 3)]
    [InlineData(new[] { 1, 0, 1, 0, 1 }, 1)]
    [InlineData(new[] { 1, 1, 1, 1 }, 4)]
    [InlineData(new[] { 0, 0, 0, 0 }, 0)]
    [InlineData(new[] { 1 }, 1)]
    [InlineData(new[] { 0 }, 0)]
    [InlineData(new int[] { }, 0)]
    public void FindMaxConsecutiveOnes_ReturnsMaxConsecutiveOneCount(int[] nums, int expected)
    {
        var solution = new MaxConsecutiveOnes();

        int result = solution.FindMaxConsecutiveOnes(nums);

        Assert.Equal(expected, result);
    }
}
