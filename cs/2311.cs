
using System.Linq.Expressions;
using System.Numerics;

namespace LeetCode;

public static class Solution2311
{
    private static BigInteger Pow(BigInteger baseValue, int exponent)
    {
        if (exponent < 0)
            throw new ArgumentException("Negative exponents not supported for BigInteger.");

        BigInteger result = BigInteger.One;

        while (exponent > 0)
        {
            if ((exponent & 1) == 1)  // if exponent is odd
                result *= baseValue;

            baseValue *= baseValue;
            exponent >>= 1;
        }

        return result;
    }
    public static int LongestSubsequence(string s, int k)
    {
        int longest = 0;

        int i = s.Length - 1;
        int j = s.Length - 1;

        bool stopCounting = false;

        BigInteger substringNumber = 0;

        for (; i > -1; i--)
        {
            int number = int.Parse(s[i].ToString());
            if (stopCounting)
            {
                if (number == 0)
                {
                    longest++;
                }
            }
            else
            {
                int exp = j - i;
                BigInteger power = Pow(2, exp);

                if ((number * power) + substringNumber <= k)
                {
                    substringNumber += (number * power);
                    longest++;
                }
                else
                {
                    stopCounting = true;
                }
            }

        }

        return longest;
    }
}