
namespace LeetCode;

public static class Solution2966
{
    public static int[][] DivideArray(int[] nums, int k)
    {
        List<int[]> ans = [];

        Array.Sort(nums);

        for (int i = 0; i < nums.Length - 2; i++)
        {
            if (
                (nums[i] - nums[i + 1] <= k) && (nums[i + 1] - nums[i] <= k)
                && (nums[i + 1] - nums[i + 2] <= k) && (nums[i + 2] - nums[i + 1] <= k)
                && (nums[i] - nums[i + 2] <= k) && (nums[i + 2] - nums[i] <= k)
            )
            {
                ans.Add([nums[i], nums[i + 1], nums[i + 2]]);
                i += 2;
            }
            else
            {
                return [];
            }
        }

        return ans.ToArray();
    }
}