namespace Assignment2;

public class AreaCalculator
{
    public double CalculateArea(double radius)
    {
        return Math.PI * radius * radius;
    }

    public double CalculateArea(double length, double width)
    {
        return length * width;
    }

    public double CalculateArea(int side)
    {
        return side * side;
    }

    public double CalculateArea(double baseLength, double height, bool isTriangle)
    {
        return isTriangle ? 0.5 * baseLength * height : baseLength * height;
    }
}

public class Shape
{
    public string Name { get; set; }

    public Shape(string name)
    {
        Name = name;
    }

    public virtual void Draw()
    {
        Console.WriteLine($"[CAD Engine] Rendering generic Shape: {Name}");
    }
}

public class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(string name, double radius) : base(name)
    {
        Radius = radius;
    }

    public override void Draw()
    {
        Console.WriteLine($"[CAD Engine] Rendering Circle '{Name}' at radius {Radius:F2} using vector arcs.");
    }
}

public class Polygon : Shape
{
    public int Sides { get; set; }
    public double SideLength { get; set; }

    public Polygon(string name, int sides, double sideLength) : base(name)
    {
        Sides = sides;
        SideLength = sideLength;
    }

    public override void Draw()
    {
        Console.WriteLine($"[CAD Engine] Rendering Regular Polygon '{Name}' with {Sides} vertices and side length {SideLength:F2}.");
    }
}

public static class Question6
{
    public static void Run()
    {
        Console.WriteLine("=== Question 6: Compile-Time vs Runtime Polymorphism ===");

        Console.WriteLine("--- Compile-Time Polymorphism (Method Overloading) ---");
        var calculator = new AreaCalculator();
        Console.WriteLine($"Circle Area (r=5): {calculator.CalculateArea(5.0):F2}");
        Console.WriteLine($"Rectangle Area (w=4, h=6): {calculator.CalculateArea(4.0, 6.0):F2}");
        Console.WriteLine($"Square Area (side=5): {calculator.CalculateArea(5):F2}");
        Console.WriteLine($"Triangle Area (b=8, h=5): {calculator.CalculateArea(8.0, 5.0, true):F2}");

        Console.WriteLine("\n--- Runtime Polymorphism (Method Overriding) ---");
        List<Shape> shapes =
        [
            new Circle("Orbital Gear", 4.5),
            new Polygon("Structural Hex Nut", 6, 3.2),
            new Shape("Auxiliary Layout Guide")
        ];

        foreach (var shape in shapes)
        {
            shape.Draw();
        }

        Console.WriteLine();
    }
}
