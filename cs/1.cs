

namespace LeetCode;

public static class Solution1
{
    public static int[] TwoSum(int[] nums, int target)
    {
        // number => index
        Dictionary<int, int> map = [];

        for (int i = 0; i < nums.Length; i++)
        {
            var diff = target - nums[i];

            if (!map.ContainsKey(diff))
            {
                map.TryAdd(nums[i], i);
            }
            else
            {
                return [map[diff], i];
            }
        }

        return [0, 0];
    }
}