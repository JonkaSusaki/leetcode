
using System.Linq.Expressions;
using System.Numerics;

namespace LeetCode;

public static class Solution2099
{
    public class Item
    {
        public int Value { get; set; }
        public int Index { get; set; }
        public Item(int value, int index)
        {
            Value = value;
            Index = index;
        }
    }

    public static int[] MaxSubsequence(int[] nums, int k)
    {
        List<Item> newArr = [];

        for (int i = 0; i < nums.Length; i++)
        {
            Item item = new Item(nums[i], i);
            newArr.Add(item);
        }

        List<Item> newNewArr = newArr.OrderByDescending(x => x.Value).ToList();

        List<Item> lastArr = [];

        for (int i = 0; i < k; i++)
        {
            lastArr.Add(newNewArr[i]);
        }

        return lastArr.OrderBy(x => x.Index).Select(x => x.Value).ToArray();
    }
}