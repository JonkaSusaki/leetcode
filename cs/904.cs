
using System.Linq.Expressions;
using System.Numerics;

namespace LeetCode;
public static class Solution904
{
    public static int TotalFruit(int[] fruits)
    {
        int longest = 1;
        int currLength = 1;
        int mapQtd = 1;

        int j = 0;

        Dictionary<int, int> dict = [];
        dict[fruits[0]] = 1;

        for (int i = 1; i < fruits.Length; i++)
        {
            if (!dict.ContainsKey(fruits[i]))
            {
                if (mapQtd > 1)
                {
                    while (j < i && mapQtd > 1)
                    {
                        dict[fruits[j]]--;
                        currLength--;

                        if (dict[fruits[j]] < 1)
                        {
                            dict.Remove(fruits[j]);
                            mapQtd--;
                        }

                        j++;
                    }
                }

                currLength++;
                dict[fruits[i]] = 1;
                mapQtd++;
            }
            else
            {
                dict[fruits[i]]++;
                currLength++;
            }

            longest = Math.Max(longest, currLength);
        }

        return longest;
    }
}