using System.Collections.Generic;
using Solutions.SpiralMatrix;
using Xunit;

namespace LeetCodeSolutions.Tests;

public class SpiralMatrixTests
{
    public static IEnumerable<object[]> MatrixCases()
    {
        yield return new object[]
        {
            new[]
            {
                new[] { 1, 2, 3 },
                new[] { 4, 5, 6 },
                new[] { 7, 8, 9 }
            },
            new[] { 1, 2, 3, 6, 9, 8, 7, 4, 5 }
        };

        yield return new object[]
        {
            new[]
            {
                new[] { 1, 2, 3, 4 },
                new[] { 5, 6, 7, 8 },
                new[] { 9, 10, 11, 12 }
            },
            new[] { 1, 2, 3, 4, 8, 12, 11, 10, 9, 5, 6, 7 }
        };

        yield return new object[]
        {
            new[] { new[] { 1, 2, 3, 4 } },
            new[] { 1, 2, 3, 4 }
        };

        yield return new object[]
        {
            new[]
            {
                new[] { 1 },
                new[] { 2 },
                new[] { 3 },
                new[] { 4 }
            },
            new[] { 1, 2, 3, 4 }
        };

        yield return new object[]
        {
            new[] { new[] { 7 } },
            new[] { 7 }
        };

        yield return new object[]
        {
            new[]
            {
                new[] { -1, -2 },
                new[] { -3, -4 }
            },
            new[] { -1, -2, -4, -3 }
        };
    }

    [Theory]
    [MemberData(nameof(MatrixCases))]
    public void SpiralOrder_ReturnsExpectedOrder(int[][] matrix, int[] expected)
    {
        var solution = new Solution();

        IList<int> result = solution.SpiralOrder(matrix);

        Assert.Equal(expected, result);
    }

    [Theory]
    [MemberData(nameof(MatrixCases))]
    public void SpiralOrder2_ReturnsExpectedOrder(int[][] matrix, int[] expected)
    {
        var solution = new Solution();

        IList<int> result = solution.SpiralOrder2(matrix);

        Assert.Equal(expected, result);
    }
}
