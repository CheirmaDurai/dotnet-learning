namespace AccessModifierDefinition
{
    class PrivateConstructor
    {
        private PrivateConstructor()
        {
        }

        public static PrivateConstructor CreateInstance()
        {
            return new PrivateConstructor();
        }

        public void Display()
        {
            Console.WriteLine("This is a class with private constructor.");
        }
    }

}