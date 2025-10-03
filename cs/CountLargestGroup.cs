using System.Security.Cryptography.X509Certificates;

namespace LeetCode;

public static class Solution_Dont_know
{
    public static int CountLargestGroup(int n)
    {
        Dictionary<int, int> test = new();

        for (int i = 1; i <= n; i++)
        {
            int sumOfNums = i.ToString().ToCharArray().Sum(c => c - '0');

            if (test.ContainsKey(sumOfNums))
            {
                test[sumOfNums] += 1;
            }
            else
            {
                test[sumOfNums] = 1;
            }
        }

        int groupSize = 0;
        int groupQtd = 0;


        foreach (var kvp in test)
        {

            if (kvp.Value == groupSize)
            {
                groupQtd++;
            }
            else if (kvp.Value > groupSize)
            {
                groupQtd = 1;
                groupSize = kvp.Value;
            }

        }

        return groupQtd;
    }
}

