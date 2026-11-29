namespace Solutions.Warmup;

// Single Number (Easy)
// https://leetcode.com/problems/single-number/
// On LeetCode, the method is called: SingleNumber  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Every number appears twice except one. Find it.
//   2. Dictionary version: count every number (your counting pattern), then find the key whose count is 1.
//   3. Bonus, after it passes: there is an O(1)-space trick using XOR (^). Look it up only once your Dictionary version works.
public class SingleNumber
{
    public int Solve(int[] nums)
    {
        int result = 0;
        foreach(int n in nums)
        {
            result ^= n;
        }
        return result;
    }
}
