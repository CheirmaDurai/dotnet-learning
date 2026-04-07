using System;
using System.Collections;

class Program
{
    public static void ArrListExample()
    {
        // ArrayList is a non-generic collection that can hold items of any type.
        // It stores elements as objects, which means that when you add a value type (like int, double, etc.) to an ArrayList,
        // it is boxed (wrapped in an object). When you retrieve the value, it needs to be unboxed back to its original type.
        ArrayList list = new ArrayList();
        list.Add(1); // Boxing happens here. Implicit conversion of value type to object type
        list.Add("Hello");
        list.Add(3.14);
        
        Console.WriteLine("ArrayList contents:");
        foreach (var item in list)
        {
            Console.WriteLine($"{item.GetType()}: {item}");
        }

        Console.WriteLine(2 + (int)list[0]); // Unboxing happens here. Explicit conversion of object type to value type
    }

    public static void Main()
    {
        Program.ArrListExample();
    }
}