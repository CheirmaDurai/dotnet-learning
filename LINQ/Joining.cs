using Entities;

namespace LINQ
{
    class Joining
    {
        public void Samples()
        {
            var buyers = new List<Buyer>()
            {
                new Buyer { Id = 1, Name = "Mano", City = "Chennai", State = "Tamil Nadu", Country = "India" },
                new Buyer { Id = 2, Name = "Cheirmadurai", City = "Chennai", State = "Tamil Nadu", Country = "India" },
                new Buyer { Id = 3, Name = "Pravin", City = "Bangalore", State = "Karnataka", Country = "India" },
                new Buyer { Id = 4, Name = "Saravanan", City = "Chennai", State = "Tamil Nadu", Country = "India" },
                new Buyer { Id = 5, Name = "Mari", City = "Bangalore", State = "Karnataka", Country = "India" }
            };

            var suppliers = new List<Supplier>()
            {
                new Supplier { Id = 1, Name = "Supplier A", City = "Chennai", State = "Tamil Nadu", Country = "India" },
                new Supplier { Id = 2, Name = "Supplier B", City = "Bangalore", State = "Karnataka", Country = "India" },
                new Supplier { Id = 3, Name = "Supplier C", City = "Mumbai", State = "Maharashtra", Country = "India" },
                new Supplier { Id = 4, Name = "Supplier D", City = "Chennai", State = "Tamil Nadu", Country = "India" },
                new Supplier { Id = 5, Name = "Supplier E", City = "Bangalore", State = "Karnataka", Country = "India" }
            };

            // Inner Join
            var innerJoinResult =
                from buyer in buyers
                join supplier in suppliers on buyer.City equals supplier.City
                select new { BuyerName= buyer.Name, SupplierName= supplier.Name, buyer.City };

            Console.WriteLine("Inner Join Result:");
            foreach (var item in innerJoinResult)
            {
                Console.WriteLine($"Buyer: {item.BuyerName}, Supplier: {item.SupplierName}, City: {item.City}");
            }

        }
    }
}