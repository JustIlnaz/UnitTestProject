using System;

namespace PracticalWork
{
    public class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Введите первое число: ");
                int a = int.Parse(Console.ReadLine());

                Console.Write("Введите второе число: ");
                int b = int.Parse(Console.ReadLine());

                int result = FindGcd(a, b);
                Console.WriteLine($"НОД = {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        public static int FindGcd(int a, int b)
        {
            if (a == 0 && b == 0)
                throw new ArgumentException("Оба числа не могут быть равны нулю");

            a = Math.Abs(a);
            b = Math.Abs(b);

            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }

            return a;
        }
    }
}