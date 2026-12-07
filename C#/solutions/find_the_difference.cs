using System.Collections.Generic;
using System.Linq;

namespace Solutions.FindTheDifference;

public class Solution1
{
    public char FindTheDifference(string s, string t)
    {
        int sumT = 0;
        int sumS = 0;

        foreach (char c in t)
        {
            sumT += c;
        }

        foreach (char c in s)
        {
            sumS += c;
        }

        char foundChar = (char)(sumT - sumS);
        return foundChar;
    }
}

public class Solution2 // Solution1'in LINQ ile kisa hali
{
    public char FindTheDifference(string s, string t)
    {
        int sSum = s.Sum(x => (int)x);
        int tSum = t.Sum(y => (int)y);

        return (char)(tSum - sSum);
    }
}

public class Solution3 // List<char> donusumu ve Remove() kullanimi
{
    public char FindTheDifference(string s, string t)
    {
        List<char> listS = s.ToList();
        List<char> listT = t.ToList();

        foreach (char c in listS)
        {
            listT.Remove(c);
        }

        return listT[0];
    }
}
