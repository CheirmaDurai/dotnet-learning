namespace UpCastingDownCasting
{
    class Fruit
    {
        public Fruit()
        {
            Console.WriteLine("Fruit constructor invoked");
        }

        public virtual void Taste()
        {
            Console.WriteLine("The method Fruit.Taste is invoked");
        }

        public void Test()
        {
            Console.WriteLine("The method Fruit.Test is invoked");
        }
    }
}