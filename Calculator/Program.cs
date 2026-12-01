namespace Calculator;

public class Program
{
    public static void Main(string[] args)
    {
        Calculator calculator = new Calculator();
        double number1 = 2;
        double number2 = 3;

        double result1 = calculator.Add(number1, number2);
        Console.WriteLine(result1);
        double result2 = calculator.Substraction(number1, number2);
        Console.WriteLine(result2);
        double result3 = calculator.Multiplication(number1, number2);
        Console.WriteLine(result3);
        double result4 = calculator.Division(number1, number2);
        Console.WriteLine(result4);


    }

}
