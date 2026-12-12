namespace Solutions.StackQueue;

// Min Stack (Medium)
// https://leetcode.com/problems/min-stack/
// On LeetCode, the class is called: MinStack  (copy the whole class body)
//
// Before coding, say out loud: your approach, then time and space complexity.
public class MinStack
{
    // Hints (read one at a time, only if stuck):
    //   1. Use a normal Stack<int> for the values.
    //   2. Use a SECOND Stack<int> that stores "the minimum so far" at each level.
    //   3. Push: push the value, and push Math.Min(value, current minimum) onto the min stack. Pop: pop both.
    private Stack<int> stack = new Stack<int>();  
    private Stack<int> mins = new Stack<int>();  
    public MinStack()
    {
        

    }

    public void Push(int val)
    {
        stack.Push(val);
        if (mins.Count == 0)
        {
            mins.Push(val);                       
        }
        else
        {
            mins.Push(Math.Min(val, mins.Peek()));
        }

    }

    public void Pop()
    {
        stack.Pop();
        mins.Pop(); 
    }

    public int Top()
    {
        return stack.Peek();
    }

    public int GetMin()
    {
        return mins.Peek(); 
    }
}
