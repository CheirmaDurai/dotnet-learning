using System;

namespace IM_InterfaceExercise
{
    class EmailNotification : IActivity
    {
        public void Execute()
        {
            Console.WriteLine("Sending email notification...");
        }
    }
}