
namespace LeetCode;

// TODO
public static class Solution3443
{
    public static int MaxDistance(string s, int k)
    {
        int north = 0, south = 0, east = 0, west = 0;
        int ans = 0;

        foreach (char c in s)
        {
            switch (c)
            {
                case 'N':
                    north++;
                    break;
                case 'S':
                    south++;
                    break;
                case 'E':
                    east++;
                    break;
                case 'W':
                    west++;
                    break;
            }

            int vOperations = Math.Min(Math.Min(north, south), k);
            int hOperations = Math.Min(Math.Min(east, west), k - vOperations);

            ans = Math.Max(ans,

                Math.Abs(north - south) + vOperations * 2
                + Math.Abs(east - west) + hOperations * 2

            );
        }

        return ans;
    }
}