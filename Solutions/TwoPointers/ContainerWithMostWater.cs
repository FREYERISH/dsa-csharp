namespace Solutions.TwoPointers;

// Container With Most Water (Medium)
// https://leetcode.com/problems/container-with-most-water/
// On LeetCode, the method is called: MaxArea  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Area = (right - left) * Math.Min(height[left], height[right]).
//   2. Start with the widest container: left = 0, right = last index.
//   3. Always move the pointer at the SHORTER line. Can you explain why moving the taller one never helps?
public class ContainerWithMostWater
{
    public int Solve(int[] height)
    {
        int left = 0;
        int right = height.Length -1 ;
        int best = 0;
        
        while (left < right)
        {
            int area = Math.Min(height[left], height[right]) * (right - left);
            best = Math.Max(best, area);

            if (height[left] < height[right]) left++;
            else right--;
        }
        return best;

    }
}
