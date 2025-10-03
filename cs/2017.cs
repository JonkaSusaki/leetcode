
namespace LeetCode;

public static class Solution2017
{
    private static int[] RemoveFirstAndLastItem(int[] array)
    {
        return array.Skip(1).ToArray()[..^1];
    }
    public static long GridGame(int[][] grid)
    {
        int[] grid0 = grid[0].Skip(1).ToArray();
        int[] grid1 = grid[1][..^1];

        long row1Sum = grid0.Sum();
        long row2Sum = grid1.Sum();

        long robot2Sum = row1Sum < row2Sum ? row2Sum : row1Sum;

        for (int i = 0; i < grid[0].Length; i++)
        {
            long row1SumAfterRobot1 = grid[0].Skip(i + 1).Sum();
            long row2SumAfterRobot1 = grid[1].Skip(i + 1).Sum();

            long shouldBe = row1SumAfterRobot1 > row2SumAfterRobot1 ? row1SumAfterRobot1 : row2SumAfterRobot1;

            if (robot2Sum > shouldBe)
            {
                robot2Sum = shouldBe;
            }
        }

        return robot2Sum;
    }
}