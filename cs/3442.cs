namespace LeetCode;

public static class Solution3442
{
    public static int MaxDifference(string s)
    {
        int a1 = 0;
        int a2 = 0;

        // char => qtd
        Dictionary<char, int> dict = [];

        foreach (char c in s)
        {
            if (dict.ContainsKey(c))
            {
                dict[c] += 1;
            }
            else
            {
                dict[c] = 1;
            }
        }

        foreach (var kvp in dict)
        {
            if (kvp.Value % 2 != 0 && kvp.Value > a1)
            {
                a1 = kvp.Value;
            }


            if (kvp.Value % 2 == 0)
            {
                if (a2 == 0)
                {
                    a2 = kvp.Value;
                }
                else
                {
                    if (kvp.Value % 2 == 0 && kvp.Value < a2)
                    {
                        a2 = kvp.Value;
                    }
                }

            }


        }

        return a1 - a2;
    }
}