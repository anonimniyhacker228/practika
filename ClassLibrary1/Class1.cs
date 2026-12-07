using System;

namespace CalculationLib
{
    public class Calculator
    {
        public double Plus(double a, double b)
        {
            return a + b;
        }

        public double Minus(double a, double b)
        {
            return a - b;
        }

        public double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Ошибка: на ноль делить нельзя!");
            }
            return a / b;
        }

        public double Multiply(double a, double b)
        {
            return a * b;
        }
    }
}
