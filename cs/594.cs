
using System.Linq.Expressions;
using System.Numerics;

namespace LeetCode;

public static class Solution594
{
    public static int FindLHS(int[] nums)
    {
        Array.Sort(nums);

        int length = 0;

        int i = 0;

        for (int j = 0; j < nums.Length; j++)
        {
            while (nums[j] - nums[i] > 1)
            {
                i++;
            }

            if (nums[j] - nums[i] == 1)
            {
                length = Math.Max(length, j - i + 1);
            }
        }

        return length;
    }
}