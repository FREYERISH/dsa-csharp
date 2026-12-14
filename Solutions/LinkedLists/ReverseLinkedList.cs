#nullable disable
using Solutions.Common;

namespace Solutions.LinkedLists;

// Reverse Linked List (Easy)
// https://leetcode.com/problems/reverse-linked-list/
// On LeetCode, the method is called: ReverseList  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Draw it on paper first: boxes and arrows.
//   2. Three variables: prev = null, curr = head, and next (saved inside the loop).
//   3. Each step: save next = curr.next, point curr.next back to prev, then move prev and curr one step forward.
//   4. When curr is null, prev is the new head.
public class ReverseLinkedList
{
    public ListNode Solve(ListNode head)
    {
        ListNode curr = head;
        ListNode prev = null;
    

        while(curr != null)
        {
            ListNode next = curr.next;
            curr.next = prev;
            prev = curr;
            curr = next;
        }
        return prev;
    }
}
