
using System.Linq.Expressions;
using System.Numerics;

namespace LeetCode;
public static class Solution1353
{
    public static int MaxEvents(int[][] events)
    {
        List<int[]> orderedEvents = events.OrderBy(e => e[1]).ToList();

        int attended = 0;
        // day => qtd
        Dictionary<int, int> dict = new();

        foreach (var ev in orderedEvents)
        {
            for (int day = ev[0]; day <= ev[1]; day++)
            {
                if (!dict.ContainsKey(day))
                {
                    attended++;
                    dict[day] = 1;
                    break;
                }
            }
        }

        return attended;
    }
}