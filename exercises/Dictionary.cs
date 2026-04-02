using System;

namespace DictionaryClass
{
    class Employee
    {
        private Dictionary<string, string> _dictionary;
        private Dictionary<int, string> _roles;

        // Indexer to access dictionary values using string keys
        public string this[string key]
        {
            get
            {
                if (_dictionary.TryGetValue(key, out string? value))
                {
                    return value;
                }

                return string.Empty; // Return empty string if key is not found
            }
            set { _dictionary[key] = value; }
        }

        public string this[int key]
        {
            get
            {
                if (_roles.TryGetValue(key, out string? value))
                {
                    return value;
                }

                return string.Empty;
            }
            set
            {
                _roles[key] = value;
            }
        }

        // Default constructor initializes the dictionary
        public Employee()
        {
            this._dictionary = new Dictionary<string, string>();
            this._roles = new Dictionary<int, string>();
        }

        // Constructor that accepts a dictionary
        public Employee(Dictionary<string, string> dictionary)
        {
            this._dictionary = dictionary;
            this._roles = new Dictionary<int, string>();
        }

        public string? GetDateOfBirth()
        {
            if (_dictionary.TryGetValue("DateOfBirth", out string? value))
            {
                return value;
            }

            return null;
        }
    }

    class Program
    {
        public static void Main()
        {
            var employee = new Employee();
            employee["Name"] = "Durai";
            employee["Department"] = "Development";
            employee["DateOfBirth"] = "1991-02-15";

            Console.WriteLine("Employee Details:");
            Console.WriteLine("Name: " + employee["Name"]);
            Console.WriteLine("Department: " + employee["Department"]);
            Console.WriteLine("Date of Birth: " + employee["DateOfBirth"]);
            Console.WriteLine("Date of Birth (method): " + employee.GetDateOfBirth());


            Console.WriteLine("\n****** Constructor with Dictionary ******");
            var dictionary = new Dictionary<string, string>
            {
                { "Name", "Raju" },
                { "Department", "Testing" }
                //{ "DateOfBirth", "1990-01-01" }
            };
            var employeeWithDictionary = new Employee(dictionary);
            Console.WriteLine("Name: " + employeeWithDictionary["Name"]);
            Console.WriteLine("Department: " + employeeWithDictionary["Department"]);
            Console.WriteLine("Date of Birth: " + employeeWithDictionary["DateOfBirth"]);
            Console.WriteLine("Date of Birth (method): " + employeeWithDictionary.GetDateOfBirth());

            Console.WriteLine("Indexer with integer index");
            employee[0] = "Trainee";
            employee[1] = "Developer";
            Console.WriteLine("Role at index 0: " + employee[0]);
            Console.WriteLine("Role at index 1: " + employee[1]);
        }
    }
}