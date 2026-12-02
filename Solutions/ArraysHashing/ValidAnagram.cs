namespace Solutions.ArraysHashing;

// Valid Anagram (Easy)
// https://leetcode.com/problems/valid-anagram/
// On LeetCode, the method is called: IsAnagram  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Different lengths? Then it can't be an anagram.
//   2. Count each letter: like your 'germany' Dictionary drill, or an int[26] where index = c - 'a'.
//   3. Add 1 for each letter of s, subtract 1 for each letter of t. All counts zero means anagram.
public class ValidAnagram
{
    public bool Solve(string s, string t)
    {
        if (s.Length != t.Length) return false;

        Dictionary<char, int> counts = new Dictionary<char, int>();
        for (int i = 0; i < s.Length; i++)
        {
            counts[s[i]] = counts.GetValueOrDefault(s[i]) + 1;   // add for s
            counts[t[i]] = counts.GetValueOrDefault(t[i]) - 1;   // subtract for t
        }

        foreach (var pair in counts)
        {
            if (pair.Value != 0) return false;
        }
        return true;
    }
}
