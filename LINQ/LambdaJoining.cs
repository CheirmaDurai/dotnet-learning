using Entities;

namespace LINQ
{
    class LambdaJoining : ISamples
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

            var suppliers = new List<Supplier>()
            {
                new Supplier { Id = 1, Name = "Supplier A", Type = "Retailer", City = "Chennai", State = "Tamil Nadu", Country = "India" },
                new Supplier { Id = 2, Name = "Supplier B", Type = "Wholesaler", City = "Bangalore", State = "Karnataka", Country = "India" },
                new Supplier { Id = 3, Name = "Supplier C", Type = "Retailer", City = "Mumbai", State = "Maharashtra", Country = "India" },
                new Supplier { Id = 4, Name = "Supplier D", Type = "Wholesaler", City = "Chennai", State = "Tamil Nadu", Country = "India" },
                new Supplier { Id = 5, Name = "Supplier E", Type = "Retailer", City = "Bangalore", State = "Karnataka", Country = "India" }
            };

            // Simple Inner Join
            var innerJoin = suppliers.Join(buyers, s => s.City, b => b.City,
                (s, b) => new 
                {
                    SupplierName = s.Name,
                    BuyerName = b.Name,
                    City = s.City
                });
            
            Console.WriteLine("Inner Join Result:");
            foreach (var item in innerJoin)
            {
                Console.WriteLine($"City: {item.City}, Supplier: {item.SupplierName}, Buyer: {item.BuyerName}");
            }

            // Composite inner join
            var compositeJoin = suppliers.Join(buyers,
                s => new { s.City, s.Type },
                b => new { b.City, b.Type },
                (s, b) => new
                {
                    SupplierName = s.Name,
                    BuyerName = b.Name,
                    City = s.City,
                    Type = s.Type
                });
            Console.WriteLine("Composite Join Result:");
            foreach (var item in compositeJoin)
            {
                Console.WriteLine($"City: { item.City }, Type: { item.Type }");
                Console.WriteLine($"\tSupplier Name: { item.SupplierName }");
                Console.WriteLine($"\tBuyer Name: { item.BuyerName }");
            }

            // Group Join
            Console.WriteLine(new string('-', 75));
            var groupJoin = suppliers.GroupJoin(buyers, s => s.City, b => b.City,
                (s, buyerGroup) => new
                {
                    SupplierName = s.Name,
                    City = s.City,
                    Buyers = buyerGroup
                })
                .OrderByDescending(g => g.Buyers.Count());
            Console.WriteLine("Group Join Result:");
            foreach (var item in groupJoin)
            {
                Console.WriteLine($"City: { item.City }, Supplier Name: { item.SupplierName }");
                foreach (var buyer in item.Buyers)
                {
                    Console.WriteLine($"\tBuyer Name: { buyer.Name }");
                }
            }

            // Inner Group Join
            Console.WriteLine(new string('-', 75));
            var groupInnerJoin = suppliers.GroupJoin(buyers, s => s.City, b => b.City,
                (s, buyerGroup) => new
                {
                    SupplierName = s.Name,
                    City = s.City,
                    Buyers = buyerGroup.OrderBy(b => b.Name)
                })
                .OrderByDescending(g => g.Buyers.Count());
            Console.WriteLine("Group Inner Join Result:");
            foreach (var item in groupInnerJoin)
            {
                Console.WriteLine($"City: { item.City }, Supplier Name: { item.SupplierName }");
                foreach (var buyer in item.Buyers)
                {
                    Console.WriteLine($"\tBuyer Name: { buyer.Name }");
                }
            }

            // Left outer join and flattening the grouped result to a one-dimensional sequence using SelectMany
            Console.WriteLine(new string('-', 75));
            var leftOuterJoin = suppliers.GroupJoin(buyers, s => s.City, b => b.City,
                (s, buyerGroup) => new
                {
                    SupplierName = s.Name,
                    City = s.City,
                    Buyers = buyerGroup.OrderBy(b => b.Name)
                })
                .SelectMany(g => g.Buyers.DefaultIfEmpty(), (g, b) => new
                {
                    g.SupplierName,
                    g.City,
                    BuyerName = b?.Name ?? "No Buyer"
                });
            Console.WriteLine("Left Outer Join Result:");
            foreach (var item in leftOuterJoin)
            {
                Console.WriteLine($"City: { item.City }, Supplier Name: { item.SupplierName }, Buyer Name: { item.BuyerName }");
            }

            Console.WriteLine(new string('-', 75));
            var leftOuterJoinAnotherType = suppliers.GroupJoin(buyers, s => s.City, b => b.City,
                (s, buyerGroup) => new
                {
                    SupplierName = s.Name,
                    City = s.City,
                    Buyers = buyerGroup.DefaultIfEmpty(
                        new Buyer()
                        {
                            Id = 0,
                            Name = "No Buyers",
                            Type = "N/A",
                            City = s.City,
                            State = s.State,
                            Country = s.Country
                        }
                    ).OrderBy(b => b.Name)
                });
            Console.WriteLine("Another type of Left Outer Join Result:");
            foreach (var item in leftOuterJoinAnotherType)
            {
                Console.WriteLine($"City: { item.City }, Supplier Name: { item.SupplierName }");
                foreach (var buyer in item.Buyers)
                {
                    Console.WriteLine($"\tBuyer Name: { buyer.Name }");
                }
            }
        }
    }
}