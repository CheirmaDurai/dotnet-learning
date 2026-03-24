namespace IM_InheritanceExercise
{
    public class Shape
    {
        private string _color;
        public Shape()
        {
            _color = "black";
            Console.WriteLine("Shape constructor called");
        }

        public Shape(string color)
        {
            _color = color;
            Console.WriteLine("Shape constructor with parameters called");
        }

        public void getColor()
        {
            Console.WriteLine("Color of the shape is: {0}", _color);
        }

        public void setColor(string color)
        {
            _color = color;
        }

        public virtual void Draw()
        {
            Console.WriteLine("Drawing a shape");
        }
    }
}