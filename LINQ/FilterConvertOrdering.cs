using Entities;

namespace LINQ
{
    class FilterConvertOrdering : ISamples
    {
        public void Samples()
        {
            object[] mixedArray = { 1, "two", 3.0, "four", 5, "six" };
            int[] numbers = { 1, 2, 3, 4, 5, 6 };

            List<int> intList = new List<int>();

            var filteredNumbers = mixedArray.OfType<int>();
            Console.WriteLine($"Filtered integers from mixed array: { string.Join(", ", filteredNumbers) }");

            intList = mixedArray.Where(item => item is int).Cast<int>().ToList();
            Console.WriteLine($"Filtered integers using Where and Cast: { string.Join(", ", intList) }");

            var filteredByQuerySyntax = from item in mixedArray
                                        where item is int
                                        select item;
            Console.WriteLine($"Filtered integers using query syntax: { string.Join(", ", filteredByQuerySyntax) }");

            var filterWithLet = from item in mixedArray
                                where item is int
                                let number = (int)item
                                where number > 1
                                select number;
            Console.WriteLine($"Filtered integers with let keyword using query syntax:{ string.Join(", ", filterWithLet) }");
        }
    }
}