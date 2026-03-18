using System;

namespace Exercises
{
    class Text
    {
        public static bool IsConsecutiveNumbers(string input)
        {
            var numbers = input.Split('-').Select(n => Convert.ToInt32(n)).ToList();
            numbers.Sort();

            for (var i = 1; i < numbers.Count; i++)
            {
                if (numbers[i] != numbers[i - 1] + 1)
                {
                    return false;
                }
            }
            return true;
        }

        public static void ConvertToPascalCase()
        {
            Console.Write("Enter a few words separated by spaces: ");
            var input = Console.ReadLine();
            var words = input.Split(' ');
            var pascalCase = string.Empty;

            foreach (var word in words)
            {
                if (!string.IsNullOrWhiteSpace(word))
                {
                    pascalCase += char.ToUpper(word[0]) + word.Substring(1).ToLower();
                }
            }

            Console.WriteLine(string.Format("Pascal Case: {0}", pascalCase));
        }
    }

    class TimeChecker
    {
        public static void CheckTime()
        {
            Console.Write("Enter a time value (e.g., 14:30): ");
            var input = Console.ReadLine();
            if (DateTime.TryParse(input, out DateTime time))
            {
                Console.WriteLine(string.Format("Valid Time: {0}", time.ToString("HH:mm")));
            }
            else
            {
                Console.WriteLine("Invalid Time");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a series of numbers separated by hyphens: ");
            var input = Console.ReadLine();
            if (Text.IsConsecutiveNumbers(input))
            {
                Console.WriteLine("The numbers are consecutive.");
            }
            else
            {
                Console.WriteLine("The numbers are not consecutive.");
            }

            TimeChecker.CheckTime();
            Text.ConvertToPascalCase();
        }
    }
}