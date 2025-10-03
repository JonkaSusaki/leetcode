
namespace LeetCode;

public static class Solution2200
{
    public static IList<int> FindKDistantIndices(int[] nums, int key, int k)
    {
        List<int> jIndexes = [];
        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] == key)
            {
                jIndexes.Add(i);
            }
        }

        List<int> iIndexes = [];

        for (int i = 0; i < nums.Length; i++)
        {
            bool isKDistant = false;

            for (int j = 0; j < jIndexes.Count; j++)
            {
                if (Math.Abs(i - jIndexes[j]) <= k)
                {
                    isKDistant = true;
                }
            }

            if (isKDistant)
            {
                iIndexes.Add(i);
            }
        }

        iIndexes.Sort();

        return iIndexes;
    }
}