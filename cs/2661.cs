
namespace LeetCode;

public static class Solution2661
{
    public static int FirstCompleteIndex(int[] arr, int[][] mat)
    {
        Dictionary<int, int> paintedColumns = [];
        Dictionary<int, int> paintedRows = [];

        // Value => [row, column]
        Dictionary<int, int[]> foundSquares = [];

        for (int i = 0; i < arr.Length; i++)
        {
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            if (foundSquares.TryGetValue(arr[i], out int[] position))
            {
                //Add paintedRow
                if (paintedRows.TryGetValue(position[0], out var rowValue))
                {
                    paintedRows[position[0]] += 1;
                }
                else
                {
                    paintedRows[position[0]] = 1;
                }

                if (paintedRows[position[0]] >= mat[0].Length)
                {
                    return i;
                }

                // Add paintedColumns
                if (paintedColumns.TryGetValue(position[1], out var columnValue))
                {
                    paintedColumns[position[1]] += 1;
                }
                else
                {
                    paintedColumns[position[1]] = 1;
                }

                if (paintedColumns[position[1]] >= mat.Length)
                {
                    return i;
                }
            }
            else
            {
                for (int row = 0; row < mat.Length; row++)
                {
                    for (int column = 0; column < mat[row].Length; column++)
                    {
                        int value = mat[row][column];

                        if (arr[i] == value)
                        {
                            if (paintedColumns.TryGetValue(column, out int var))
                            {
                                paintedColumns[column] += 1;

                            }
                            else
                            {
                                paintedColumns[column] = 1;
                            }

                            if (paintedColumns[column] >= mat[0].Length)
                            {
                                return i;
                            }

                            if (paintedRows.TryGetValue(row, out int var1))
                            {
                                paintedRows[row] += 1;

                            }
                            else
                            {
                                paintedRows[row] = 1;
                            }

                            if (paintedRows[row] >= mat.Length)
                            {
                                return i;
                            }

                            break;
                        }
                        else
                        {
                            foundSquares[value] = [row, column];
                        }

                    }
                }
            }
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
        }


        return 0;
    }
}