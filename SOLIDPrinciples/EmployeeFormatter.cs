namespace SOLIDPrinciples
{
    class EmployeeFormatter
    {
        public string FormatEmployeeDetails(IEmployee employee, ITaxCalculator taxCalculator)
        {
            return $"Name: {employee.GetName()}, Salary: {employee.GetSalary():C}, Tax: {taxCalculator.CalculateTax(employee.GetSalary()):C}";
        }
    }
}