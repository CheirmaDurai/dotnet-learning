using System;

namespace DotnetLearning
{
    class Program
    {
        public static void Main()
        {
            var sampleObject = new Employee();
            sampleObject.displayFirstName();
            sampleObject.displayName();

            Console.WriteLine("Changing the first name...");
            sampleObject.setFirstName("Durai");
            sampleObject.displayFirstName();
            sampleObject.displayName();
        }
    }
}