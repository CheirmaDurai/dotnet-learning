// C# to illustrate the concept of non-generic collection using Queue
using System;
using System.Collections;

class QueueExample
{
    // Driver code
    public static void Main()
    {

        // Creating a Queue
        Queue myQueue = new Queue();

        // Inserting the elements into the Queue
        myQueue.Enqueue("C#");
        myQueue.Enqueue("PHP");
        myQueue.Enqueue("Perl");
        myQueue.Enqueue("Java");
        myQueue.Enqueue("C");

        // Displaying the count of elements
        // contained in the Queue
        Console.Write("Total number of elements present in the Queue are: ");

        Console.WriteLine(myQueue.Count);

        // Displaying the beginning element of Queue
        Console.WriteLine("Beginning Item is: " + myQueue.Peek());
        foreach (var item in myQueue)
        {
            Console.WriteLine($"Queue item: {item}"); 
        }

        Stack stack = new Stack();
        // Inserting the elements into the Stack
        stack.Push("C#");
        stack.Push("PHP");
        stack.Push("Perl");
        stack.Push("Java");
        stack.Push("C");
        Console.WriteLine($"Stack count: {stack.Count}");

        Console.WriteLine($"Stack last item {stack.Pop()}");
        Console.WriteLine($"Stack count: {stack.Count}");
    }
}