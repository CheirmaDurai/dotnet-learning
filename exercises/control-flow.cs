using System;

class Program
{
    public static void FindMaxOfString()
    {
        Console.Write("Enter a list of numbers separated by commas: ");
        var input = Console.ReadLine();
        var numbers = input.Split(',');
        var max = Convert.ToInt32(numbers[0]);
        
        foreach (var number in numbers)
        {
            var value = Convert.ToInt32(number);
            if (value > max)
            {
                max = value;
            }
        }
        
        Console.WriteLine(string.Format("The maximum number is: {0}", max));
    }

    public static void CalculateFactorial()
    {
        Console.Write("Enter a number to calculate its factorial: ");
        var number = Convert.ToInt32(Console.ReadLine());
        var factorial = 1;
        for (var i = number; i >= 1; i--)
        {
            factorial *= i;
        }
        
        Console.WriteLine(string.Format("{0}! = {1}", number, factorial));
    }

    public static void CalculateSumOfInputs()
    {
        Console.Write("Enter numbers to calculate their sum (type 'ok' to finish): ");
        
        var sum = 0;
        while(true)
        {
            var input = Console.ReadLine();
            if (string.Equals(input, "ok", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }
            sum += Convert.ToInt32(input);
        }
        
        Console.WriteLine(string.Format("Sum of entered numbers: {0}", sum));
    }

    public static void DisplayCount()
    {
        var count = 0;
        var i = 1;
        while (i <= 100)
        {
            if (i % 3 == 0)
            {
                count++;
            }
            i++;
        }
        
        Console.WriteLine(string.Format("Count of numbers divisible by 3: {0} between 1 and 100", count));
    }

    public static void Main()
    {
        int number1;
        int number2;
        Console.WriteLine("Enter the first number: ");
        number1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the second number: ");
        number2 = Convert.ToInt32(Console.ReadLine());
        if (number1 > number2)
        {
            Console.WriteLine("The first number is greater than the second number.");
        }
        else if (number1 < number2)
        {
            Console.WriteLine("The first number is less than the second number.");
        }
        else
        {
            Console.WriteLine("Both numbers are equal.");
        }

        Program.DisplayCount();
        Program.CalculateSumOfInputs();
        Program.CalculateFactorial();
        Program.FindMaxOfString();
    }
}