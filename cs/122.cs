
namespace LeetCode;

public static class Solution122
{

    private static int[]? GetValueArrayFromIndex(int[][] array, int index)
    {
        try
        {
            var value = array[index];

            return value;
        }
        catch (Exception err)
        {
            Console.WriteLine(err);
            return null;
        }
    }

    private static int GetValueFromIndex(int[] array, int index)
    {
        try
        {
            var value = array[index];

            return value;
        }
        catch (Exception err)
        {
            Console.WriteLine(err);
            return 0;
        }
    }

    public static int MaxProfit(int[] prices)
    {
        int operationCount = 0;
        // Array of operations that contains arrays for each operation. Where each operation is defined by day of buy and day of sell
        int[][] operations = new int[prices.Length][];

        for (int i = 0; i < prices.Length; i++)
        {

            if (GetValueArrayFromIndex(operations, operationCount) == null)
            {
                operations[operationCount] = new int[2];
                operations[operationCount][0] = i;
            }

            if (
                operationCount > 0
                && prices[operations[operationCount - 1][1]] <= prices[i]
                && prices[operations[operationCount][0]] > prices[operations[operationCount - 1][1]])
            {
                operations[operationCount - 1][1] = i;
            }

            if (prices[operations[operationCount][0]] >= prices[i])
            {
                operations[operationCount][0] = i;
            }
            else
            {
                operations[operationCount][1] = i;
                operationCount++;
            }
        }

        int sum = 0;

        foreach (var op in operations)
        {

            if (op != null && GetValueFromIndex(op, 1) > 0)
            {
                sum += prices[op[1]] - prices[op[0]];
            }
        }

        return sum;
    }
}