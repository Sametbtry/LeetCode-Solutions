using System.Collections.Generic;

namespace Solutions.SpiralMatrix;

public class Solution
{
    public IList<int> SpiralOrder(int[][] matrix)
    {
        var ordered = new List<int>();

        int l = 0;
        int r = matrix[0].Length;
        int b = matrix.Length;
        int t = 0;
        int total = matrix[0].Length * matrix.Length;

        while (ordered.Count < total)
        {
            for (int i = l; i < r; i++) ordered.Add(matrix[t][i]);
            t++;

            for (int i = t; i < b; i++) ordered.Add(matrix[i][r - 1]);
            r--;

            if (l >= r || t >= b) break;

            for (int i = r - 1; i >= l; i--) ordered.Add(matrix[b - 1][i]);
            b--;

            for (int i = b - 1; i >= t; i--) ordered.Add(matrix[i][l]);
            l++;
        }

        return ordered;
    }

    public IList<int> SpiralOrder2(int[][] matrix)
    {
        const int visited = int.MinValue; // C# statik tipli oldugu icin "." yerine int.MinValue isaretci olarak kullanilir
        int rows = matrix.Length;
        int cols = matrix[0].Length;
        int x = 0, y = 0, dx = 1, dy = 0;
        var res = new List<int>(rows * cols);

        for (int step = 0; step < rows * cols; step++)
        {
            res.Add(matrix[y][x]);
            matrix[y][x] = visited;

            int nextX = x + dx;
            int nextY = y + dy;

            if (nextX < 0 || nextX >= cols || nextY < 0 || nextY >= rows || matrix[nextY][nextX] == visited)
            {
                (dx, dy) = (-dy, dx);
            }
            x += dx;
            y += dy;
        }

        return res;
    }
}
