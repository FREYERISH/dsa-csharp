namespace Solutions.Warmup;

// Jewels and Stones (Easy)
// https://leetcode.com/problems/jewels-and-stones/
// On LeetCode, the method is called: NumJewelsInStones  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Put every character of jewels into a HashSet<char>.
//   2. Loop over stones. Each stone that the set Contains is a jewel: count it.
//   3. Note: 'a' and 'A' are different jewels, so don't change the case.
public class JewelsAndStones
{
    public int Solve(string jewels, string stones)
    {
        HashSet<char> ans = new HashSet<char>();
        int count =  0;
        foreach( char j in jewels)
        {
            ans.Add(j);
        }

        foreach(char s in stones)
        {
            if (ans.Contains(s))
            {
                count++;
            }
        }
        return count;
    }
}
