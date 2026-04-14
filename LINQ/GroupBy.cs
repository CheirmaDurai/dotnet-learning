namespace LINQ
{
    class GroupBy : ISamples
    {
        public void Samples()
        {
            List<Employee> employees =
            [
                new Employee {FirstName = "Mani", LastName = "Murugan", IsFullTime = true, Salary = 30000},
                new Employee {FirstName = "Cheirmadurai", LastName = "T", IsFullTime = true, Salary = 10000},
                new Employee {FirstName = "Pravin", LastName = "R", IsFullTime = true, Salary = 20000},
                new Employee {FirstName = "Saravanan", LastName = "M", IsFullTime = true, Salary = 20000},
                new Employee {FirstName = "Mani", LastName = "Raja", IsFullTime = false, Salary = 50000},
                new Employee {FirstName = "Raju", LastName = "L", IsFullTime = false, Salary = 30000},
                new Employee {FirstName = "Selvam", LastName = "S", IsFullTime = true, Salary = 10000},
                new Employee {FirstName = "Ravin", LastName = "Durai", IsFullTime = true, Salary = 10000}
            ];

            // Group by single property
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

            // Group by multiple properties
            var multiPropGroups = from e in employees
                            group e by new {e.IsFullTime, e.Salary};
            foreach(var item in multiPropGroups)
            {
                Console.WriteLine($"Full Time: {item.Key.IsFullTime}, Salary: {item.Key.Salary}");
                foreach(var employee in item)
                {
                    Console.WriteLine($"  Name: {string.Format($"{employee.FirstName} {employee.LastName}")}, Salary: {employee.Salary}");
                }
            }

            Console.WriteLine("******** Sorting the group by count of items in each group ********");

            // Sorting the group by count of items in each group
            var employeeGroups = from e in multiPropGroups
                            orderby e.Count()
                            select e;
            foreach(var item in employeeGroups)
            {
                Console.WriteLine($"Full Time: {item.Key.IsFullTime}, Salary: {item.Key.Salary}");
                foreach(var employee in item)
                {
                    Console.WriteLine($"  Name: {string.Format($"{employee.FirstName} {employee.LastName}")}, Salary: {employee.Salary}");
                }
            }

            Console.WriteLine(new string('-', 50));
            // Group by multiple properties
            var groupWithInto = from e in employees
                            let workType = e.IsFullTime ? "Full Time" : "Part Time"
                            orderby e.FirstName
                            group e by new {workType, e.Salary} into g
                            orderby g.Count()
                            select g;
            foreach(var item in groupWithInto)
            {
                Console.WriteLine($"{item.Key.workType}, Salary: {item.Key.Salary}, Count: {item.Count()}");
                foreach(var employee in item)
                {
                    Console.WriteLine($"  Name: {string.Format($"{employee.FirstName} {employee.LastName}")}, Salary: {employee.Salary}");
                }
            }

            Console.WriteLine(new string('-', 50));
            // Group by multiple properties
            var salaryGrade = from e in employees
                            let grade =
                            e.Salary >= 30000
                                ? "Grade A"
                                : e.Salary > 10000 && e.Salary < 30000
                                    ? "Grade B" 
                                    : "Grade C"
                            group e by grade into g
                            orderby g.Key
                            select g;
            foreach(var item in salaryGrade)
            {
                Console.WriteLine($"{item.Key}, Count: {item.Count()}");
                foreach(var employee in item)
                {
                    Console.WriteLine($"  Name: {string.Format($"{employee.FirstName} {employee.LastName}")}, Salary: {employee.Salary}");
                }
            }

            Console.WriteLine(new string('-', 50));
            // Group by multiple properties
            var groupCount = from e in employees
                            let grade =
                            e.Salary >= 30000
                                ? "Grade A"
                                : e.Salary > 10000 && e.Salary < 30000
                                    ? "Grade B" 
                                    : "Grade C"
                            group e by grade into g
                            orderby g.Key
                            select new { Grade = g.Key, Count = g.Count() };
            foreach(var item in groupCount)
            {
                Console.WriteLine($"{item.Grade}, Count: {item.Count}");
            }
        }
    }
}