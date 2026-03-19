using System;

namespace DictionaryClass
{
    class Employee
    {
        private Dictionary<string, string> _dictionary;

        // Indexer to access dictionary values using string keys
        public string this[string key]
        {
            get {
                if (_dictionary.TryGetValue(key, out string? value))
                {
                    return value;
                }

                return string.Empty; // Return empty string if key is not found
            }
            set { _dictionary[key] = value; }
        }

        // Default constructor initializes the dictionary
        public Employee()
        {
            this._dictionary = new Dictionary<string, string>();
        }

        // Constructor that accepts a dictionary
        public Employee(Dictionary<string, string> dictionary)
        {
            this._dictionary = dictionary;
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
        }
    }
}