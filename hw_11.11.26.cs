using System;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)//1
        {
            Console.Write("Введите температуру в градусах цельсия: ");
            double c = double.Parse(Console.ReadLine());
            double f = c * 9f / 5f + 32f;
            Console.WriteLine(f);

            Console.WriteLine();

            //2
            Console.Write("Введите три числа: ");
            double a = double.Parse(Console.ReadLine());
            double b = double.Parse(Console.ReadLine());
            double v = double.Parse(Console.ReadLine());
            double arif = (a + v + b) / 3;
            Console.WriteLine($"Среднее арифметическое чисел: {arif}");

            Console.WriteLine();

            //3
            Console.Write("Введите 2 числа: ");
            double a1 = double.Parse(Console.ReadLine());
            double a2 = double.Parse(Console.ReadLine());

            double sum = a1 + a2;
            double razn = a1 - a2;
            double proiz = a1 * a2;
            double ch = a1 / a1;
            Console.WriteLine($"Сумма чисел = {sum}");
            Console.WriteLine($"Разность чисел = {razn}");
            Console.WriteLine($"Произведение чисел = {proiz}");
            Console.WriteLine($"Частное чисел = {ch}");

        }
    }
}