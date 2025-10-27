using System;

class InvalidMarksException : Exception
{
    public InvalidMarksException(string message) : base(message) { }
}

class Student
{
    public int Marks { get; set; }

    public void SetMarks(int marks)
    {
        if (marks < 0 || marks > 100)
            throw new InvalidMarksException("Marks must be between 0 and 100.");

        Marks = marks;
    }
}

class Q5
{
    static void Main()
    {
        Student s = new Student();

        try
        {
            Console.Write("Enter student marks: ");
            int marks = int.Parse(Console.ReadLine());
            s.SetMarks(marks);
            Console.WriteLine("Marks accepted: " + s.Marks);
        }
        catch (InvalidMarksException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter valid integer marks.");
        }
    }
}