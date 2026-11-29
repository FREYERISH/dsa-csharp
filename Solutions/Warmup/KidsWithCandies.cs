namespace Solutions.Warmup;

// Kids With the Greatest Number of Candies (Easy)
// https://leetcode.com/problems/kids-with-the-greatest-number-of-candies/
// On LeetCode, the method is called: KidsWithCandies  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Two passes. First loop: find the biggest number in candies.
//   2. Second loop: for each kid, is candies[i] + extraCandies >= that biggest number?
//   3. Add true or false to a List<bool> and return it.
public class KidsWithCandies
{
    public IList<bool> Solve(int[] candies, int extraCandies)
    {
        bool[] ans = new bool[candies.Length];
        int max = 0;
        for(int i=0; i < candies.Length; i++)
        {
            if(candies[i] > max)
            {
                max = candies[i];
            }
        }
        for(int i = 0; i < candies.Length; i++)
        {
            
            if(candies[i] + extraCandies <  max)
            {
                
                ans[i] = false;
                
            }
            else
            {
                ans[i] = true;
            }
            
        }
        return ans.ToList();
    }
}
