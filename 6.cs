using System;

namespace TemperatureConverterApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Введіть значення температури: ");
            double inputTemperature = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Оберіть дію:");
            Console.WriteLine("1 - Перевести з Цельсія в Фаренгейт");
            Console.WriteLine("2 - Перевести з Фаренгейта в Цельсій");
            Console.Write("Ваш вибір (1 або 2): ");
            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
            {
                double fahrenheit = (inputTemperature * 1.8) + 32;
                Console.WriteLine($"{inputTemperature}°C дорівнює {fahrenheit}°F");
            }

            else if (choice == 2)
            {
                double celsius = (inputTemperature - 32) / 1.8;
                Console.WriteLine($"{inputTemperature}°F дорівнює {celsius}°C");
            }

            else
            {
                Console.WriteLine("Помилка! Некоректний вибір дії. Оберіть 1 або 2.");
            }
            Console.ReadLine();
        }
    }
}