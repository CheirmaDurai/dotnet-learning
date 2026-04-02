namespace UpCastingDownCasting
{
    class Program
    {
        public static void ExpectChildClass(Apple apple)
        {
            apple.Taste();
            apple.TestNew();
            Console.WriteLine(apple.GetType());
        }

        public static void ExpectParentClass(Fruit fruit)
        {
            fruit.Taste();
            fruit.Test();
            Console.WriteLine(fruit.GetType());
        }

        public static void Main(string[] args)
        {
            Console.WriteLine("======== Parent class call ========");
            Fruit fruit = new Fruit();
            Program.ExpectParentClass(fruit);

            Console.WriteLine("======== Child class call ========");
            Apple apple = new Apple();
            Program.ExpectChildClass(apple);

            Console.WriteLine("=======================================");

            Console.WriteLine("======== Upcasting ========");
            Fruit f1 = new Apple();
            Program.ExpectParentClass(f1);
            Console.WriteLine("=======================================");
            
            Console.WriteLine("======== Downcasting ========");
            Apple a1 = (Apple) f1;
            Program.ExpectChildClass(a1);
            Console.WriteLine("=======================================");

            Fruit f2 = new Apple();
            f2.Taste();
            f2.Test();
            Console.WriteLine(f2.GetType());

            Apple a2 = (Apple) f2;
            a2.Taste();
            a2.TestNew();
            Console.WriteLine(a2.GetType());

        }
    }
}