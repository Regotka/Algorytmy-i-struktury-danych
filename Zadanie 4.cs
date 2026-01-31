using System;
using System.Collections.Generic;

public static class Program
{
    public static void Main()
    {
        string[] testy =
        {
            "To jest test (ok).",
            "„Cytat (w środku)”",
            "„Cytat (w środku)” i »drugi«",
            "„Błędny cytat«",
            "„Brak zamknięcia",
            "Za dużo ) nawiasów",
            "»Odwrotnie«",
            "„»Zagnieżdżone« (poprawne)”"
        };

        for (int i = 0; i < testy.Length; i++)
        {
            string napis = testy[i];
            bool wynik = WalidacjaNawiasow.SprawdzNawiasy(napis);
            Console.WriteLine($"{i}: {wynik} | {napis}");
        }
    }
}

public static class WalidacjaNawiasow
{
    private static readonly Dictionary<char, char> otwierajacyNaZamykajacy = new()
    {
        ['„'] = '”',
        ['»'] = '«',
        ['('] = ')'
    };

    private static readonly HashSet<char> znakiZamykajace = new()
    {
        '”',
        '«',
        ')'
    };

    public static bool SprawdzNawiasy(string napis)
    {
        if (napis == null)
            throw new ArgumentNullException(nameof(napis));

        var stos = new Stack<char>();

        for (int i = 0; i < napis.Length; i++)
        {
            char znak = napis[i];

            if (otwierajacyNaZamykajacy.ContainsKey(znak))
            {
                stos.Push(znak);
                continue;
            }

            if (!znakiZamykajace.Contains(znak))
                continue;

            if (stos.Count == 0)
                return false;

            char otwierajacy = stos.Pop();
            char oczekiwanyZamykajacy = otwierajacyNaZamykajacy[otwierajacy];

            if (znak != oczekiwanyZamykajacy)
                return false;
        }

        return stos.Count == 0;
    }
}
