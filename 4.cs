using System;

namespace SwapDigitsApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Введіть шестизначне число: ");
            string input = Console.ReadLine();

            if (input.Length != 6)
            {
                Console.WriteLine("Помилка! Число має бути саме шестизначним.");
            }
            else
            {
                char[] digits = input.ToCharArray();
                Console.Write("Введіть номер першого розряду для обміну (1-6): ");
                int index1 = Convert.ToInt32(Console.ReadLine());
                Console.Write("Введіть номер другого розряду для обміну (1-6): ");
                int index2 = Convert.ToInt32(Console.ReadLine());

                if (index1 < 1 || index1 > 6 || index2 < 1 || index2 > 6)
                {
                    Console.WriteLine("Помилка! Номери розрядів мають бути від 1 до 6.");
                }
                else
                {
                    int p1 = index1 - 1;
                    int p2 = index2 - 1;
                    char temp = digits[p1];
                    digits[p1] = digits[p2];
                    digits[p2] = temp;
                    string result = new string(digits);
                    Console.WriteLine($"Результат обміну: {result}");
                }
            }
            Console.ReadLine();
        }
    }
}