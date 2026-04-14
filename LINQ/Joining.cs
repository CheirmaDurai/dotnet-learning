using Entities;

namespace LINQ
{
    class Joining : ISamples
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

            // Inner Join
            var innerJoinResult =
                from buyer in buyers
                join supplier in suppliers on buyer.City equals supplier.City
                orderby buyer.City, supplier.Name
                select new { BuyerName= buyer.Name, SupplierName= supplier.Name, buyer.City };
    
            Console.WriteLine("Inner Join Result:");
            foreach (var item in innerJoinResult)
            {
                Console.WriteLine($"City: {item.City}, Supplier: {item.SupplierName}, Buyer: {item.BuyerName}");
            }

            var compositeJoin = 
                from buyer in buyers
                join supplier in suppliers on new { buyer.City, buyer.Type } equals new { supplier.City, supplier.Type }
                orderby buyer.City, supplier.Name
                select new { Buyer = buyer, SupplierName = supplier.Name };

            Console.WriteLine(new string('-', 75));
            Console.WriteLine("Composite Join Result:");
            foreach (var item in compositeJoin)
            {
                Console.WriteLine($"City: {item.Buyer.City}, Type: {item.Buyer.Type}, Supplier: {item.SupplierName}, Buyer: {item.Buyer.Name}");
            }

            var groupJoin = 
                from supplier in suppliers
                join buyer in buyers on supplier.City equals buyer.City into buyerGroup
                orderby buyerGroup.Count() descending, supplier.Name
                select new { Supplier = supplier, Buyers = buyerGroup };

            Console.WriteLine(new string('-', 75));
            Console.WriteLine("Group Join Result:");
            foreach (var item in groupJoin)
            {
                Console.WriteLine($"Supplier City: {item.Supplier.City}, Supplier Name: {item.Supplier.Name}");
                foreach ( var buyer in item.Buyers )
                {
                    Console.WriteLine($"\tBuyer Name: { buyer.Name }");
                }
            }

            // Left outer join. The DefaultIfEmpty() method is used to achieve the left outer join behavior.
            var leftOuterJoin = 
                from supplier in suppliers
                join buyer in buyers on supplier.City equals buyer.City into buyerGroup
                orderby buyerGroup.Count() descending, supplier.Name
                select new 
                {
                    Supplier = supplier,
                    Buyers = buyerGroup.DefaultIfEmpty(
                        new Buyer { Id = 0, Name = "No Buyers", Type = "N/A", City = supplier.City, State = supplier.State, Country = supplier.Country }
                    )
                };

            Console.WriteLine(new string('-', 75));
            Console.WriteLine("Left Outer Join Result:");
            foreach (var item in leftOuterJoin)
            {
                Console.WriteLine($"Supplier City: {item.Supplier.City}, Supplier Name: {item.Supplier.Name}");
                foreach (var buyer in item.Buyers)
                {
                    Console.WriteLine($"\tBuyer Name: { buyer.Name }");
                }
            }

            var innerGroupJoin = 
                from supplier in suppliers
                join buyer in buyers on supplier.City equals buyer.City into buyerGroup
                orderby buyerGroup.Count() descending, supplier.Name
                select new
                {
                    Supplier = supplier,
                    Buyers = from b in buyerGroup
                                orderby b.Name
                                select b
                };

            Console.WriteLine(new string('-', 75));
            Console.WriteLine("Inner Group Join Result:");
            foreach (var item in innerGroupJoin)
            {
                Console.WriteLine($"Supplier City: {item.Supplier.City}, Supplier Name: {item.Supplier.Name}");
                foreach ( var buyer in item.Buyers )
                {
                    Console.WriteLine($"\tBuyer Name: { buyer.Name }");
                }
            }

            var groupJoinAnonymousEmpty = 
                from supplier in suppliers
                join buyer in buyers on supplier.City equals buyer.City into buyerGroup
                orderby buyerGroup.Count() descending, supplier.Name
                from bg in buyerGroup.DefaultIfEmpty()
                select new
                {
                    Supplier = supplier,
                    BuyerName = bg?.Name ?? "No Buyer Found"
                };

            Console.WriteLine(new string('-', 75));
            Console.WriteLine("Group Join with Anonymous object Result:");
            foreach (var item in groupJoinAnonymousEmpty)
            {
                Console.WriteLine($"Supplier City: {item.Supplier.City}, Supplier Name: {item.Supplier.Name}");
                Console.WriteLine($"\tBuyer Name: {item.BuyerName}");
            }
        }
    }
}