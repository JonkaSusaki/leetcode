namespace LeetCode;

public static class Solution2016
{
    public static int MaximumDifference(int[] nums)
    {
        int maxDiff = -1;

        int minValue = nums[0];

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] > minValue)
            {
                if ((nums[i] - minValue) > maxDiff)
                {
                    maxDiff = nums[i] - minValue;
                }
            }
            else
            {
                minValue = nums[i];
            }
        }

        return maxDiff;

    }
}