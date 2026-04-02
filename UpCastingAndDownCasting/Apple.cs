namespace UpCastingDownCasting
{
    class Apple : Fruit
    {
        public Apple()
        {
            Console.WriteLine("Apple constructor invoked");
        }

        public override void Taste()
        {
            Console.WriteLine("The method Apple.Taste is invoked");
        }

        public void TestNew()
        {
            Console.WriteLine("The method Apple.TestNew is invoked");
        }
    }
}