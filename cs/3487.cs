using System.Linq.Expressions;
using System.Numerics;

namespace LeetCode;
public static class Solution3487
{
    public static int MaxSum(int[] nums)
    {
        Dictionary<int, int> dict = [];

        int sum = 0;
        int numsAdded = 0;
        int largestNegNumber = int.MinValue;

        for (int i = 0; i < nums.Length; i++)
        {
            if (!dict.ContainsKey(nums[i]))
            {
                if (nums[i] >= 0)
                {
                    sum += nums[i];
                    numsAdded++;
                }
                else if (nums[i] < 0 && nums[i] > largestNegNumber)
                {
                    largestNegNumber = nums[i];
                }

                dict[nums[i]] = 1;
            }
        }

        if (numsAdded == 0)
        {
            sum = largestNegNumber;
        }

        return sum;
    }
}