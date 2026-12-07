using System;
using CalculationLib;

namespace ConsoleTestApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();

            double a = 15.5;
            double b = 2.5;

            Console.WriteLine($"Числа: a = {a}, b = {b}\n");
            Console.WriteLine($"Сложение (Plus): {calc.Plus(a, b)}");
            Console.WriteLine($"Вычитание (Minus): {calc.Minus(a, b)}");
            Console.WriteLine($"Умножение (Multiply): {calc.Multiply(a, b)}");
            Console.WriteLine($"Деление (Divide): {calc.Divide(a, b)}");

            Console.ReadKey();
        }
    }
}
