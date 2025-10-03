
using System.Linq.Expressions;
using System.Numerics;

namespace LeetCode;

public static class Solution1394
{
    public static int FindLucky(int[] arr)
    {
        // number => qtd
        Dictionary<int, int> dict = [];

        for (int i = 0; i < arr.Length; i++)
        {
            if (dict.ContainsKey(arr[i]))
            {
                dict[arr[i]] += 1;
            }
            else
            {
                dict[arr[i]] = 1;
            }
        }

        int integer = -1;

        foreach (var kvp in dict)
        {
            if (kvp.Key == kvp.Value && kvp.Key > integer)
            {
                integer = kvp.Key;
            }
        }

        return integer;
    }
}