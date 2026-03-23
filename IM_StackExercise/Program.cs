using StackExercise;

namespace IM_StackExercise
{
    class Program
    {
        static void Main(string[] args)
        {
            Stack stack = new Stack();
            stack.Push(10);
            stack.Push(20);
            Console.WriteLine(stack.getCount()); // Output: 2
            Console.WriteLine(stack.Pop());
            Console.WriteLine(stack.getCount());
            Console.WriteLine(stack.Pop());
            Console.WriteLine(stack.Pop());
            stack.Push(null); // This will throw an exception
        }
    }
}