using System;

class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException(string message) : base(message) { }
}

class Q4
{
    static void Main()
    {
        double balance = 5000;

        try
        {
            Console.Write("Enter withdrawal amount: ");
            double withdrawal = double.Parse(Console.ReadLine());

            if (withdrawal > balance)
                throw new InsufficientBalanceException("Insufficient balance for this withdrawal.");

            balance -= withdrawal;
            Console.WriteLine("Withdrawal successful. Remaining Balance: " + balance);
        }
        catch (InsufficientBalanceException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}