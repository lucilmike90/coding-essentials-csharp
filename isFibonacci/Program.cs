using System;

class Program
{
    public static void Main()
    {
        ulong num = ulong.Parse(Console.ReadLine());

        // Generate Fibonacci numbers until we reach or pass the input.
        ulong a = 0; // F0
        ulong b = 1; // F1

        while (a < num)
        {
            ulong next = a + b;
            a = b;
            b = next;
        }

        // If we landed exactly on the input, it is a Fibonacci number.
        Console.WriteLine(a == num ? 1 : 0);
    }
}
