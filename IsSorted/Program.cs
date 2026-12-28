using System;
class Program
{
    static string IsSorted(int [] f)
    {
        bool ascending = true;
        bool descending = true;

        for (int i = 1; i < f.Length; i++)
        {
            if (f[i] < f[i - 1])
                ascending = false;
            if (f[i] > f[i - 1])
                descending = false;
        }

        if (ascending || descending)
            return "sorted";
        else
            return "not sorted";
    }
    static void Main()
    {
        int n=int.Parse(Console.ReadLine());
        int[] data=Array.ConvertAll(Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries),int.Parse);

        Console.WriteLine(IsSorted(data));

    }
}
