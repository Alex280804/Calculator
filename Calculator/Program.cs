namespace Calculator;

public class Program
{
    public static void Main(string[] args)
    {
        Calculator calculator = new Calculator();
        double number1 = int.Parse(Console.ReadLine());
        char op = char.Parse(Console.ReadLine());
        double number2 = int.Parse(Console.ReadLine());
        double result = 0;

        if (op == '+')
        {
             result = calculator.Add(number1, number2);
        }
        else if (op == '-') 
        {
             result = calculator.Substraction(number1, number2);
        }
        else if (op == '*')
        {
             result = calculator.Multiplication(number1, number2);
        }
        else if (op == '/')
        {
             result = calculator.Division(number1, number2);
        }

        Console.WriteLine("= " + result);
        Console.ReadKey();
    }

}
