namespace Entities
{
    public class Person
    {
        public string? Name;
        public int Age;
        public decimal Weight;
        public decimal Height;
        private decimal _weightInGrams;

        public void DisplayName()
        {
            Console.WriteLine($"Person Name: { this.Name }");
        }

        public void SetWeightInGrams(decimal weight)
        {
            this._weightInGrams = weight * 1000;
        }

        public decimal GetWeightInGram()
        {
            return this._weightInGrams;
        }

        public void DisplayWeightInGram()
        {
            Console.WriteLine($"Person Weight in grams: { this._weightInGrams }");
        }
    }
}