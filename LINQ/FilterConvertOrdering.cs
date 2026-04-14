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

            List<ICity> person = new List<ICity>()
            {
                new Buyer { Id = 1, Name = "Mano", Type = "Retailer", City = "Chennai", State = "Tamil Nadu", Country = "India" },
                new Buyer { Id = 2, Name = "Saravanan", Type = "Wholesaler", City = "Chennai", State = "Tamil Nadu", Country = "India" },
                new Supplier { Id = 1, Name = "Suresh", Type = "Retailer", City = "Chennai", State = "Tamil Nadu", Country = "India" },
                new Supplier { Id = 2, Name = "Anbu", Type = "Wholesaler", City = "Chennai", State = "Tamil Nadu", Country = "India" },
                new Supplier { Id = 2, Name = "Sankar", Type = "Wholesaler", City = "Chennai", State = "Tamil Nadu", Country = "India" },
                new Supplier { Id = 3, Name = "Pravin", Type = "Retailer", City = "Chennai", State = "Tamil Nadu", Country = "India" },
            };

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

            Console.WriteLine(new string('-', 75));
            var suppliers = person.OfType<Supplier>().ToList();
            Console.WriteLine($"Number of suppliers in person list: { suppliers.Count } ");
            var convertedSuppliers = person.OfType<Buyer>()
                                    .ToList()
                                    .ConvertAll(b =>
                                        new Supplier
                                        {
                                            Id = b.Id,
                                            Name = b.Name + " (Converted to Supplier from Buyer)",
                                            Type = b.Type,
                                            City = b.City,
                                            State = b.State,
                                            Country = b.Country
                                        }
                                    );
            Console.WriteLine($"Converted suppliers: { convertedSuppliers.Count } ");

            Console.WriteLine(new string('-', 75));
            // LINQ Method syntax to concatenate two lists and order by single key
            var allSuppliers = suppliers.Concat(convertedSuppliers)
                                        .OrderBy(s => s.Id);
            Console.WriteLine($"Single key ordering - Total suppliers after concatenation: { allSuppliers.Count() } ");
            foreach(var supplier in allSuppliers) {
                Console.WriteLine($"Id: { supplier.Id }, Supplier Name: { supplier.Name }, City: { supplier.City }");
            }

            Console.WriteLine(new string('-', 75));
            // LINQ Method syntax to concatenate two lists and order by multiple keys
            var allSuppliers2 = suppliers.Concat(convertedSuppliers)
                                        .OrderBy(s => s.Id)
                                        .ThenBy(s => s.Name);
            Console.WriteLine($"Multiple key ordering - Total suppliers after concatenation: { allSuppliers2.Count() } ");
            foreach(var supplier in allSuppliers2) {
                Console.WriteLine($"Id: { supplier.Id }, Supplier Name: { supplier.Name }, City: { supplier.City }");
            }

            Console.WriteLine(new string('-', 75));
            // List method to add range of items to existing list
            suppliers.AddRange(convertedSuppliers);
            Console.WriteLine($"Total suppliers after conversion: { suppliers.Count } ");
            foreach(var supplier in suppliers) {
                Console.WriteLine($"Id: { supplier.Id }, Supplier Name: { supplier.Name }, City: { supplier.City }");
            }
        }
    }
}