namespace LeetCode;

public static class Solution
{
    public static int CountSymmetricIntegers(int low, int high)
    {
        int symmetric = 0;
        int pointer = low;

        while (pointer <= high)
        {
            string p_string = pointer.ToString();

            // Numbers with an odd number of digits are never symmetric.
            if (p_string.Length % 2 != 0)
            {
                pointer++;
                continue;
            }

            int n = p_string.Length / 2;

            int sum1 = 0;
            int sum2 = 0;

            for (int i = 0; i < n; i++)
            {
                sum1 += int.Parse(p_string[i].ToString());
            }

            for (int i = n; i < p_string.Length; i++)
            {
                sum2 += int.Parse(p_string[i].ToString());
            }

            if (sum1 == sum2)
            {
                symmetric++;
            }

            pointer++;
        }

        return symmetric;
    }
}