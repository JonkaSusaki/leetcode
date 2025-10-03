
using System.Linq.Expressions;
using System.Numerics;

namespace LeetCode;
// TODO
public static class Solution3439
{
    public static int MaxFreeTime(int eventTime, int k, int[] startTime, int[] endTime)
    {
        List<int> freeTime = [];

        int meetingCount = 0;
        int currFreeTime = 0;

        for (int i = 0; i < eventTime; i++)
        {
            if (meetingCount >= startTime.Length || i < startTime[meetingCount])
            {
                currFreeTime++;
            }
            else
            {
                i = endTime[meetingCount] - 1;
                meetingCount++;
                freeTime.Add(currFreeTime);
                currFreeTime = 0;
            }
        }

        freeTime.Add(currFreeTime);

        if (freeTime.FirstOrDefault() == 0)
        {
            freeTime.RemoveAt(0);
        }

        if (freeTime.Count < k + 1)
        {
            return freeTime.Sum();
        }

        int currSum = 0;

        // First window
        for (int i = 0; i < k + 1; i++)
        {
            currSum += freeTime[i];
        }

        int longest = currSum;

        //Slide the window
        for (int i = k + 1; i < freeTime.Count; i++)
        {
            currSum += freeTime[i] - freeTime[i - k + 1];
            longest = Math.Max(longest, currSum);
        }

        return longest;
    }
}