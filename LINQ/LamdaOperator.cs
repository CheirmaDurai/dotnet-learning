using Entities;

namespace LINQ
{
    class LambdaOperator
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

            // Filter all buyers from Chennai using lambda operator
            var chennaiBuyers = buyers.Where(b => b.City == "Chennai");
            Console.WriteLine("Buyers from Chennai:");
            foreach (var buyer in chennaiBuyers) {
                Console.WriteLine($"Name: { buyer.Name }, Type: { buyer.Type }");
            }

            Console.WriteLine(new string('-', 75));
            var chennaiAnonymousBuyers = buyers.Where(b => b.City == "Chennai")
                                        .OrderByDescending(b => b.Name)
                                        .Select(b => new { b.Name });
            Console.WriteLine("Lambda operator with Where, Order by, and Select:");
            foreach (var buyer in chennaiAnonymousBuyers) {
                Console.WriteLine($"Name: { buyer.Name }");
            }

            Console.WriteLine(new string('-', 75));
            buyers.ForEach(b => Console.WriteLine($"Name: { b.Name }"));

            Console.WriteLine(new string('-', 75));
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
            var groupByCustomKey = buyers.GroupBy(b => b.Type == "Retailer" ? "Retailers" : "Wholesalers")
                                        .Select(g => new { Type = g.Key, Count = g.Count(), items = g })
                                        .OrderByDescending(g => g.Count);
            foreach (var group in groupByCustomKey) {
                Console.WriteLine($"Key: { group.Type }, Count: { group.Count }");
                foreach(var buyer in group.items)                {
                    Console.WriteLine($"\tName: { buyer.Name }, City: { buyer.City }");
                }
            }
        }
    }
}