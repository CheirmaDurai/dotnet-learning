using Entities;

namespace LINQ
{
    class LambdaGrouping : ISamples
    {
        public void Samples()
        {
            var buyers = new List<Buyer>()
            {
                new Buyer { Id = 1, Name = "Mano", Type = "Retailer", City = "Chennai", State = "Tamil Nadu", Country = "India" },
                new Buyer { Id = 2, Name = "Cheirmadurai", Type = "Wholesaler", City = "Chennai", State = "Tamil Nadu", Country = "India" },
                new Buyer { Id = 3, Name = "Pravin", Type = "Retailer", City = "Bangalore", State = "Karnataka", Country = "India" },
                new Buyer { Id = 4, Name = "Saravanan", Type = "Wholesaler", City = "Chennai", State = "Tamil Nadu", Country = "India" },
                new Buyer { Id = 5, Name = "Mari", Type = "Retailer", City = "Bangalore", State = "Karnataka", Country = "India" }
            };

            Console.WriteLine(new string('-', 75));
            // Group by city using lambda operator
            var groupedByCity = buyers.OrderBy(b => b.Name)
                                .GroupBy(b => b.City)
                                .OrderBy(g => g.Key);
            foreach (var group in groupedByCity) {
                Console.WriteLine($"City: { group.Key }");
                foreach (var buyer in group)                {
                    Console.WriteLine($"  Name: { buyer.Name }, Type: { buyer.Type }");
                }
            }

            Console.WriteLine(new string('-', 75));
            // Group by multiple keys
            var groupedByMultipleKeys = buyers.OrderBy(b => b.Name)
                                .GroupBy(b => new { b.City, b.Type })
                                .OrderByDescending(g => g.Count());
            foreach (var group in groupedByMultipleKeys) {
                Console.WriteLine($"Key: { group.Key }");
                foreach (var buyer in group)                {
                    Console.WriteLine($"  Name: { buyer.Name }");
                }
            }

            Console.WriteLine(new string('-', 75));
            // Group by custom key
            var groupByCustomKey = buyers.GroupBy(b => b.Type == "Retailer" ? "Retailers" : "Wholesalers")
                                        .Select(g => new { Type = g.Key, Count = g.Count(), items = g })
                                        .OrderByDescending(g => g.Count);
            foreach (var group in groupByCustomKey) {
                Console.WriteLine($"Key: { group.Type }, Count: { group.Count }");
                foreach(var buyer in group.items) {
                    Console.WriteLine($"\tName: { buyer.Name }, City: { buyer.City }");
                }
            }

            Console.WriteLine(new string('-', 75));
            // Anonymous function
            var groupingWithAnonymousFunction = buyers.GroupBy(b =>
            {
                return b.Type == "Retailer" ? "Retailers" : "Wholesalers";
            })
            .Select(g => new { Type = g.Key, Count = g.Count(), items = g })
            .OrderByDescending(g => g.Count);

            foreach (var group in groupingWithAnonymousFunction) {
                Console.WriteLine($"Key: { group.Type }, Count: { group.Count }");
                foreach(var buyer in group.items) {
                    Console.WriteLine($"\tName: { buyer.Name }, City: { buyer.City }");
                }
            }
        }
    }
}