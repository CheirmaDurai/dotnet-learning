namespace SOLIDPrinciples
{
    class Employee : IEmployee
    {
        private string? _firstName;
        private string? _lastName;
        private string? _position;
        private decimal _salary;
        private readonly ITaxCalculator _taxCalculator;
        private readonly ILogger _logger;

        public Employee(ITaxCalculator taxCalculator, ILogger logger)
        {
            _taxCalculator = taxCalculator;
            _logger = logger;
        }

        public void SetFirstName(string firstName)
        {
            _firstName = firstName;
        }

        public void SetLastName(string lastName)
        {
            _lastName = lastName;
        }

        public void SetPosition(string position)
        {
            _position = position;
        }

        public void SetSalary(decimal salary)
        {
            _salary = salary;
        }

        public string GetName()
        {
            return $"{_firstName} {_lastName}";
        }

        public string? GetPosition()
        {
            return _position;
        }

        public decimal GetSalary()
        {
            return _salary;
        }

        public decimal CalculateTax()
        {
            return _taxCalculator.CalculateTax(GetSalary());
        }
    }
}