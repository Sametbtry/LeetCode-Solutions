using Solutions.MatrixDiagonalSum;
using Xunit;

namespace LeetCodeSolutions.Tests;

public class MatrixDiagonalSumTests
{
    [Fact]
    public void DiagonalSum_OddSizeMatrix_SubtractsCenterOnce()
    {
        var solution = new Solution();
        int[][] mat =
        [
            [1, 2, 3],
            [4, 5, 6],
            [7, 8, 9]
        ];

        int result = solution.DiagonalSum(mat);

        Assert.Equal(25, result);
    }

    [Fact]
    public void DiagonalSum_EvenSizeMatrix_SumsBothDiagonals()
    {
        var solution = new Solution();
        int[][] mat =
        [
            [1, 1, 1, 1],
            [1, 1, 1, 1],
            [1, 1, 1, 1],
            [1, 1, 1, 1]
        ];

        int result = solution.DiagonalSum(mat);

        Assert.Equal(8, result);
    }

    [Fact]
    public void DiagonalSum_SingleElementMatrix_ReturnsElement()
    {
        var solution = new Solution();
        int[][] mat = [[5]];

        int result = solution.DiagonalSum(mat);

        Assert.Equal(5, result);
    }
}
