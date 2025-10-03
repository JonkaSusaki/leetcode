namespace LeetCode;

// https://leetcode.com/problems/count-equal-and-divisible-pairs-in-an-array/description/

public static class Solution2123123123
{
    public static int CountPairs(int[] nums, int k)
    {
        int numPairs = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            for (int j = 1; j < nums.Length; j++)
            {
                bool divByK = (i * j) % k == 0;
                if (nums[i] == nums[j] && divByK && i < j)
                {
                    numPairs++;
                }
            }
        }



        return numPairs;
    }
}