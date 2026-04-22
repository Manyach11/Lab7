using System;

class Rectangle
{
    double a, b;

    public Rectangle() { a = 1; b = 1; }
    public Rectangle(double x, double y) { a = x; b = y; }

    public double Area() => a * b;
}

class Triangle
{
    double a, h;

    public Triangle() { a = 1; h = 1; }
    public Triangle(double x, double y) { a = x; h = y; }

    public double Area() => a * h / 2;
}

class Circle
{
    double r;

    public Circle() { r = 1; }
    public Circle(double x) { r = x; }

    public double Area() => Math.PI * r * r;
}