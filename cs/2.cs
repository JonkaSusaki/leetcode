
using System.Linq.Expressions;
using System.Numerics;

namespace LeetCode;

public static class Solution2
{
    public static ListNode? AddTwoNumbers(ListNode l1, ListNode l2)
    {
        ListNode dummy = new();
        ListNode LN = dummy;

        int rem = 0;

        while (l1 != null || l2 != null || rem > 0)
        {
            int shouldBe = rem;

            if (l1 != null)
            {
                shouldBe += l1.val;
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                l1 = l1.next;
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
            }

            if (l2 != null)
            {
                shouldBe += l2.val;
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                l2 = l2.next;
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
            }

            rem = shouldBe / 10;

            int val = shouldBe % 10;

            ListNode newLN = new(val);
            LN.next = newLN;
            LN = LN.next;
        }

        return dummy.next;
    }
}