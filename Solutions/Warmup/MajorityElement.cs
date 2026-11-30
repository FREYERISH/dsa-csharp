namespace Solutions.Warmup;

// Majority Element (Easy)
// https://leetcode.com/problems/majority-element/
// On LeetCode, the method is called: MajorityElement  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. The majority element appears MORE than nums.Length / 2 times.
//   2. Count with a Dictionary<int, int>, exactly like Number of Good Pairs.
//   3. As soon as a count goes above nums.Length / 2, return that number.
public class MajorityElement
{
    public int Solve(int[] nums)
    {
        int candidate = 0;
        int count = 0;
        foreach(int n in nums){
            if(count == 0 ){
                candidate = n;
            }
            
            if(n == candidate){
            count++;
            }else{
                count--;
            }
            
        }
        return candidate;
    }
}
