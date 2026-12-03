namespace Solutions.ArraysHashing;

// Group Anagrams (Medium)
// https://leetcode.com/problems/group-anagrams/
// On LeetCode, the method is called: GroupAnagrams  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Anagrams become the same word when you sort their letters: "eat" -> "aet", "tea" -> "aet".
//   2. Dictionary<string, List<string>>: sorted word -> all words with that key.
//   3. To sort a string's letters: char[] chars = word.ToCharArray(); Array.Sort(chars); new string(chars).
//   4. Return the dictionary's values as a list of lists.
public class GroupAnagrams
{
    public IList<IList<string>> Solve(string[] strs)
    {
        Dictionary<string, List<string>> groups = new Dictionary<string, List<string>>();

        foreach(var s in strs){
            char[] chars = s.ToCharArray();
            Array.Sort(chars);
            string key = new string(chars);

            if(!groups.ContainsKey(key)){
                groups[key] = new List<string>();
            }

            groups[key].Add(s);
        }

        return new List<IList<string>>(groups.Values);

    }
}
