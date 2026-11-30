namespace Solutions.Warmup;

// Ransom Note (Easy)
// https://leetcode.com/problems/ransom-note/
// On LeetCode, the method is called: CanConstruct  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Each letter in the magazine can be used only once.
//   2. Count the magazine's letters with a Dictionary<char, int>.
//   3. Loop over ransomNote. For each letter: if it's missing or its count is 0, return false. Otherwise use one up (count - 1).
//   4. Made it to the end? Return true.
public class RansomNote
{
    public bool Solve(string ransomNote, string magazine)
    {
        Dictionary<char,int> mag = new Dictionary<char, int>();

        foreach(char m in magazine)
        {
            if (mag.ContainsKey(m))
            {
                mag[m]++;
            }
            else
            {
                mag[m] = 1;
            }
        }
        foreach(char n in ransomNote)
        {
            if (!mag.ContainsKey(n) || mag[n] == 0)
            {
                return false;
            }
            mag[n]--;
        }
        return true;



    }
}
