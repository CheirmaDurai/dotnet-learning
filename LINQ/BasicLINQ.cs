using System.Globalization;

namespace LINQ
{
    class Employee
    {
        public string? FirstName;
        public string? LastName;
        public decimal Salary;
        public bool IsFullTime;
    }
    class BasicLINQ : ISamples
    {
        public void Samples()
        {
            int[] numbers = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            // Using LINQ to filter even numbers
            var evenNumbers = from n in numbers
                                where n % 2 == 0
                                select n;
            Console.WriteLine($"Even Numbers: {string.Join(", ", evenNumbers)}");

            string[] employeeNames = [ "Anand", "Anu", "Durai", "Mani", "Selvan", "Raju", "Arun"];
            var employeeData = from e in employeeNames
                                where e.Contains("a", StringComparison.OrdinalIgnoreCase) && e.Length < 4
                                select e;
            Console.WriteLine($"Employee Names contains the char \"a\": {string.Join(", ", employeeData)}");

            List<Employee> employees =
            [
                new Employee {FirstName = "Mano", LastName = "Murugan", IsFullTime = true, Salary = 35000},
                new Employee {FirstName = "Cheirmadurai", LastName = "T", IsFullTime = true, Salary = 35000},
                new Employee {FirstName = "Mani", LastName = "Kandan", IsFullTime = true, Salary = 35000},
                new Employee {FirstName = "Pravin", LastName = "R", IsFullTime = true, Salary = 20000},
                new Employee {FirstName = "Saravanan", LastName = "M", IsFullTime = true, Salary = 25000},
                new Employee {FirstName = "Mari", LastName = "Muthu", IsFullTime = false, Salary = 50000}
            ];
            var result = from e in employees
                            where e.IsFullTime == true && e.Salary >= 25000
                            orderby e.Salary, e.FirstName
                            select e;
            foreach(var employee in result)
            {
                Console.WriteLine($"Salary: {employee.Salary}, Name: {string.Format($"{employee.FirstName} {employee.LastName}")}");
            }
        }
    }
}