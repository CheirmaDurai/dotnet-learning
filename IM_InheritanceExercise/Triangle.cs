namespace IM_InheritanceExercise
{
    interface ITriangle
    {
        void Draw();
        void Area();
    }

    class Triangle : Shape, ITriangle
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

        public void Area()
        {
            Console.WriteLine("Calculating area of the triangle");
        }
    }
}