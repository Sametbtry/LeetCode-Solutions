using System;
using System.Collections.Generic;

namespace Solutions.TwoSumIIInputArrayIsSorted;

public class Solution
{
    public int[] TwoSum(int[] numbers, int target)
    {
        // Two Pointers (sirali dizi icin: O(n) zaman, O(1) alan)
        int i1 = 0;
        int i2 = numbers.Length - 1;

        while (i1 < i2)
        {
            int total = numbers[i1] + numbers[i2];
            if (total == target)
            {
                return [i1 + 1, i2 + 1];
            }

            if (total > target)
            {
                i2--;
            }
            else
            {
                i1++;
            }
        }

        return Array.Empty<int>();
    }

    public int[] TwoSumHashMap(int[] numbers, int target)
    {
        // Hash Map (sirasiz dizilerde de calisir: O(n) zaman, O(n) alan)
        var seen = new Dictionary<int, int>();

        for (int i = 0; i < numbers.Length; i++)
        {
            int num = numbers[i];
            int fark = target - num;

            if (seen.TryGetValue(fark, out int prevIndex))
            {
                return [prevIndex + 1, i + 1];
            }

            seen[num] = i;
        }

        return Array.Empty<int>();
    }

    public int[] TwoSumSet(int[] numbers, int target)
    {
        // Index degil sadece degerleri dondurmek icin HashSet kullanimi
        var seen = new HashSet<int>();

        foreach (int num in numbers)
        {
            int fark = target - num;
            if (seen.Contains(fark))
            {
                return [fark, num];
            }

            seen.Add(num);
        }

        return Array.Empty<int>();
    }
}
