
namespace LeetCode;

public static class Solution121
{
    public static int MaxProfit(int[] prices)
    {
        int maxProfit = 0;
        int minBuy = prices[0];

        for (int i = 0; i < prices.Length; i++)
        {
            if (prices[i] > minBuy)
            {
                if ((prices[i] - minBuy) > maxProfit)
                {
                    maxProfit = prices[i] - minBuy;
                }
            }
            else
            {
                minBuy = prices[i];
            }
        }

        return maxProfit;
    }
}