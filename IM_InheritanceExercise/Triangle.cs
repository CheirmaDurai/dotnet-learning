namespace IM_InheritanceExercise
{
    class Triangle : Shape
    {
        public Triangle()
            : base() // Calls the default constructor of the base class (Shape)
        {
            Console.WriteLine("Triangle constructor called");
        }

        public override void Draw()
        {
            Console.WriteLine("Drawing a triangle");
        }
    }
}