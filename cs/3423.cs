
namespace LeetCode;

public static class Solution3423
{
    public static int MaxAdjacentDistance(int[] nums)
    {
        int maxDifference = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            int num1 = nums[i];
            int num2 = 0;

            if (i == nums.Length - 1)
            {
                num2 = nums[0];
            }
            else
            {
                num2 = nums[i + 1];
            }

            int diff = Math.Abs(num1 - num2);


            if (maxDifference <= diff)
            {
                maxDifference = diff;
            }
        }

        return maxDifference;
    }
}