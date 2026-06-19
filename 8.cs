using System;

namespace ArmstrongNumberApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Введіть число для перевірки: ");
            int originalNumber = Convert.ToInt32(Console.ReadLine());
            int power = originalNumber.ToString().Length;
            int temp = originalNumber;
            double sum = 0;

            while (temp > 0)
            {
                int digit = temp % 10;
                sum = sum + Math.Pow(digit, power);
                temp = temp / 10;
            }

            if (sum == originalNumber)
            {
                Console.WriteLine($"Число {originalNumber} Є числом Армстронга!");
            }

            else
            {
                Console.WriteLine($"Число {originalNumber} НЕ є числом Армстронга.");
            }
            Console.ReadLine();
        }
    }
}