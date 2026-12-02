namespace Solutions.Warmup;

// Remove Duplicates from Sorted Array (Easy)
// https://leetcode.com/problems/remove-duplicates-from-sorted-array/
// On LeetCode, the method is called: RemoveDuplicates  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. The array is sorted, so duplicates sit next to each other.
//   2. Same 'write' pointer idea as Move Zeroes. Start write = 1 (the first number always stays).
//   3. Loop i from 1. If nums[i] is different from nums[i - 1], it's new: copy it to nums[write] and move write forward.
//   4. Return write: the number of unique values. Only the first 'write' slots are checked.
public class RemoveDuplicatesFromSortedArray
{
    public int Solve(int[] nums)
    {
       int write =1 ;
        for(int i = 1 ; i<nums.Length;i++){
            if(nums[i] != nums[i-1]){
                nums[write] = nums[i];
                write++;
            }
        }
        return write;
    }
}
