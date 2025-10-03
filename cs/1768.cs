
namespace LeetCode;

public static class Solution1768
{
    public class Response
    {
        public string CharAtIndex { get; set; } = "0";
        public bool HasChar { get; set; }
    }

    public static Response GetChar(string s, int index)
    {
        try
        {
            string charAtIndex = s.Substring(index, 1);

            return new Response()
            {
                CharAtIndex = charAtIndex,
                HasChar = true
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return new Response()
            {
                HasChar = false,
                CharAtIndex = "0"
            };
        }
    }

    public static string MergeAlternately(string word1, string word2)
    {
        string returnString = "";
        int longestString = word1.Length > word2.Length ? word1.Length : word2.Length;

        for (int i = 0; i < longestString; i++)
        {
            Response char1 = GetChar(word1, i);
            Response char2 = GetChar(word2, i);

            if (char1.HasChar)
            {
                returnString += char1.CharAtIndex;
            }

            if (char2.HasChar)
            {
                returnString += char2.CharAtIndex;
            }
        }

        return returnString;

    }
}