using System;

class Program
{
    static void Main()
    {
        double x, y;

        Console.Write("Введите x: ");
        x = Convert.ToDouble(Console.ReadLine());

        Console.Write("Введите y: ");
        y = Convert.ToDouble(Console.ReadLine());

        bool a = !(x <= -5 && x > 5);
        bool b = (y > -3.5 && y <= 8.1 && x != 0);

        Console.WriteLine();
        Console.WriteLine("a) !(x <= -5 && x > 5)  => " + a);
        Console.WriteLine("b) (y > -3.5 && y <= 8.1 && x != 0) => " + b);
    }
}
