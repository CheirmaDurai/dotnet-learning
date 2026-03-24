namespace IM_InheritanceExercise
{
    class Circle : Shape
    {
        private int _x_coordinate;
        private int _y_coordinate;
        
        public Circle()
            : base() // Calls the default constructor of the base class (Shape)
        {
            _x_coordinate = 0;
            _y_coordinate = 0;
            Console.WriteLine("Circle constructor called");
        }

        public Circle(int x, int y)
            : this()
        {
            _x_coordinate = x;
            _y_coordinate = y;
            Console.WriteLine("Circle constructor with parameters called");
        }

        public Circle(int x, int y, string color)
            : base(color) // Calls the constructor of the base class (Shape) that takes a color parameter
        {
            _x_coordinate = x;
            _y_coordinate = y;
            Console.WriteLine("Circle constructor with parameters called");
        }

        public override void Draw()
        {
            Console.WriteLine("Drawing a circle");
        }
    }
}