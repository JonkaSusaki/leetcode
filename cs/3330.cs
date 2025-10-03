
using System.Linq.Expressions;
using System.Numerics;

namespace LeetCode;

public static class Solution3330
{
    public static int PossibleStringCount(string word)
    {
        Dictionary<int, int> map = [];

        int count = 1;

        for (int i = 0; i < word.Length; i++)
        {
            char tChar = word[i];
            int tCharIndex = i;

            while (i <= word.Length - 1 && word[i] == tChar)
            {
                if (map.ContainsKey(tCharIndex))
                {
                    map[tCharIndex] += 1;
                }
                else
                {
                    map[tCharIndex] = 1;
                }
                i++;
            }
            i--;
        }

        foreach (var kvp in map)
        {
            count += kvp.Value - 1;
        }

        return count;
    }
}