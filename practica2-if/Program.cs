using System;
namespace Praktika2_If_18
{
    class Program
    {
        static void Main()
        {
            Console.Write("Введите x: ");
            double x = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите y: ");
            double y = Convert.ToDouble(Console.ReadLine());

            if (x == y)
            {
                Console.WriteLine("Числа не должны быть равны!");
            }
            else
            {
                double halfSum = (x + y) / 2;
                double doubleProduct = 2 * x * y;

                if (x < y)
                {
                    x = halfSum;
                    y = doubleProduct;
                }
                else
                {
                    y = halfSum;
                    x = doubleProduct;
                }

                Console.WriteLine("Новые значения:");
                Console.WriteLine($"x = {x}");
                Console.WriteLine($"y = {y}");
            }
            Console.ReadKey();
        }
    }
}