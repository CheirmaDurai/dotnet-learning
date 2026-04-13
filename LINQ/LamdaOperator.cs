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
            foreach (var buyer in chennaiBuyers)            {
                Console.WriteLine($"Name: { buyer.Name }, Type: { buyer.Type }");
            }

            Console.WriteLine(new string('-', 75));
            var chennaiAnonymousBuyers = buyers.Where(b => b.City == "Chennai")
                                        .OrderByDescending(b => b.Name)
                                        .Select(b => new { b.Name });
            Console.WriteLine("Lambda operator with Where, Order by, and Select:");
            foreach (var buyer in chennaiAnonymousBuyers)            {
                Console.WriteLine($"Name: { buyer.Name }");
            }

            Console.WriteLine(new string('-', 75));
            buyers.ForEach(b => Console.WriteLine($"Name: { b.Name }"));
        }
    }
}