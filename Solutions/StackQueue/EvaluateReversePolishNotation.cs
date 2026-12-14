namespace Solutions.StackQueue;

// Evaluate Reverse Polish Notation (Medium)
// https://leetcode.com/problems/evaluate-reverse-polish-notation/
// On LeetCode, the method is called: EvalRPN  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. Stack<int>. A number gets pushed: int.Parse(token).
//   2. An operator (+ - * /): pop b FIRST, then pop a, and push a op b. The order matters for - and /.
//   3. Integer division in C# already truncates toward zero, which is what LeetCode wants.
public class EvaluateReversePolishNotation
{
    public int Solve(string[] tokens)
    {
        Stack<int> s = new Stack<int>();
        int result = 0;

        for(int i = 0 ; i<tokens.Length; i++){
            if (tokens[i] == "+" || tokens[i] == "-" || tokens[i] == "*" || tokens[i] == "/")
            {
                
                int b = s.Pop();
                int a = s.Pop();
                switch (tokens[i])
                {
                    case "+": result = a + b; break;
                    case "-": result = a - b; break;
                    case "*": result = a * b; break;
                    case "/": result = a / b; break;
                }
                s.Push(result);
            }
            else
            {
                int value = int.Parse(tokens[i]);
                s.Push(value);
            }
        }

        return s.Peek();

    }
}
