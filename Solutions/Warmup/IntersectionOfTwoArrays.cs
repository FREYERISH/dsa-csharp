namespace Solutions.Warmup;

// Intersection of Two Arrays (Easy)
// https://leetcode.com/problems/intersection-of-two-arrays/
// On LeetCode, the method is called: Intersection  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Put all of nums1 into a HashSet<int>.
//   2. Loop over nums2. If a number is in the first set, add it to a SECOND HashSet (the result). A set ignores duplicates for you.
//   3. Return the result set as an array: resultSet.ToArray().
public class IntersectionOfTwoArrays
{
    public int[] Solve(int[] nums1, int[] nums2)
    {
        HashSet<int> first = new HashSet<int>(nums1);
        HashSet<int> result = new HashSet<int>();
        
        foreach(int s in nums2)
        {
            if (first.Contains(s))
            {
                result.Add(s); 
            }
        }
        return result.ToArray();
    }
}
