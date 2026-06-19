using System;

namespace DateInfoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Введіть дату у форматі ДД.ММ.РРРР: ");
            string input = Console.ReadLine();

            try
            {
                DateTime date = Convert.ToDateTime(input);
                string dayOfWeek = date.DayOfWeek.ToString();
                string season = "";
                int month = date.Month;

                if (month == 12 || month == 1 || month == 2)
                {
                    season = "Winter";
                }

                else if (month >= 3 && month <= 5)
                {
                    season = "Spring";
                }

                else if (month >= 6 && month <= 8)
                {
                    season = "Summer";
                }

                else if (month >= 9 && month <= 11)
                {
                    season = "Autumn";
                }
                Console.WriteLine($"Результат: {season} {dayOfWeek}");
            }
            catch (Exception)
            {
                Console.WriteLine("Помилка! Введено некоректний формат дати.");
            }
            Console.ReadLine();
        }
    }
}