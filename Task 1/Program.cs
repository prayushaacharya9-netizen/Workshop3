using System;

// Operators class inside Program.cs
public class Operators
{
    public void Add(int a, int b)
    {
        Console.WriteLine(a + b);
    }

    public void Subtract(int a, int b)
    {
        Console.WriteLine(a - b);
    }

    public void Multiply(int a, int b)
    {
        Console.WriteLine(a * b);
    }

    public void Divide(int a, int b)
    {
        if (b == 0)
            Console.WriteLine("Cannot divide by zero");
        else
            Console.WriteLine((double)a / b);
    }
}

class Program
{
    static void Main()
    {
        Operators op = new Operators();

        // Calling all required methods
        op.Add(20, 10);
        op.Subtract(20, 10);
        op.Multiply(20, 10);
        op.Divide(20, 10);

        // Optional: Test more cases
        Console.WriteLine();
        op.Add(15, 25);
        op.Subtract(50, 30);
        op.Multiply(8, 9);
        op.Divide(15, 4);
        op.Divide(10, 0);

        // Keep console open
        Console.ReadKey();
    }
}
