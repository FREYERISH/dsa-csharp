using Solutions.Common;

namespace Solutions.TwoPointers;

// 3Sum (Medium)
// https://leetcode.com/problems/3sum/
// On LeetCode, the method is called: ThreeSum  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Sort the array first (Array.Sort).
//   2. Fix one number nums[i], then use Two Sum II's two pointers on the rest to find pairs adding to -nums[i].
//   3. Skip duplicates: if nums[i] == nums[i - 1], continue. After finding a triplet, move left past equal values too.
//   4. Time: O(n^2). Say why.
public class ThreeSum
{
    public IList<IList<int>> Solve(int[] nums)
    {
        Array.Sort(nums);
        var result = new List<IList<int>>();

        for(int i = 0;i<nums.Length - 2; i++)
        {
            int left = i+1;
            int right = nums.Length-1;

            if (i > 0 && nums[i] == nums[i - 1]) continue;

            while (left < right)
            {
                int sum = nums[i] + nums[left] + nums[right];
                

                if(sum == 0) 
                {
                    result.Add(new List<int>{nums[i],nums[left],nums[right]});
                    left++;
                    right--;
                    while (left < right && nums[left] == nums[left - 1]) left++;

                }
                else if(sum>0) {
                    right--;
                }
                else  {
                    left++;
                }
                
            }
        }

        return result;
    }
}
