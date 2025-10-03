
namespace LeetCode;

// TODO
public static class Solution2616
{
    public static int MinimizeMax(int[] nums, int p)
    {
        Array.Sort(nums);

        int index = (p  -1 ) * 2;

        int index2 = index + 1;

        return Math.Abs(nums[index] - nums[index2]);
    }
}