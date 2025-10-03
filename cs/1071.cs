
namespace LeetCode;

public static class Solution1071
{
    public static string GcdOfStrings(string str1, string str2)
    {
        string x = "";
        string str1CD = "";

        List<string> possibleCDs = [];

        string shortest = str1.Length >= str2.Length ? str2 : str1;

        for (int i = 0; i < shortest.Length; i++)
        {
            char c = shortest[i];


            if (!str1CD.Contains(c))
            {
                str1CD += c;
            }
            else
            {
                if (c != str1CD[0])
                {
                    str1CD += c;
                    continue;
                }

                int helperI = i;

                for (int j = 0; j < str1CD.Length; j++)
                {
                    if (str1[helperI] == str1CD[j])
                    {
                        helperI++;
                        continue;
                    }
                    else
                    {

                    }
                }

            }
        }

        return x;
    }
}