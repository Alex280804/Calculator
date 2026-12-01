using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator
{
    internal class Calculator
    {

        public double Add(double number1, double number2)
        {
            return number1 + number2;
        }

        public double Substraction(double number1, double number2)
        {
            return number1 - number2;
        }

        public double Multiplication(double number1, double number2)
        {
            return number1 * number2;
        }

        public double Division(double number1, double number2)
        {
            if (number2 <= 0)
            {
                Console.WriteLine("Division by zero");
                return 0;
            }
            else
            {
                return number1 / number2;
            }
            
            
        }


    }
}
