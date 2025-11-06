class Program
{
    static void Main()
    {
        // Trying to modify the constant
        // Circle.PI = 3.14159;  // ❌ This line will cause a compilation error

        // Uncommenting above line shows:
        // "Error CS0131: The left-hand side of an assignment must be a variable, property or indexer"

        double radius = 5;

        Console.WriteLine($"Area of Circle: {Circle.CalculateArea(radius)}");
        Console.WriteLine($"Perimeter of Circle: {Circle.CalculatePerimeter(radius)}");
    }
}