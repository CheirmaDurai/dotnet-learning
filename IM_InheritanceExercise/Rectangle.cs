namespace IM_InheritanceExercise
{
    class Rectangle : Shape
    {
        public Rectangle()
            : base() // Calls the default constructor of the base class (Shape)
        {
            Console.WriteLine("Rectangle constructor called");
        }

        public override void Draw()
        {
            Console.WriteLine("Drawing a rectangle");
        }
    }
}