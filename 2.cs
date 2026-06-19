using System;

namespace PercentageApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Введіть число (значення): ");
            double value = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введіть відсоток, який треба знайти: ");
            double percent = Convert.ToDouble(Console.ReadLine());
            double result = (value * percent) / 100;
            Console.WriteLine($"{percent}% від числа {value} дорівнює: {result}");
            Console.ReadLine();
        }
    }
}