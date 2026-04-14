namespace LINQ
{
    class Person
    {
        public string? Name;
        public int Age;
        public decimal Weight;
        public decimal Height;
        private decimal _weightInGrams;

        public void DisplayName()
        {
            Console.WriteLine($"Person Name: { this.Name }");
        }

        public void SetWeightInGrams(decimal weight)
        {
            this._weightInGrams = weight * 1000;
        }

        public decimal GetWeightInGram()
        {
            return this._weightInGrams;
        }

        public void DisplayWeightInGram()
        {
            Console.WriteLine($"Person Weight in grams: { this._weightInGrams }");
        }
    }

    class ExecutionTypes : ISamples
    {
        public void Samples()
        {
            List<Person> persons = new List<Person>()
            {
                new Person(){Name = "Ravin", Age = 5, Height = 2, Weight = 10},
                new Person(){Name = "Durai", Age = 35, Height = 5.3M, Weight = 50},
                new Person(){Name = "Pravin", Age = 16, Height = 4, Weight = 35},
                new Person(){Name = "Raju", Age = 38, Height = 5.5M, Weight = 80},
                new Person(){Name = "Muthu", Age = 18, Height = 5, Weight = 55}
            };

            Console.WriteLine("---------------------------------------------");
            Console.WriteLine($"Number of Persons: {persons.Count}");

            var vottingPersons = from p in persons
                                    where p.Age >= 18
                                    orderby p.Name, p.Age
                                    select p;
            // Immediate execution happens by Count() and ToArray()
            Console.WriteLine($"Number of Persons eligle for votting: {vottingPersons.Count()}");
            Person[] vottingPersonArray = vottingPersons.ToArray();

            // Adding one more person to the list, it will be considered in deferred execution
            persons.Add(new Person(){Name = "Saravanan", Age = 25, Height = 6, Weight = 65});
            Console.WriteLine($"Number of Persons eligle for votting: {vottingPersons.Count()}");
            // Iteration over immediate execution result
            Console.WriteLine("******** Immediate execution ********");
            foreach(var i in vottingPersonArray)
            {
                // Console.WriteLine($"Type of an element: { i.GetType() }");
                i.SetWeightInGrams(i.Weight);
                Console.WriteLine($"Votting person Name: { i.Name }, Age: { i.Age }, Weight(kg): {i.Weight}, Weight(grams): {i.GetWeightInGram()}");
                // i.DisplayName();
            }

            // Deferred execution includes the newly added person.
            // The weight in Grams is not set for the person who added after the immediate execution, it will be the default value.
            Console.WriteLine("******** Deferred execution ********");
            foreach(var i in vottingPersons)
            {
                Console.WriteLine($"Votting person Name: { i.Name }, Age: { i.Age }, Weight(kg): {i.Weight}, Weight(grams): {i.GetWeightInGram()}");
            }
        }
    }
}