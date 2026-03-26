using SOLIDPrinciples;

class Program
{
    static void Main(string[] args)
    {
        Logger logger = new Logger();
        logger.Info("Application started.");
        try
        {
            ITaxCalculator taxCalculator = new TaxCalculator(logger);
            EmployeeFormatter formatter = new EmployeeFormatter();
            // Employee 1: Valid salary, should calculate tax and log debug message.
            Employee mani = new Employee(taxCalculator, logger);
            mani.SetFirstName("Mani");
            mani.SetLastName("Kandan");
            mani.SetPosition("Software Engineer");
            mani.SetSalary(30000);
            Console.WriteLine(formatter.FormatEmployeeDetails(mani, taxCalculator));

            // Employee 2: Tax calculation with no salary, should add error message in log file.
            Employee raju = new Employee(taxCalculator, logger);
            raju.SetFirstName("Raju");
            raju.SetLastName("Kumar");
            raju.SetPosition("Senior Software Engineer");
            raju.SetSalary(0); // Setting salary to 0 to trigger error
            Console.WriteLine(formatter.FormatEmployeeDetails(raju, taxCalculator));
        }
        catch (Exception e)
        {
            logger.Error("Unexpected error occurred.", e);
        }
        logger.Info("Application completed.");
    }
}