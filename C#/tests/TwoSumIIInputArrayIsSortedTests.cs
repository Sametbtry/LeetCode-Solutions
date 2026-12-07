using Solutions.TwoSumIIInputArrayIsSorted;
using Xunit;

namespace LeetCodeSolutions.Tests;

public class TwoSumIIInputArrayIsSortedTests
{
    [Theory]
    [InlineData(new[] { 2, 7, 11, 15 }, 9, new[] { 1, 2 })]
    [InlineData(new[] { 2, 3, 4 }, 6, new[] { 1, 3 })]
    [InlineData(new[] { -1, 0 }, -1, new[] { 1, 2 })]
    [InlineData(new[] { -5, -2, 0, 3, 8 }, 1, new[] { 2, 4 })]
    public void TwoSum_SortedArray_ReturnsOneBasedIndices(int[] numbers, int target, int[] expected)
    {
        var solution = new Solution();

        int[] result = solution.TwoSum(numbers, target);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(new[] { 2, 7, 11, 15 }, 9, new[] { 1, 2 })]
    [InlineData(new[] { 2, 3, 4 }, 6, new[] { 1, 3 })]
    [InlineData(new[] { -1, 0 }, -1, new[] { 1, 2 })]
    [InlineData(new[] { 4, 10, 3, 2, 1 }, 7, new[] { 1, 3 })]
    public void TwoSumHashMap_ReturnsOneBasedIndices(int[] numbers, int target, int[] expected)
    {
        var solution = new Solution();

        int[] result = solution.TwoSumHashMap(numbers, target);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(new[] { 2, 7, 11, 15 }, 9, new[] { 2, 7 })]
    [InlineData(new[] { 2, 3, 4 }, 6, new[] { 2, 4 })]
    [InlineData(new[] { -1, 0 }, -1, new[] { -1, 0 })]
    [InlineData(new[] { 4, 10, 3, 2, 1 }, 7, new[] { 4, 3 })]
    public void TwoSumSet_ReturnsMatchingValues(int[] numbers, int target, int[] expected)
    {
        var solution = new Solution();

        int[] result = solution.TwoSumSet(numbers, target);

        Assert.Equal(expected, result);
    }
}
