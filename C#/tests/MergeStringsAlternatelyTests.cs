using Solutions.MergeStringsAlternately;
using Xunit;

namespace LeetCodeSolutions.Tests;

public class MergeStringsAlternatelyTests
{
    [Theory]
    [InlineData("abc", "pqr", "apbqcr")]
    [InlineData("ab", "pqrs", "apbqrs")]
    [InlineData("abcd", "pq", "apbqcd")]
    [InlineData("a", "b", "ab")]
    [InlineData("", "xyz", "xyz")]
    [InlineData("xyz", "", "xyz")]
    public void Solution1_MergeAlternately_ReturnsMergedString(string word1, string word2, string expected)
    {
        var solution = new Solution1();

        string result = solution.MergeAlternately(word1, word2);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("abc", "pqr", "apbqcr")]
    [InlineData("ab", "pqrs", "apbqrs")]
    [InlineData("abcd", "pq", "apbqcd")]
    [InlineData("a", "b", "ab")]
    [InlineData("", "xyz", "xyz")]
    [InlineData("xyz", "", "xyz")]
    public void Solution2_MergeAlternately_ReturnsMergedString(string word1, string word2, string expected)
    {
        var solution = new Solution2();

        string result = solution.MergeAlternately(word1, word2);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("abc", "pqr", "apbqcr")]
    [InlineData("ab", "pqrs", "apbqrs")]
    [InlineData("abcd", "pq", "apbqcd")]
    [InlineData("a", "b", "ab")]
    [InlineData("", "xyz", "xyz")]
    [InlineData("xyz", "", "xyz")]
    public void Solution3_MergeAlternately_ReturnsMergedString(string word1, string word2, string expected)
    {
        var solution = new Solution3();

        string result = solution.MergeAlternately(word1, word2);

        Assert.Equal(expected, result);
    }
}
