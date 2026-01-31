using System;
using System.Collections;
using System.Collections.Generic;

public sealed class ListaJednokierunkowa<T> : IEnumerable<T>
{
    private Wezel pierwszy;
    private Wezel ostatni;

    public int LiczbaElementow { get; private set; }

    public bool SprobujPodejrzPierwszy(out T dane)
    {
        if (pierwszy == null)
        {
            dane = default;
            return false;
        }

        dane = pierwszy.Dane;
        return true;
    }

    public void DodajPierwszy(T dane)
    {
        var nowy = new Wezel(dane, pierwszy);
        pierwszy = nowy;
        if (ostatni == null) ostatni = nowy;
        LiczbaElementow++;
    }

    public void DodajOstatni(T dane)
    {
        var nowy = new Wezel(dane, null);

        if (pierwszy == null)
        {
            pierwszy = nowy;
            ostatni = nowy;
            LiczbaElementow = 1;
            return;
        }

        ostatni.Nastepny = nowy;
        ostatni = nowy;
        LiczbaElementow++;
    }

    public bool SprobujUsunPierwszy(out T dane)
    {
        if (pierwszy == null)
        {
            dane = default;
            return false;
        }

        dane = pierwszy.Dane;
        pierwszy = pierwszy.Nastepny;
        LiczbaElementow--;

        if (pierwszy == null) ostatni = null;

        return true;
    }

    public void Wyczysc()
    {
        pierwszy = null;
        ostatni = null;
        LiczbaElementow = 0;
    }

    public IEnumerator<T> GetEnumerator()
    {
        var biezacy = pierwszy;
        while (biezacy != null)
        {
            yield return biezacy.Dane;
            biezacy = biezacy.Nastepny;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private sealed class Wezel
    {
        public T Dane;
        public Wezel Nastepny;

        public Wezel(T dane, Wezel nastepny)
        {
            Dane = dane;
            Nastepny = nastepny;
        }
    }
}

public static class Program
{
    public static void Main()
    {
        var lista = new ListaJednokierunkowa<int>();

        lista.DodajPierwszy(2);
        lista.DodajPierwszy(1);
        lista.DodajOstatni(3);
        lista.DodajOstatni(4);

        Console.WriteLine("LiczbaElementow: " + lista.LiczbaElementow);

        Console.Write("Zawartosc: ");
        foreach (var x in lista)
            Console.Write(x + " ");
        Console.WriteLine();

        if (lista.SprobujPodejrzPierwszy(out var pierwszy))
            Console.WriteLine("Pierwszy: " + pierwszy);
        else
            Console.WriteLine("Pierwszy: (pusto)");

        while (lista.SprobujUsunPierwszy(out var usuniety))
            Console.WriteLine("Usunieto: " + usuniety);

        Console.WriteLine("LiczbaElementow po usuwaniu: " + lista.LiczbaElementow);

        if (!lista.SprobujUsunPierwszy(out _))
            Console.WriteLine("Nie da sie usunac: lista pusta");
    }
}