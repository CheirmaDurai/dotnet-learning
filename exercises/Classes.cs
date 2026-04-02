using System;

namespace Classes
{
    class Employee
    {
        // Auto-implemented property for Name. By default compiler will create a private backing field(_name) for this property.
        public string Name{ get; set; }

        // get and set accessors for Department with validation
        private string _department;
        public string Department
        {
            get { return _department; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Department cannot be empty. Please provide a valid department.");
                }
                else
                {
                    _department = value;
                }
            }
        }

        private DateTime _dateOfBirth;
        public DateTime DateOfBirth
        {
            get
            {
                return _dateOfBirth;
            }
            set
            {
                if (value > DateTime.Today)
                {
                    Console.WriteLine("Date of Birth cannot be in the future. Please provide a valid date.");
                }
                else
                {
                    _dateOfBirth = value;
                }
            } 
        }

        // Read-only field
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                return today.Year - DateOfBirth.Year;
            }
        }

        public Employee()
        {
            this.Name = string.Empty;
            this._department = string.Empty;
        }

        public string GetDateOfBirth()
        {
            return DateOfBirth.ToString("yyyy-MM-dd");
        }
    }

    class Program
    {
        public static void Main()
        {
            var employee = new Employee
            {
                Name = "Durai",
                Department = "Development",
                DateOfBirth = new DateTime(1991, 2, 15)
            };

            Console.WriteLine("Employee Details:");
            Console.WriteLine("Name: " + employee.Name);
            Console.WriteLine("Department: " + employee.Department);
            Console.WriteLine("Date of Birth: " + employee.DateOfBirth);
            Console.WriteLine("Date of Birth (string): " + employee.GetDateOfBirth());
            Console.WriteLine("Age: " + employee.Age);
        }
    }
}