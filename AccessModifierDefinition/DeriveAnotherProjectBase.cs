using AccessModifierUtil;

namespace AccessModifierDefinition
{
    class DeriveAnotherProjectBase : ProtectedInternalBaseClass
    {
        public void Display()
        {
            ProtectedInternalBaseClass.ProtectedInternalClass protectedInternalObj = new ProtectedInternalBaseClass.ProtectedInternalClass();
            protectedInternalObj.Display();

            Console.WriteLine("Derived class in AccessModifierDefinition.");
        }
    }
}