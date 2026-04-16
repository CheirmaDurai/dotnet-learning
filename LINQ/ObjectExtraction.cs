using Entities;

namespace LINQ
{
    class Votter
    {
        public string? Name;
        public int Age;
        public int StartedVotting;

        public Votter()
        {
            Console.WriteLine("Votter blank constructor.");
        }

        public Votter(string name, int age, int startedVotting)
        {
            Console.WriteLine("Votter constructor invoked.");
            this.Name = name;
            this.Age = age;
            this.StartedVotting = startedVotting;
        }

        public static int HowLongAgo(int age)
        {
            return age - 18;
        }
    }

    class ObjectExtraction : ISamples
    {
        public void Samples()
        {
            List<Person> persons = new List<Person>()
            {
                new Person(){Name = "Ravin", Age = 5, Height = 2, Weight = 10},
                new Person(){Name = "Durai", Age = 35, Height = 5.3M, Weight = 50},
                new Person(){Name = "Pravin", Age = 16, Height = 4, Weight = 35},
                new Person(){Name = "Raju", Age = 38, Height = 5.5M, Weight = 80},
                new Person(){Name = "Muthu", Age = 18, Height = 5, Weight = 55},
                new Person(){Name = "Saravanan", Age = 25, Height = 6, Weight = 65}
            };

            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("******** Anonymous object extraction ********");
            var anonymousObject = from p in persons
                                    orderby p.Name, p.Age
                                    select new { FullName = p.Name, p.Age };
            foreach(var i in anonymousObject)
            {
                Console.WriteLine($"Type of an element: { i.GetType() }");
                Console.WriteLine($"Person Name: { i.FullName }, Age: { i.Age }");
            }

            Console.WriteLine("******** Votter class object extraction ********");
            var votters = from p in persons
                            let startedVotting = Votter.HowLongAgo(p.Age)
                            where p.Age >= 18
                            orderby p.Name, p.Age
                            // select new Votter() { Name = p.Name, Age = p.Age, StartedVotting = startedVotting };
                            select new Votter(p.Name ?? "Unknown", p.Age, startedVotting);
            foreach(var i in votters)
            {
                Console.WriteLine($"Type of an element: { i.GetType() }");
                Console.WriteLine($"Votting person Name: { i.Name }, Age: { i.Age }, StartedVotting: {i.StartedVotting} years ago");
            }
        }
    }
}