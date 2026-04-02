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
        triangle.getColor();
        triangle.Draw();

        // Upcasting
        Shape shape = triangle;
        shape.setColor("red");
        shape.getColor();
        triangle.getColor(); // This will also show the updated color since circle and shape reference the same object

        // Downcasting
        Triangle triangle1 = (Triangle)shape;
        triangle1.setColor("grey");
        triangle1.getColor();
        shape.getColor(); // This will also show the updated color since triangle1 and shape reference the same object
        triangle.getColor(); // This will also show the updated color since triangle1 and triangle reference the same object

        // Upcasting
        var shapes = new List<Shape>()
        {
            new Circle(),
            new Rectangle(),
            new Triangle()
        };
        foreach(var element in shapes)
        {
            Console.WriteLine(element.GetType());
            element.Draw();
        }

        // Abstract class example
        ChildExtendsAbstract privateClassObject = ChildExtendsAbstract.GetInstance("hello");
        privateClassObject.DisplayItem(); // Public method in abstract class
        privateClassObject.Display(); // Abstract method
    }
}
