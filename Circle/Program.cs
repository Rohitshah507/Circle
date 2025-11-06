using System;

class Circle
{
    public const double PI = 3.14;  // constant variable

    // Method to calculate area
    public static double CalculateArea(double radius)
    {
        return PI * radius * radius;
    }

    // Method to calculate perimeter
    public static double CalculatePerimeter(double radius)
    {
        return 2 * PI * radius;
    }
}