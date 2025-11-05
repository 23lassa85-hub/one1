using System;

class Program
{
    static void Main()
    {
        double x, y;

        Console.WriteLine("Программа проверяет логические выражения (без &&)");
        Console.Write("Введите x: ");
        x = Convert.ToDouble(Console.ReadLine());

        Console.Write("Введите y: ");
        y = Convert.ToDouble(Console.ReadLine());

        bool a;
        if (!(x <= -5 && x > 5))  
        {
            a = true;
        }
        else
        {
            a = false;
        }

        bool b = false;

        if (y > -3.5)
        {
            if (y <= 8.1)
            {
                if (x != 0)
                {
                    b = true;
                }
            }
        }

        Console.WriteLine();
        Console.WriteLine("Результаты:");
        Console.WriteLine("a) " + a);
        Console.WriteLine("b) " + b);

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
