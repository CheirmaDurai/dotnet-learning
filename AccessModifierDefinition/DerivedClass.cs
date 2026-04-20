using AccessModifierUtil;

namespace AccessModifierDefinition
{
    class DerivedClass : ProtectedAndPrivate
    {
        public void Display()
        {
            ProtectedAndPrivate.ProtectedClass protectedClassObj = new ProtectedAndPrivate.ProtectedClass();
            protectedClassObj.Display();

            ProtectedAndPrivate.PrivateProtectedClass privateProtectedClassObj = new ProtectedAndPrivate.PrivateProtectedClass();
            privateProtectedClassObj.Display();
            Console.WriteLine("This is a derived class.");
        }
    }
}