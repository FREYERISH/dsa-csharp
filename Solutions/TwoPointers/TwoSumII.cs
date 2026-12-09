namespace Solutions.TwoPointers;

// Two Sum II - Input Array Is Sorted (Medium)
// https://leetcode.com/problems/two-sum-ii-input-array-is-sorted/
// On LeetCode, the method is called: TwoSum  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. The array is SORTED. Use that instead of a Dictionary.
//   2. left = 0, right = last index. If the sum is too small, move left up; too big, move right down.
//   3. The answer is 1-indexed: return new[] { left + 1, right + 1 }.
public class TwoSumII
{
    public int[] Solve(int[] numbers, int target)
    {
        int left = 0;
        int right = numbers.Length - 1;

        while (left < right)
        {
            int sum = numbers[left] + numbers[right];
            if (sum == target) return new int[] { left + 1, right + 1 };
            else if (sum < target) left++;
            else right--;
        }
        return new int[]{};
    }
}
