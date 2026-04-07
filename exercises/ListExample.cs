using System;
using System.Collections;

class Program
{
    public static void SortNumbers()
    {
        var i = 5;
        var numbers = new List<int>();
        Console.WriteLine("Enter {0} numbers to sort. Hit enter after entering the number.", i);
        while(i > 0)
        {
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }
            else if (numbers.Contains(Convert.ToInt32(input)))
            {
                Console.WriteLine("Duplicate number entered. Please enter a unique number.");
                continue;
            }
            numbers.Add(Convert.ToInt32(input));
            i--;
        }
        
        numbers.Sort();
        
        Console.WriteLine("Sorted numbers: " + string.Join(", ", numbers));
    }

    public static void ReverseName()
    {
        Console.Write("Enter your name: ");
        var name = Console.ReadLine();
        var reversedName = string.Empty;
        
        for (var i = name.Length - 1; i >= 0; i--)
        {
            reversedName += name[i];
        }
        
        Console.WriteLine(string.Format("Reversed name: {0}", reversedName));
    }

    public static void DisplayLikes()
    {
        var names = new List<string>();
        
        while (true)
        {
            Console.Write("Enter the name (blank to exit):");
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                break;
            }
            names.Add(input);
        }

        if (names.Count > 2)
        {
            Console.WriteLine(string.Format("{0}, {1} and {2} others like your post.", names[0], names[1], names.Count - 2));
        }
        else if (names.Count == 2)
        {
            Console.WriteLine(string.Format("{0} and {1} like your post.", names[0], names[1]));
        }
        else if (names.Count == 1)
        {
            Console.WriteLine(string.Format("{0} likes your post.", names[0]));
        }
        else
        {
            Console.WriteLine("No one likes your post.");
        }
    }

    public static void Main()
    {
        Program.DisplayLikes();
        Program.ReverseName();
        Program.SortNumbers();
    }
}