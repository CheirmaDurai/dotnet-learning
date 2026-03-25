using System;

namespace IM_InterfaceExercise
{
    class UpdateVideoStatus : IActivity
    {
        public void Execute()
        {
            Console.WriteLine("Updating video status in the database...");
        }
    }
}