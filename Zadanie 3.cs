using System;
using System.Collections.Generic;

public static class Program
{
    public static void Main()
    {
        double[] liczby = { 1.0, 2.0, 3.0, 0.0, 3.0, 3.0, 0.0, 6.0 };

        var wynik = PowtorkiSumTrojek.WskazPowtorke(liczby);

        Console.WriteLine($"({wynik.Item1}, {wynik.Item2})");
    }
}

public static class PowtorkiSumTrojek
{
    public static (int, int) WskazPowtorke(double[] liczby)
    {
        if (liczby == null)
            throw new ArgumentNullException(nameof(liczby));

        if (liczby.Length < 3)
            return (-1, -1);

        var pierwszyIndeksDlaSumy = new Dictionary<long, int>(capacity: Math.Max(0, liczby.Length - 2));

        for (int i = 0; i <= liczby.Length - 3; i++)
        {
            double suma = liczby[i] + liczby[i + 1] + liczby[i + 2];
            long bitySumy = BitConverter.DoubleToInt64Bits(suma);

            if (pierwszyIndeksDlaSumy.TryGetValue(bitySumy, out int pierwszyIndeks))
                return (pierwszyIndeks, i);

            pierwszyIndeksDlaSumy[bitySumy] = i;
        }

        return (-1, -1);
    }
}