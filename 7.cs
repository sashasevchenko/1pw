using System;

namespace EvenNumbersApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Введіть перше число діапазону: ");
            int start = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введіть друге число діапазону: ");
            int end = Convert.ToInt32(Console.ReadLine());

            if (start > end)
            {
                Console.WriteLine($"\n[Нормалізація]: Міняємо межі місцями, оскільки {start} > {end}");
                int temp = start;
                start = end;
                end = temp;
            }

            Console.WriteLine($"\nПарні числа в діапазоні від {start} до {end}:");
            for (int i = start; i <= end; i++)
            {
                if (i % 2 == 0)
                {
                    Console.Write(i + " ");
                }
            }

            Console.WriteLine();
            Console.ReadLine();
        }
    }
}