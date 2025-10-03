
using System.Linq.Expressions;
using System.Numerics;

namespace LeetCode;
// TODO
public static class Solution1290
{
    public static int GetDecimalValue(ListNode head)
    {
        List<int> list = [];

        while (head != null)
        {
            list.Add(head.val);
            head = head.next;
        }

        int sum = 0;

        while (list.Count() > 0)
        {

            sum += list[0] * (int)Math.Pow(2, list.Count() - 1);
            list.RemoveAt(0);
        }


        return sum;
    }
}