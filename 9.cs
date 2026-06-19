using System;

namespace PerfectNumberApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Введіть число для перевірки: ");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number <= 0)
            {
                Console.WriteLine("Помилка! Число має бути більшим за 0.");
            }

            else
            {
                int sum = 0;

                for (int i = 1; i <= number / 2; i++)
                {

                    if (number % i == 0)
                    {
                        sum = sum + i;
                    }

                }

                if (sum == number)
                {
                    Console.WriteLine($"Число {number} Є досконалим числом!");
                }

                else
                {
                    Console.WriteLine($"Число {number} НЕ є досконалим числом.");
                }
            }
            Console.ReadLine();
        }
    }
}