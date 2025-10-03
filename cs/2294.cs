namespace LeetCode;

public static class Solution2294
{
    public static int PartitionArray(int[] nums, int k)
    {
        int count = 0;

        Array.Sort(nums);

        int j = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] - nums[j] >= k)
            {
                count++;
                j = i;
            }
        }

        return count;
    }
}