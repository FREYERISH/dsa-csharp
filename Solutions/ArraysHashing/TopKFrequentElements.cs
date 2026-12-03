namespace Solutions.ArraysHashing;

// Top K Frequent Elements (Medium)
// https://leetcode.com/problems/top-k-frequent-elements/
// On LeetCode, the method is called: TopKFrequent  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Step 1: count each number with a Dictionary<int, int>.
//   2. Step 2 (simple): sort the dictionary entries by count, descending, and take k. That's O(n log n).
//   3. Step 2 (better, O(n)): bucket sort. Make a list for every possible count 0..n, put each number in buckets[count], then walk from the highest bucket down.
public class TopKFrequentElements
{
    public int[] Solve(int[] nums, int k)
    {
         Dictionary <int,int> seen = new Dictionary<int,int>();
        List<int>[] buckets = new List<int>[nums.Length+1];

       foreach(int n in nums){
        if(seen.ContainsKey(n)){
            seen[n]++;
        }else{
            seen[n] = 1;
        }
       } 

       foreach(var pair in seen){
            int number = pair.Key;
            int count = pair.Value;

            if(buckets[count] == null)
            {
                buckets[count] = new List<int>();
            }
            buckets[count].Add(number);
       }

       List<int> result = new List<int>();

       for(int c = buckets.Length - 1 ; c>=0 ; c--){
        if(buckets[c] != null){
            result.AddRange(buckets[c]);
        }
        if(result.Count>=k) break;
       } 

       return result.Take(k).ToArray();
    }
}
