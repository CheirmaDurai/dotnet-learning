namespace AccessModifierDefinition
{
    public class PublicClass
    {
        public void Display()
        {
            Console.WriteLine("This is a public class.");
        }
    }

    internal class InternalClass
    {
        public void Display()
        {
            Console.WriteLine("This is an internal class.");
        }
    }

    class Program
    {
        public static void Main(string[] args)
        {
            var privateClassObj = PrivateConstructor.CreateInstance();
            privateClassObj.Display();
            Console.WriteLine(new string('-', 50));

            var publicClassObj = new PublicClass();
            publicClassObj.Display();
            Console.WriteLine(new string('-', 50));

            var protectedPrivateObj = new ProtectedAndPrivate();
            Console.WriteLine(new string('-', 50));

            var internalClassObj = new InternalClass();
            internalClassObj.Display();
            Console.WriteLine(new string('-', 50));

            var derivedClassObj = new DerivedClass();
            derivedClassObj.Display();
            Console.WriteLine(new string('-', 50));

            var anotherProjectDerivedClassObj = new DeriveAnotherProjectBase();
            anotherProjectDerivedClassObj.Display();
            Console.WriteLine(new string('-', 50));

        }
    }
}