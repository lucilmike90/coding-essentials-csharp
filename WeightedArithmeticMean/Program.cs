using System;
using System.Globalization;

class program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        string[] parts = Console.ReadLine()
            .Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        double weightedSum = 0.0;
        double weightSum = 0.0;

        for (int i = 0; i < n; i++)
        {
            double x = double.Parse(parts[i], CultureInfo.InvariantCulture);
            double w = double.Parse(parts[n + i], CultureInfo.InvariantCulture);

            weightedSum += w * x;
            weightSum += w;
        }

        double mean = weightedSum / weightSum;
        Console.WriteLine(mean.ToString(CultureInfo.InvariantCulture));
    }
}
