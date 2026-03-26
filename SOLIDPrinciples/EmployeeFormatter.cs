namespace SOLIDPrinciples
{
    class EmployeeFormatter
    {
        public string FormatEmployeeDetails(IEmployee employee, ITaxCalculator taxCalculator)
        {
            decimal taxAmount = taxCalculator.CalculateTax(employee.GetSalary());
            return $"Name: {employee.GetName()}, Salary: {employee.GetSalary():C}, Tax: {taxAmount:C}";
        }
    }
}