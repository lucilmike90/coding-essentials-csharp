using System;
class program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        string [] ip = Console.ReadLine().Split(' ');

        bool[] found = new bool[11];

        for (int i = 0; i < n && i < ip.Length; i++)
        {
            int value = int.Parse(ip[i]);
            if (value >= 1 && value <= 10)
                found[value] = true;
        }

        bool allFound = true;
        for (int number = 1; number <= 10; number++)
        {
            if (!found[number])
                allFound = false;
        }

        Console.WriteLine(allFound ? "passed" : "failed");
    }
}
