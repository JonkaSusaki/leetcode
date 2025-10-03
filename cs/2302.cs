namespace LeetCode;

// TODO
public static class Solution2302
{
    private static long CalculateScore(int[] nums)
    {
        long sum = 0;
        foreach (var n in nums)
        {
            sum += n;
        }

        return sum * nums.Length;
    }

    private static int[] CreateArray(int[] nums, int leftP, int rightP)
    {
        int length = rightP - leftP + 1;

        int[] subArray = new int[length];

        Array.Copy(nums, leftP, subArray, 0, length);

        return subArray;
    }

    public static long CountSubArrays(int[] nums, long k)
    {
        long subArrayCount = 0;

        Dictionary<string, long> MappedResults = [];

        for (int arraySize = 1; arraySize <= nums.Length; arraySize++)
        {
            int leftP = 0;

            while (leftP + arraySize <= nums.Length)
            {
                int rightP = leftP + arraySize - 1;

                int[] subArray = CreateArray(nums, leftP, rightP);
                long score = CalculateScore(subArray);

                if (score < k)
                {
                    subArrayCount++;
                }

                leftP++;
            }

        }

        return subArrayCount;
    }

}