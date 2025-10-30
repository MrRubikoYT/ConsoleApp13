using System;

namespace AgeCheckerApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите возраст: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int age))
            {
                string result = CheckAge(age);
                Console.WriteLine($"Результат: {result}");
            }
            else
            {
                Console.WriteLine("Ошибка: введите целое число.");
            }

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        public static string CheckAge(int age)
        {
            if (age < 18)
                return "несовершеннолетний";
            return "взрослый";
        }
    }
}
