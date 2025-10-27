using System;

class Q1
{
    static void Main()
    {
        try
        {
            Console.Write("Enter numerator: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter denominator: ");
            int num2 = int.Parse(Console.ReadLine());

            int result = num1 / num2;
            Console.WriteLine("Result: " + result);
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Division by zero is not allowed.");
        }
        finally
        {
            Console.WriteLine("Execution completed.");
        }
    }
}