namespace LeetCode;

public static class Solution2962
{
    public static long CountSubArrays(int[] nums, int k)
    {

        long maxNumber = 0;

        foreach (var num in nums)
        {
            if (num > maxNumber)
            {
                maxNumber = num;
            }
        }


        int leftP = 0;
        int rightP = 0;

        int countMaxElement = 0;
        long subArrayCount =0;

        while (rightP <= nums.Length - 1)
        {
            if(nums[rightP] == maxNumber || nums[leftP] == maxNumber)
            {
                countMaxElement++;
            }

            if(countMaxElement < k)
            {
                rightP++;
            } else {
                subArrayCount++;
                leftP++;
                countMaxElement--;

            }


        }

        return k;
    }
}