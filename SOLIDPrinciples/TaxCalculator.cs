namespace SOLIDPrinciples
{
    class TaxCalculator : ITaxCalculator
    {
        private readonly ILogger _logger;
        public TaxCalculator(ILogger logger)
        {
            _logger = logger;
        }

        public decimal CalculateTax(decimal monthlySalary)
        {
            try
            {
                if (monthlySalary <= 0)
                    throw new ArgumentException("Salary must be greater than zero.");
                
                // Simple tax calculation logic for demonstration
                if (monthlySalary <= 3000)
                    return monthlySalary * 0.1m; // 10% tax
                else if (monthlySalary <= 6000)
                    return monthlySalary * 0.2m; // 20% tax
                else
                    return monthlySalary * 0.3m; // 30% tax
            }
            catch (Exception ex)
            {
                _logger.Error("Exception occurred while calculating tax.", ex);
                return 0;
            }
        }
    }
}