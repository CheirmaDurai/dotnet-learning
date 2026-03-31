class Employee
{
    public string Name;
    public int Age;
    public string Department;

    public Employee()
    {
        Name = "Cheirmadurai";
        Department = string.Empty;
        Console.WriteLine($"Employee Name defined in constructor: { Name }");
    }
}

class Program
{
    public static void Main()
    {
        // Employee constructor called before the object initialization
        var employee = new Employee
        {
            Name = "Durai",
            Age = 30,
            Department = "Development"
        };

        Console.WriteLine("Employee Details after object initialization:");
        Console.WriteLine("Name: " + employee.Name);
        Console.WriteLine("Age: " + employee.Age);
        Console.WriteLine("Department: " + employee.Department);
    }
}