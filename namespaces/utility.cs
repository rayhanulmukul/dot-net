namespace Utilities;

public class Utility
{
    public static void Greet(string name)
    {
        Console.WriteLine($"Hello: {name}");
    }

    public int Add(int a, int b)
    {
        return a + b;
    }

    public static bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    public static double Square(double number)
    {
        return number * number;
    }

    public static void Divide(int a, int b, out int result, out int remainder)
    {
        result = a / b;
        remainder = a % b;
    }
}
