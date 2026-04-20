namespace AccessModifierDefinition
{
    class ProtectedAndPrivate
    {
        private class PrivateClass
        {
            public void Display()
            {
                Console.WriteLine("This is a private class.");
            }
        }

        protected class ProtectedClass
        {
            public void Display()
            {
                var frame = new System.Diagnostics.StackFrame(1);
                var method = frame.GetMethod();
                string callingClass = method?.DeclaringType?.Name ?? "Unknown";
                Console.WriteLine("Called in class: {0}", callingClass);
                Console.WriteLine("This is a protected class.");
            }
        }

        private protected class PrivateProtectedClass
        {
            public void Display()
            {
                Console.WriteLine("This is a private protected class.");
            }
        }

        public ProtectedAndPrivate()
        {
            Console.WriteLine("ProtectedAndPrivate class constructor called.");
            var privateClassObj = new PrivateClass();
            privateClassObj.Display();
            var protectedClassObj = new ProtectedClass();
            protectedClassObj.Display();

            var privateProtectedClassObj = new PrivateProtectedClass();
            privateProtectedClassObj.Display();
        }

    }
}