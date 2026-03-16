using System;

namespace DotnetLearning
{
    public class Employee
    {
        protected string FirstName = "Cheirmadurai";
        protected string LastName = "Thangaraja";
        public void displayFirstName()
        {
            Console.WriteLine("First Name: " + this.FirstName);
        }

        public void displayName()
        {
            Console.WriteLine("Name: " + this.FirstName + " " + this.LastName);
        }

        public void setFirstName(string name)
        {
            this.FirstName = name;
        }
    }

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