using System;
using System.Collections.Generic;
using System.Numerics;

namespace DictionaryClass
{
    interface IRole
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }

    class Role : IRole
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public Role()
        {
            Name = string.Empty;
            Description = string.Empty;
        }
    }

    class Employee<T1, T4> where T4 : IRole, new()
    {
        public string? Name { get; set; }
        private Dictionary<string, T1> _deductionTypes;
        private T4 _role;

        public Employee(T4 role)
        {
            this._deductionTypes = new Dictionary<string, T1>();
            this._role = role;
        }

        public void AddDeductionType(string type, T1 amount)
        {
            _deductionTypes[type] = amount;
        }

        public Dictionary<string, T1> GetDeductionTypes()
        {
            return _deductionTypes;
        }

        // Generic method that accepts any type of value and prints its type and value
        public void GenericMethod<T2>(T2 value)
        {
            Console.WriteLine($"Value: {value}, Type: {value?.GetType().Name}");
        }

        public void DisplayRole()
        {
            Console.WriteLine($"Role: { _role.Name }, Description: { _role.Description }");
        }
    }

    class Program
    {
        public static void Main()
        {
            var role = new Role()
            {
                Name = "Software Engineer",
                Description = "Responsible for developing and maintaining software applications."
            };
            var employee = new Employee<decimal, Role>(role);
            employee.AddDeductionType("Tax", 5000.50m);
            employee.AddDeductionType("Health Insurance", 2000.75m);
            Console.WriteLine("Decimal Deduction Types:");
            foreach (var deduction in employee.GetDeductionTypes())
            {
                Console.WriteLine($"Value Type: {deduction.Value.GetType().Name}, {deduction.Key} => {deduction.Value}");
            }

            var employee2 = new Employee<int, Role>(role);
            employee2.AddDeductionType("Tax", 5000);
            employee2.AddDeductionType("Health Insurance", 2000);
            Console.WriteLine("Integer Deduction Types:");
            foreach (var deduction in employee2.GetDeductionTypes())
            {
                Console.WriteLine($"Value Type: {deduction.Value.GetType().Name}, {deduction.Key} => {deduction.Value}");
            }

            employee.GenericMethod("Hello, World!");
            employee.GenericMethod(12345);
            employee.GenericMethod(3.14);

            employee.DisplayRole();
        }
    }
}