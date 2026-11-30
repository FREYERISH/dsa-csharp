namespace Solutions.Warmup;

// First Unique Character in a String (Easy)
// https://leetcode.com/problems/first-unique-character-in-a-string/
// On LeetCode, the method is called: FirstUniqChar  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Two passes over the string.
//   2. Pass 1: count every character with a Dictionary<char, int> (your 'germany' drill).
//   3. Pass 2: loop over the string again BY INDEX. The first character whose count is 1: return its index. None: return -1.
public class FirstUniqueCharacter
{
    public int Solve(string s)
    {
        Dictionary<char, int> seen = new Dictionary<char, int>();

        foreach(char n in s)
        {
            if (seen.ContainsKey(n))
            {
                seen[n]++;
            }
            else
            {
                seen[n] = 1;
            }
        }

        for(int  i = 0; i < s.Length; i++)
        {
            if(seen[s[i]] == 1)
            {
                return i;
            }        
        }
        return -1;
    }
}
