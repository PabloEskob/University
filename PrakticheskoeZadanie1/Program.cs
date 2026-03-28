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
        
        double weight = 72.0;
        double height = 1.78;

        double bmi = CalculateBMI(weight, height);
        Console.WriteLine($"Индекс массы тела: {bmi:F2}");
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
    
    /// <summary>
    /// Вычисляет индекс массы тела (ИМТ).
    /// </summary>
    /// <param name="weight">Вес в килограммах</param>
    /// <param name="height">Рост в метрах</param>
    /// <returns>Значение ИМТ</returns>
    static double CalculateBMI(double weight, double height)
    {
        return weight / (height * height);
    }
}

