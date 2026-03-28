namespace PrakticheskoeZadanie1;

class Program
{
    static void Main(string[] args)
    {
        double a = 3.5;
        double b = 4.2;
        double c = 5.1;

        double perimeter = CalculateTrianglePerimeter(a, b, c);
        Console.WriteLine($"Периметр треугольника: {perimeter:F2}");
    }
    
    /// <summary>
    /// Вычисляет периметр треугольника.
    /// </summary>
    /// <param name="a">Сторона A</param>
    /// <param name="b">Сторона B</param>
    /// <param name="c">Сторона C</param>
    /// <returns>Периметр треугольника</returns>
    static double CalculateTrianglePerimeter(double a, double b, double c)
    {
        return a + b + c;
    }
}

