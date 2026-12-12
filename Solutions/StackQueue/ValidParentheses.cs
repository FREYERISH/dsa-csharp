namespace Solutions.StackQueue;

// Valid Parentheses (Easy)
// https://leetcode.com/problems/valid-parentheses/
// On LeetCode, the method is called: IsValid  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Stack<char>: push every opening bracket.
//   2. On a closing bracket, the stack must not be empty AND its top must be the matching opener. Pop it.
//   3. At the end, the stack must be empty (otherwise something was never closed).
public class ValidParentheses
{
    public bool Solve(string s)
    {

        var pairs = new Dictionary<char, char>
        {
            { ')', '(' },
            { ']', '[' },
            { '}', '{' }
        };
        var stack = new Stack<char>();

        foreach (char c in s)
        {
            if (pairs.ContainsKey(c))         
            {
                if(stack.Count == 0 || stack.Peek() != pairs[c]) return false;
                stack.Pop();
            }
            else                               
            {
                stack.Push(c);
            }
        }

        return stack.Count == 0;
    }
}
