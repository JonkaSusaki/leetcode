
using System.Linq.Expressions;
using System.Numerics;

namespace LeetCode;

//TODO
public static class Solution326
{
    public static bool IsPowerOfThree(int n)
    {
        while (n > 3)
        {
            n /= 3;
        }

        if (n == 3)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}