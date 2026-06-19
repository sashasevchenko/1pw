using System;

namespace CreateNumberApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Введіть першу цифру: ");
            int d1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введіть другу цифру: ");
            int d2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введіть третю цифру: ");
            int d3 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введіть четверту цифру: ");
            int d4 = Convert.ToInt32(Console.ReadLine());
            int finalNumber = (d1 * 1000) + (d2 * 100) + (d3 * 10) + d4;
            Console.WriteLine($"Сформоване число: {finalNumber}");
            Console.ReadLine();
        }
    }
}