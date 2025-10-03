
namespace LeetCode;

public static class Solution3
{
    public static int LengthOfLongestSubstring(string s)
    {
        int size = 0;
        string test = "";

        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];

            if (!test.Contains(c))
            {
                test += c;
            }
            else
            {
                while (test.Length > 1)
                {
                    test = test.Remove(0, 1);
                    if (!test.Contains(c))
                    {
                        test += c;
                        break;
                    }
                }
            }

            if (test.Length >= size)
            {
                size = test.Length;
            }
        }

        return size;
    }
}