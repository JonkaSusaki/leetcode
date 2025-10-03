
using System.Linq.Expressions;
using System.Numerics;

namespace LeetCode;

public static class Solution3304
{
    public static char KthCharacter(int k)
    {

        List<char> alphabet = ['a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z'];
        int alphabetLength = alphabet.Count;

        string word = "a";


        while (word.Length <= k)
        {
            string appendingChars = "";
            for (int j = 0; j < word.Length; j++)
            {
                int indexOfChar = alphabet.IndexOf(word[j]);

                if (indexOfChar + 1 > alphabetLength)
                {
                    indexOfChar = -1;
                }

                appendingChars += alphabet[indexOfChar + 1];
            }

            word += appendingChars;
        }



        return word[k - 1];
    }

}