namespace Solutions.Warmup;

// Move Zeroes (Easy)
// https://leetcode.com/problems/move-zeroes/
// On LeetCode, the method is called: MoveZeroes  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Change the array in place, like Reverse String. Keep the non-zero numbers in their original order.
//   2. Keep a pointer 'write' = 0: the next place a non-zero number should go.
//   3. Loop with i over the array. When nums[i] isn't 0, copy it to nums[write] and move write forward.
//   4. After the loop, fill everything from write to the end with 0.
public class MoveZeroes
{
    public void Solve(int[] nums)
    {
        int write = 0;

        for(int i=0;i<nums.Length;i++){
            if(nums[i] != 0){
                nums[write] = nums[i];
                write++;
            }
        }

        for(int i = write; i<nums.Length;i++){
            nums[i] = 0;
        }

    }
}
