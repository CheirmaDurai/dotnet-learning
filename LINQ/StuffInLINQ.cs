using Entities;

namespace LINQ
{
    class StuffInLINQ : ISamples
    {
        public IEnumerable<int> GenerateNumbers(int count)
        {
            for (int i = 1; i <= count; i++)
            {
                yield return i * i; // Return squares of numbers from 1 to count
            }
        }

        public void Samples()
        {
            var numbers = Enumerable.Range(1, 10);
            Console.WriteLine($"Numbers: {string.Join(", ", numbers)}");
            var evenNumbers = numbers.Where(n => n % 2 == 0);
            Console.WriteLine($"Even Numbers: {string.Join(", ", evenNumbers)}");
            var oddNumbers = numbers.Where(n => n % 2 != 0);
            Console.WriteLine($"Odd Numbers: {string.Join(", ", oddNumbers)}");

            var defaultValues = Enumerable.Repeat("Default", 5);
            Console.WriteLine($"Default Values: {string.Join(", ", defaultValues)}");
            var repeatedNumbers = Enumerable.Repeat(0, 5);
            Console.WriteLine($"Repeated Numbers: {string.Join(", ", repeatedNumbers)}");

            var generatedNumbers = Enumerable.Range(1, 5).Select(n => n * n);
            Console.WriteLine($"Generated Numbers (squares): {string.Join(", ", generatedNumbers)}");
            var generatedByYield = GenerateNumbers(5);
            Console.WriteLine($"Generated Numbers (squares): {string.Join(", ", generatedByYield)}");

            var duplicateNumbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };
            var distinctNumbers = duplicateNumbers.Distinct();
            Console.WriteLine($"Distinct Numbers: {string.Join(", ", distinctNumbers)}");
            var intersectionNumbers = numbers.Intersect(evenNumbers);
            Console.WriteLine($"Intersection Numbers: {string.Join(", ", intersectionNumbers)}");
            var unionNumbers = oddNumbers.Union(evenNumbers);
            Console.WriteLine($"Union Numbers: {string.Join(", ", unionNumbers)}");
            var exceptNumbers = numbers.Except(evenNumbers);
            Console.WriteLine($"Except Numbers (odd numbers): {string.Join(", ", exceptNumbers)}");

            var numberList = new List<int> { 1, 2, 2, 3, 3, 3, 4, 5, 6, 2, 4, 1, 5, 8, 7, 10 };
            var skippedNumbers = numberList.Skip(5);
            Console.WriteLine($"Skipped first 5 numbers: {string.Join(", ", skippedNumbers)}");
            var takenNumbers = numberList.Take(5);
            Console.WriteLine($"Taken first 5 numbers: {string.Join(", ", takenNumbers)}");
            var skippedWhileNumbers = numberList.SkipWhile(n => n < 4);
            Console.WriteLine($"Skipped while number is less than 4: {string.Join(", ", skippedWhileNumbers)}");
            var takenWhileNumbers = numberList.TakeWhile(n => n < 4);
            Console.WriteLine($"Taken while number is less than 4: {string.Join(", ", takenWhileNumbers)}");

            var skipTakeNumbers = numberList.SkipWhile(n => n < 4).TakeWhile(n => n > 4);
            Console.WriteLine($"Skip while less than 4 and take while greater than 4: {string.Join(", ", skipTakeNumbers)}");

            var chunkedNumbers = numberList.Chunk(5);
            Console.WriteLine("Chunked Numbers:");
            foreach (var (index, chunk) in chunkedNumbers.Index())
            {
                Console.WriteLine($"Chunk {index}: {string.Join(", ", chunk)}");
            }

            var concatenatedNumbers = numberList.Concat(oddNumbers).ToList();
            Console.WriteLine($"Concatenated Numbers: {string.Join(", ", concatenatedNumbers)}");

            var aggregateNumbers = numberList.Aggregate(0, (a, b) => a + b);
            Console.WriteLine($"Aggregate Numbers: {aggregateNumbers}");

            var sumNumbers = numberList.Sum();
            Console.WriteLine($"Sum of Numbers: {sumNumbers}");
            var averageNumbers = numberList.Average();
            Console.WriteLine($"Average of Numbers: {averageNumbers}");

            Console.WriteLine($"Min of Numbers: {numberList.Min()}");
            Console.WriteLine($"Max of Numbers: {numberList.Max()}");

            List<Person> persons = new List<Person>()
            {
                new Person(){Name = "Ravin", Age = 5, Height = 2, Weight = 10},
                new Person(){Name = "Durai", Age = 35, Height = 5.3M, Weight = 50},
                new Person(){Name = "Pravin", Age = 16, Height = 4, Weight = 35},
                new Person(){Name = "Raju", Age = 38, Height = 5.5M, Weight = 80},
                new Person(){Name = "Muthu", Age = 18, Height = 5, Weight = 55},
                new Person(){Name = "Saravanan", Age = 25, Height = 6, Weight = 65}
            };
            Console.WriteLine($"Min of Person age: {persons.Min(p => p.Age)}");
            Console.WriteLine($"Max of Person age: {persons.Max(p => p.Age)}");

            Console.WriteLine($"Any person older than 30: {persons.Any(p => p.Age > 30)}");
            Console.WriteLine($"All persons older than 30: {persons.All(p => p.Age > 30)}");
            var person = persons[1];
            Console.WriteLine($"Contains a person with 25 year old: {persons.Contains(person)}");
        }
    }
}