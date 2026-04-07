namespace LINQ
{
    class GroupBy
    {
        public void Samples()
        {
            List<Employee> employees =
            [
                new Employee {FirstName = "Cheirmadurai", LastName = "T", IsFullTime = true, Salary = 10000},
                new Employee {FirstName = "Mani", LastName = "Murugan", IsFullTime = true, Salary = 30000},
                new Employee {FirstName = "Pravin", LastName = "R", IsFullTime = true, Salary = 20000},
                new Employee {FirstName = "Saravanan", LastName = "M", IsFullTime = true, Salary = 20000},
                new Employee {FirstName = "Mani", LastName = "Raja", IsFullTime = false, Salary = 50000},
                new Employee {FirstName = "Ravin", LastName = "Durai", IsFullTime = true, Salary = 10000},
                new Employee {FirstName = "Raju", LastName = "L", IsFullTime = false, Salary = 30000},
                new Employee {FirstName = "Selvam", LastName = "S", IsFullTime = true, Salary = 10000}
            ];
            var result = from e in employees
                            group e by e.IsFullTime;
            foreach(var item in result)
            {
                Console.WriteLine($"Is Full Time: {item.Key}");
                foreach(var employee in item)
                {
                    Console.WriteLine($"  Name: {string.Format($"{employee.FirstName} {employee.LastName}")}, Salary: {employee.Salary}");
                }
            }
        }
    }
}