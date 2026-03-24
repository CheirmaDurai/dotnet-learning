using IM_InheritanceExercise;

class Program
{
    static void Main(string[] args)
    {
        Circle circle = new Circle();
        circle.getColor();
        Console.WriteLine("####################");

        Circle circle1 = new Circle(10, 20, "blue");
        circle1.getColor();
        circle1.Draw();
        Console.WriteLine("####################");

        Rectangle rectangle = new Rectangle();
        rectangle.getColor();
        rectangle.Draw();
        Console.WriteLine("####################");
        Triangle triangle = new Triangle();
        //triangle.getColor();
        triangle.Draw();

    }
}
