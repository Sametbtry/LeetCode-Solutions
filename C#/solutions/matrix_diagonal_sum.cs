namespace Solutions.MatrixDiagonalSum;

public class Solution
{
    public int DiagonalSum(int[][] mat)
    {
        int matLen = mat.Length;
        int matrixSum = 0;

        for (int i = 0; i < matLen; i++)
        {
            matrixSum += mat[i][i] + mat[i][matLen - 1 - i];
        }

        if (matLen % 2 == 1)
        {
            matrixSum -= mat[matLen / 2][matLen / 2];
        }

        return matrixSum;
    }
}
