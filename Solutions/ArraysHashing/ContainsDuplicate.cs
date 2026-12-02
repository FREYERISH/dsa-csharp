namespace Solutions.ArraysHashing;

// Contains Duplicate (Easy)
// https://leetcode.com/problems/contains-duplicate/
// On LeetCode, the method is called: ContainsDuplicate  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. You did this in the collections drill!
//   2. HashSet<int>: if the number is already in the set, return true.
//   3. Tip: HashSet.Add returns false when the item was already there.
public class ContainsDuplicate
{
    public bool Solve(int[] nums)
    {
        HashSet<int> seen = new HashSet<int>();

        foreach(int n in nums)
        {
            if (seen.Contains(n))
            {
                return true;
            }
            else
            {
                seen.Add(n);
            }
        }
        return false;
    }
}
