class Employee
{
    public string Name;
    public int Age;
    public string Department;

    public Employee()
    {
        Name = "Cheirmadurai";
        Department = string.Empty;
        Console.WriteLine("Employee Name:" + Name);
    }
}

class Program
{
    public static void Main()
    {
        var employee = new Employee
        {
            Name = "Durai",
            Age = 30,
            Department = "Development"
        };

        Console.WriteLine("Employee Details:");
        Console.WriteLine("Name: " + employee.Name);
        Console.WriteLine("Age: " + employee.Age);
        Console.WriteLine("Department: " + employee.Department);
    }
}