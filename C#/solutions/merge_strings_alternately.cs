using System;
using System.Collections.Generic;
using System.Linq;

namespace Solutions.MergeStringsAlternately;

public class Solution1
{
    public string MergeAlternately(string word1, string word2)
    {
        int w1Len = word1.Length;
        int w2Len = word2.Length;
        string newStr = "";
        int i = 0;

        while (i < w1Len && i < w2Len)
        {
            newStr += word1[i];
            newStr += word2[i];
            i++;
        }

        newStr += w1Len > w2Len ? word1[i..] : word2[i..];
        return newStr;
    }
}

public class Solution2
{
    public string MergeAlternately(string word1, string word2)
    {
        string res = "";
        int minLen = Math.Min(word1.Length, word2.Length);

        for (int i = 0; i < minLen; i++)
        {
            res += $"{word1[i]}{word2[i]}";
        }

        return res + word1[minLen..] + word2[minLen..];
    }
}

public class Solution3
{
    public string MergeAlternately(string word1, string word2)
    {
        List<string> merged = new();

        foreach (var (a, b) in word1.Zip(word2))
        {
            merged.Add($"{a}{b}");
        }

        if (word1.Length > word2.Length)
        {
            merged.Add(word1[word2.Length..]);
        }
        else if (word2.Length > word1.Length)
        {
            merged.Add(word2[word1.Length..]);
        }

        return string.Concat(merged);
    }
}
