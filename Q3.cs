using System;

class NegativeSalaryException : Exception
{
    public NegativeSalaryException(string message) : base(message) { }
}

class Q3
{
    static void Main()
    {
        try
        {
            Console.Write("Enter employee salary: ");
            double salary = double.Parse(Console.ReadLine());

            if (salary < 0)
                throw new NegativeSalaryException("Salary cannot be negative!");

            Console.WriteLine("Valid Salary: " + salary);
        }
        catch (NegativeSalaryException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}