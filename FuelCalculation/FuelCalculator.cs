public static class FuelCalculator
{
    /// <summary>
    /// Calculates the fuel required for a single module.
    /// </summary>
    /// <param name="mass">The mass of the module.</param>
    /// <returns>The fuel required for that mass.</returns>
    public static int CalculateFuel(int mass)
    {
        int fuel = mass / 4 - 3;
        return fuel > 0 ? fuel : 0;
    }

    /// <summary>
    /// Calculates the total fuel required for a module,
    /// including fuel for the fuel itself.
    /// </summary>
    /// <param name="mass">The mass of the module.</param>
    /// <returns>The total fuel required.</returns>
    public static int CalculateTotalFuel(int mass)
    {
        int total = 0;
        int fuel = CalculateFuel(mass);
        while (fuel > 0)
        {
            total += fuel;
            fuel = CalculateFuel(fuel);
        }
        return total;
    }
}
