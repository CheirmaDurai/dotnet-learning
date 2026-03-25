using System;

namespace IM_InterfaceExercise
{
    class WebService : IActivity
    {
        public void Execute()
        {
            Console.WriteLine("Calling web service for encoding the video...");
        }
    }
}