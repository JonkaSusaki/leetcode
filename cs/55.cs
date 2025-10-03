namespace LeetCode;

public static class Solution55
{
    public static bool CanJump(int[] nums)
    {

        int indexOf0 = nums.ToList().IndexOf(0);

        if(indexOf0 == -1) return true;
        if(indexOf0 == 0 && nums.Length > 1) return false;

        long jumpStamina = nums[0];
        long jumpStart = 0;

        for(int i = 1; i < nums.Length; i++)
        {
            long energyAti = jumpStamina - (i - jumpStart);

            if(energyAti <= 0 && nums[i] == 0 && i != nums.Length - 1)
            {
                return false;
            }

            if(energyAti >= nums[i]) {
                continue;
            } else {
                jumpStamina = nums[i];
                jumpStart = i;
            }


        }

        return true;
    }
}