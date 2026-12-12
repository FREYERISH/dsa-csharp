namespace Solutions.StackQueue;

// Implement Queue using Stacks (Easy)
// https://leetcode.com/problems/implement-queue-using-stacks/
// On LeetCode, the class is called: MyQueue  (copy the whole class body)
//
// Before coding, say out loud: your approach, then time and space complexity.
public class MyQueue
{
    // Hints (read one at a time, only if stuck):
    //   1. Use two Stack<int>: an "in" stack and an "out" stack.
    //   2. Push always goes onto the in stack.
    //   3. Pop/Peek: if the out stack is empty, move EVERYTHING from in to out (this reverses the order). Then use out.

    private Stack<int> stack1 = new Stack<int>();
    private Stack<int> stack2 = new Stack<int>();
    public MyQueue()
    {
        
    }

    public void Push(int x)
    {
        stack1.Push(x);
        
    }

    public int Pop()
    {
        if(stack2.Count == 0)
        {
            while (stack1.Count > 0)
            {
                stack2.Push(stack1.Pop());
            }
        }
        return stack2.Pop();
    }

    public int Peek()
    {
        if(stack2.Count == 0)
        {
            while (stack1.Count > 0)
            {
                stack2.Push(stack1.Pop());
            }
        }
        return stack2.Peek();
    }

    public bool Empty()
    {
        if(stack2.Count>0) return false;
        else  return true;
    }
}
