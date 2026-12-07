using Solutions.FindTheDifference;
using Xunit;

namespace LeetCodeSolutions.Tests;

public class FindTheDifferenceTests
{
    [Theory]
    [InlineData("abcd", "abcde", 'e')]
    [InlineData("", "y", 'y')]
    [InlineData("a", "aa", 'a')]
    [InlineData("ae", "aea", 'a')]
    [InlineData("abc", "cbda", 'd')]
    [InlineData("aabbcc", "abcbcad", 'd')]
    public void Solution1_FindTheDifference_ReturnsAddedChar(string s, string t, char expected)
    {
        var solution = new Solution1();

        char result = solution.FindTheDifference(s, t);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("abcd", "abcde", 'e')]
    [InlineData("", "y", 'y')]
    [InlineData("a", "aa", 'a')]
    [InlineData("ae", "aea", 'a')]
    [InlineData("abc", "cbda", 'd')]
    [InlineData("aabbcc", "abcbcad", 'd')]
    public void Solution2_FindTheDifference_ReturnsAddedChar(string s, string t, char expected)
    {
        var solution = new Solution2();

        char result = solution.FindTheDifference(s, t);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("abcd", "abcde", 'e')]
    [InlineData("", "y", 'y')]
    [InlineData("a", "aa", 'a')]
    [InlineData("ae", "aea", 'a')]
    [InlineData("abc", "cbda", 'd')]
    [InlineData("aabbcc", "abcbcad", 'd')]
    public void Solution3_FindTheDifference_ReturnsAddedChar(string s, string t, char expected)
    {
        var solution = new Solution3();

        char result = solution.FindTheDifference(s, t);

        Assert.Equal(expected, result);
    }
}
