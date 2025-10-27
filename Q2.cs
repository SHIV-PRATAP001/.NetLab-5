using System;

class Q2
{
    static void Main()
    {
        try
        {
            Console.Write("Enter an integer: ");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine("You entered: " + num);
        }
        catch (FormatException)
        {
            Console.WriteLine("Input format is invalid. Please enter only integers.");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Number is too large or too small for an int type.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An unexpected error occurred: " + ex.Message);
        }
    }
}