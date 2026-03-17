using System;

class Program
{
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
    }
}