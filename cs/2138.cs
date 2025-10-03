
namespace LeetCode;

public static class Solution2138
{
    private static char? GetCharFromString(int index, string s)
    {
        try
        {
            char val = s[index];

            return val;
        }
        catch (Exception err)
        {
            Console.WriteLine(err);
            return null;
        }
    }
    public static string[] DivideString(string s, int k, char fill)
    {
        List<string> list = [];
        int sLength = s.Length;

        while (s.Length >= k)
        {
            string addedS = "";
            for (int i = 0; i < k; i++)
            {
                char c = s[i];
                addedS += c;
            }
            s = s.Remove(0, k);
            list.Add(addedS);
        }

        if (s.Length > 0)
        {
            string newS = "";
            for (int i = 0; i < k; i++)
            {
                char? c = GetCharFromString(i, s);
                if (c == null)
                {
                    newS += fill;
                }
                else
                {
                    newS += c;
                }
            }

            if (newS.Length > 0)
            {
                list.Add(newS);
            }

        }


        return list.ToArray();
    }
}