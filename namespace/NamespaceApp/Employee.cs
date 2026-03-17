using System;

namespace DotnetLearning
{
    class Employee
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
}
