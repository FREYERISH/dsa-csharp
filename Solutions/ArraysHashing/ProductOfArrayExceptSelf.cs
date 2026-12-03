namespace Solutions.ArraysHashing;

// Product of Array Except Self (Medium)
// https://leetcode.com/problems/product-of-array-except-self/
// On LeetCode, the method is called: ProductExceptSelf  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. You are NOT allowed to use division.
//   2. answer[i] = (product of everything to the LEFT of i) * (product of everything to the RIGHT of i).
//   3. Pass 1, left to right: store the running left product in answer[i].
//   4. Pass 2, right to left: keep a running right product and multiply it into answer[i].
public class ProductOfArrayExceptSelf
{
    public int[] Solve(int[] nums)
    {
        int n = nums.Length;
        int[] ans = new int[n];

        ans[0] = 1;
        for (int i = 1; i < n; i++)
        {
            ans[i] = ans[i - 1] * nums[i - 1];
        }


        int rightProduct = 1;
        for (int i = n - 1; i >= 0; i--)
        {
            ans[i] = ans[i] * rightProduct;   
            rightProduct = rightProduct * nums[i];  
        }

        return ans;

    }
}
