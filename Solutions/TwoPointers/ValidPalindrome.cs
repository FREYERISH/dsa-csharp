namespace Solutions.TwoPointers;

// Valid Palindrome (Easy)
// https://leetcode.com/problems/valid-palindrome/
// On LeetCode, the method is called: IsPalindrome  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Two pointers: left at the start, right at the end.
//   2. Skip anything that isn't a letter or digit: char.IsLetterOrDigit(c).
//   3. Compare char.ToLower(s[left]) with char.ToLower(s[right]). Any mismatch means false.
public class ValidPalindrome
{
    public bool Solve(string s)
    {
        int left = 0;
        int right = s.Length - 1;

        while (left < right)
        {
            if (!char.IsLetterOrDigit(s[left]))
            {
                left++;
                continue;
            }
            if (!char.IsLetterOrDigit(s[right]))
            {
                right--;
                continue;
            }
            if(char.ToLower(s[left]) != char.ToLower(s[right]))
            {
                return false;
            }
            left++;
            right--;
            
        }
        return true;
    }
}
