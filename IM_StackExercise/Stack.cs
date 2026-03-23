using System.Collections;

namespace StackExercise
{
    public class Stack
    {
        private readonly List<object> _stack;

        public Stack()
        {
            _stack = new List<object>();
        }

        public void Push(object? item)
        {
            if (item == null)
            {
                throw new InvalidOperationException("Item cannot be null.");
            }
            _stack.Add(item);
        }

        public object Pop()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Stack is empty.");
            }

            int lastIndex = _stack.Count - 1;
            var item = _stack[lastIndex];
            _stack.RemoveAt(lastIndex);
            return item;
        }

        public void Clear()
        {
            _stack.Clear();
        }

        public bool IsEmpty()
        {
            return _stack.Count == 0;
        }

        public int getCount()
        {
            return _stack.Count;
        }
    }
}