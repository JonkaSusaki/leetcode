
namespace LeetCode;

// TODO
public static class Solution3085
{
    public static int MinimumDeletions(string word, int k)
    {
        // char => qtd
        Dictionary<char, int> dict = [];


        for (int i = 0; i < word.Length; i++)
        {
            if (dict.TryGetValue(word[i], out int value))
            {
                dict[word[i]] = value + 1;
            }
            else
            {
                dict[word[i]] = 1;
            }
        }

        List<int> deletionList = [];

        foreach (var kvp in dict)
        {
            int value = kvp.Value;
            int deletionCounter = 0;

            foreach (var kvp2 in dict)
            {
                int deletion = 0;
                if (kvp2.Value < value)
                {
                    deletion += kvp2.Value;
                }
                else if (kvp2.Value - k > value)
                {
                    deletion += kvp2.Value - k - value;
                }

                deletionCounter += deletion;
            }

            deletionList.Add(deletionCounter);
        }

        deletionList.Sort();

        return deletionList.FirstOrDefault();
    }
}