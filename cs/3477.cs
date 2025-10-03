
using System.Linq.Expressions;
using System.Numerics;

namespace LeetCode;

public static class Solution3477
{
    public static int NumOfUnplacedFruits(int[] fruits, int[] baskets)
    {
        int placed = 0;

        for (int i = 0; i < fruits.Length; i++)
        {
            for (int j = 0; j < baskets.Length; j++)
            {
                if (fruits[i] <= baskets[j])
                {
                    baskets[j] = -1;
                    placed++;
                    break;
                }
            }
        }

        return fruits.Length - placed;
    }
}