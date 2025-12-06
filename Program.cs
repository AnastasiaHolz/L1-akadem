using System;

class Program
{
    static void Main()
    {
        Console.Write("Введіть x: ");
        double x = double.Parse(Console.ReadLine());

        Console.Write("Введіть y: ");
        double y = double.Parse(Console.ReadLine());

        Vector2D v = new Vector2D(x, y);

        Console.WriteLine("\n=== Декартові координати ===");
        Console.WriteLine($"x = {v.X}");
        Console.WriteLine($"y = {v.Y}");

        Console.WriteLine("\n=== Полярні координати ===");
        Console.WriteLine($"r = {v.Radius}");
        Console.WriteLine($"φ (рад) = {v.Angle}");
    }
}
