using System;

abstract class Shape
{
    public abstract double CalculateArea();
}

class Circle : Shape
{
    public double Radius;
    public Circle(double r) { Radius = r; }

    public override double CalculateArea() => Math.PI * Radius * Radius;
}

class Rectangle : Shape
{
    public double Length, Breadth;
    public Rectangle(double l, double b) { Length = l; Breadth = b; }

    public override double CalculateArea() => Length * Breadth;
}

class Triangle : Shape
{
    public double Base, Height;
    public Triangle(double b, double h) { Base = b; Height = h; }

    public override double CalculateArea() => 0.5 * Base * Height;
}

class Program8
{
    static void Main()
    {
        Shape[] shapes =
        {
            new Circle(5),
            new Rectangle(4,6),
            new Triangle(10,5)
        };

        foreach (var s in shapes)
            Console.WriteLine("Area: " + s.CalculateArea());
    }
}
