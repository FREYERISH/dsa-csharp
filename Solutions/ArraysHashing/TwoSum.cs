namespace Solutions.ArraysHashing;

// Two Sum (Easy)
// https://leetcode.com/problems/two-sum/
// On LeetCode, the method is called: TwoSum  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Brute force is two nested loops, O(n^2). Say it out loud, then improve it.
//   2. For each number x you need (target - x). Have you already seen it?
//   3. Dictionary<int, int>: value -> index. Check for the partner first, THEN add the current number.
//   4. Return new[] { partnerIndex, currentIndex }.
public class TwoSum
{
    public int[] Solve(int[] nums, int target)
    {
         Dictionary<int,int> ans = new Dictionary<int,int>();
        int partner = 0;
        for(int i = 0 ; i<nums.Length;i++){
            partner = target - nums[i];
            if(ans.ContainsKey(partner)){
                return new int[] {ans[partner],i} ;
            }else{
                ans[nums[i]] = i; 
            }
        }

        return new int[0];
    }
}
